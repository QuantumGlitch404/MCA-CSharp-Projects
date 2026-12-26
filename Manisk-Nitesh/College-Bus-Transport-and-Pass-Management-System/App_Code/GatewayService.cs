using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

public static class GatewayService
{
    public static string CreateOrder(int passId)
    {
        if(!ExternalIntegrations.RazorpayReady)throw new InvalidOperationException("Razorpay is not configured. Add CAMPUS_RAZORPAY_KEY_ID and CAMPUS_RAZORPAY_KEY_SECRET.");
        var t=Db.Table("SELECT PassId,PassNumber,Amount,PaymentStatus FROM dbo.BusPasses WHERE PassId=@id",Db.P("@id",passId));
        if(t.Rows.Count==0)throw new ArgumentException("Pass not found.");
        var row=t.Rows[0];if(Convert.ToString(row["PaymentStatus"])=="Paid")throw new ArgumentException("Pass is already marked as paid.");
        long amount=checked((long)(Convert.ToDecimal(row["Amount"])*100m));
        if(amount<100)throw new ArgumentException("Payment amount must be at least INR 1.00.");
        var response=ExternalIntegrations.Parse(ExternalIntegrations.HttpJson("POST","https://api.razorpay.com/v1/orders",
          new {amount=amount,currency="INR",receipt="ct_pass_"+passId+"_"+DateTime.UtcNow.Ticks},
          ExternalIntegrations.Setting("CAMPUS_RAZORPAY_KEY_ID"),ExternalIntegrations.Setting("CAMPUS_RAZORPAY_KEY_SECRET")));
        string orderId=ExternalIntegrations.Value(response,"id");
        if(String.IsNullOrEmpty(orderId))throw new InvalidOperationException("Payment provider did not return an order ID.");
        Db.Run("INSERT dbo.GatewayOrders(PassId,ProviderOrderId,AmountPaise) VALUES(@pass,@order,@amount)",
          Db.P("@pass",passId),Db.P("@order",orderId),Db.P("@amount",amount));
        return orderId;
    }
    public static void VerifyPayment(string orderId,string paymentId,string signature)
    {
        if(!ExternalIntegrations.RazorpayReady)throw new InvalidOperationException("Payment provider is not configured.");
        if(String.IsNullOrWhiteSpace(orderId)||String.IsNullOrWhiteSpace(paymentId)||String.IsNullOrWhiteSpace(signature) || orderId.Length>100 || paymentId.Length>100)
           throw new ArgumentException("Missing gateway confirmation details.");
        string expected;
        using(var mac=new HMACSHA256(Encoding.UTF8.GetBytes(ExternalIntegrations.Setting("CAMPUS_RAZORPAY_KEY_SECRET"))))
        {
            byte[] hash=mac.ComputeHash(Encoding.UTF8.GetBytes(orderId+"|"+paymentId));
            expected=BitConverter.ToString(hash).Replace("-","").ToLowerInvariant();
        }
        if(!ExternalIntegrations.Equal(expected,signature.ToLowerInvariant()))throw new ArgumentException("Gateway payment signature verification failed.");
        var gateway=ExternalIntegrations.Parse(ExternalIntegrations.HttpJson("GET","https://api.razorpay.com/v1/payments/"+Uri.EscapeDataString(paymentId),null,
          ExternalIntegrations.Setting("CAMPUS_RAZORPAY_KEY_ID"),ExternalIntegrations.Setting("CAMPUS_RAZORPAY_KEY_SECRET")));
        if(ExternalIntegrations.Value(gateway,"status")!="captured" || ExternalIntegrations.Value(gateway,"order_id")!=orderId || ExternalIntegrations.Value(gateway,"currency")!="INR")
           throw new ArgumentException("Gateway has not confirmed a captured INR payment.");
        long paidAmount=Convert.ToInt64(gateway["amount"]);
        using(var con=Db.Open())using(var tx=con.BeginTransaction(IsolationLevel.Serializable))
        {
            int passId;long amount;string existing;
            using(var cmd=new SqlCommand("SELECT PassId,AmountPaise,Status FROM dbo.GatewayOrders WITH(UPDLOCK,HOLDLOCK) WHERE ProviderOrderId=@order",con,tx))
            {
                cmd.Parameters.AddWithValue("@order",orderId);
                using(var rd=cmd.ExecuteReader())
                {
                    if(!rd.Read())throw new ArgumentException("Unknown payment order.");
                    passId=rd.GetInt32(0);amount=rd.GetInt64(1);existing=rd.GetString(2);
                }
            }
            if(paidAmount!=amount)throw new ArgumentException("Payment amount does not match the order.");
            if(existing=="Paid")return;
            using(var cmd=new SqlCommand("UPDATE dbo.GatewayOrders SET Status='Paid',PaymentId=@payment,VerifiedAt=SYSUTCDATETIME() WHERE ProviderOrderId=@order;UPDATE dbo.BusPasses SET PaymentStatus='Paid' WHERE PassId=@pass AND Amount=@amount",con,tx))
            {
                cmd.Parameters.AddWithValue("@payment",paymentId);cmd.Parameters.AddWithValue("@order",orderId);
                cmd.Parameters.AddWithValue("@pass",passId);cmd.Parameters.AddWithValue("@amount",amount/100m);
                if(cmd.ExecuteNonQuery()<2)throw new ArgumentException("Pass changed after creating this order; contact administrator for reconciliation.");
            }
            tx.Commit();
        }
    }
}

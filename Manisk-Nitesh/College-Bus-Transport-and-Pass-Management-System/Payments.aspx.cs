using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
public partial class Payments:SecurePage
{
    protected void Page_Load(object sender,EventArgs e)
    {
        litGateway.Text=ExternalIntegrations.RazorpayReady?"<span class='chip'>Gateway Configured</span>":"<span class='chip'>Not Configured</span>";
        if(!IsPostBack){Bind();}
    }
    private void Bind()
    {
        ddlPass.DataSource=Db.Table(@"SELECT bp.PassId,bp.PassNumber+' - '+s.FullName+' (INR '+CONVERT(varchar(30),bp.Amount)+')' Display
        FROM dbo.BusPasses bp JOIN dbo.TransportRequests tr ON tr.RequestId=bp.RequestId
        JOIN dbo.Students s ON s.StudentId=tr.StudentId WHERE bp.PaymentStatus='Pending' ORDER BY bp.PassId DESC");
        ddlPass.DataTextField="Display";ddlPass.DataValueField="PassId";ddlPass.DataBind();
        ddlPass.Items.Insert(0,new ListItem("Select Unpaid Pass","0"));
        gvPayments.DataSource=Db.Table(@"SELECT TOP 50 bp.PassNumber,go.ProviderOrderId,go.PaymentId,go.AmountPaise/100.0 Amount,go.Status
           FROM dbo.GatewayOrders go JOIN dbo.BusPasses bp ON bp.PassId=go.PassId ORDER BY go.CreatedAt DESC");gvPayments.DataBind();
    }
    protected void btnPay_Click(object sender,EventArgs e)
    {
        try
        {
            int id=Input.SelectId(ddlPass,"unpaid pass");
            string order=GatewayService.CreateOrder(id);
            // Parameters are encoded as JavaScript string literals by the JSON serializer.
            var t=Db.Table("SELECT AmountPaise FROM dbo.GatewayOrders WHERE ProviderOrderId=@o",Db.P("@o",order));
            long paise=Convert.ToInt64(t.Rows[0]["AmountPaise"]);
            string script="(function(){var o={key:"+ExternalIntegrations.Json.Serialize(ExternalIntegrations.Setting("CAMPUS_RAZORPAY_KEY_ID"))+
             ",amount:"+paise+",currency:'INR',name:'Campus Transit',order_id:"+ExternalIntegrations.Json.Serialize(order)+
             ",handler:function(r){document.getElementById('"+hidOrder.ClientID+"').value=r.razorpay_order_id;"+
             "document.getElementById('"+hidPayment.ClientID+"').value=r.razorpay_payment_id;"+
             "document.getElementById('"+hidSignature.ClientID+"').value=r.razorpay_signature;"+
             "__doPostBack('"+btnVerify.UniqueID+"','');}};if(typeof Razorpay==='undefined'){alert('Razorpay checkout could not load.');return;}new Razorpay(o).open();})();";
            ClientScript.RegisterStartupScript(GetType(),"RazorpayCheckout",script,true);
            Bind();
            Input.Message(lblMessage,"Payment order created. Complete checkout or close it without paying.",false);
        }
        catch(ArgumentException ex){Input.Message(lblMessage,ex.Message,true);}
        catch(Exception){Input.Message(lblMessage,"Unable to create the payment order. Check provider credentials and connectivity.",true);}
    }
    protected void btnVerify_Click(object sender,EventArgs e)
    {
        try
        {
            GatewayService.VerifyPayment(hidOrder.Value,hidPayment.Value,hidSignature.Value);
            Input.Message(lblMessage,"Gateway payment verified and pass marked Paid. Open the receipt from Bus Passes.",false);
            Bind();
        }
        catch(ArgumentException ex){Input.Message(lblMessage,ex.Message,true);}
        catch(Exception){Input.Message(lblMessage,"Payment could not be verified. Do not mark it paid manually; check provider dashboard.",true);}
    }
}

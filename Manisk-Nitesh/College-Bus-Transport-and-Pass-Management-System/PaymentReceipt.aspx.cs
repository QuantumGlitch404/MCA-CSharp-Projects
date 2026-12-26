using System;
using System.Data;
using System.Web;
public partial class PaymentReceipt:SecurePage
{
    protected void Page_Load(object sender,EventArgs e)
    {
        int id;if(!Int32.TryParse(Request.QueryString["id"],out id)||id<1){litReceipt.Text="Invalid pass.";return;}
        var t=Db.Table(@"SELECT bp.PassNumber,bp.PaymentStatus,bp.Amount,bp.IssuedOn,s.FullName,s.EnrollmentNo,
          r.RouteName,bp.ValidFrom,bp.ValidTo,go.PaymentId,go.VerifiedAt
          FROM dbo.BusPasses bp JOIN dbo.TransportRequests tr ON tr.RequestId=bp.RequestId
          JOIN dbo.Students s ON s.StudentId=tr.StudentId JOIN dbo.Routes r ON r.RouteId=tr.RouteId
          OUTER APPLY (SELECT TOP 1 PaymentId,VerifiedAt FROM dbo.GatewayOrders
            WHERE PassId=bp.PassId AND Status='Paid' ORDER BY VerifiedAt DESC) go
          WHERE bp.PassId=@id",Db.P("@id",id));
        if(t.Rows.Count==0){litReceipt.Text="Receipt not found.";return;}
        var r=t.Rows[0];if(Convert.ToString(r["PaymentStatus"])!="Paid"){litReceipt.Text="Receipt unavailable: payment is pending.";return;}
        Func<string,string> htmlEncode = value => HttpUtility.HtmlEncode(value);
        string source=r["PaymentId"]==DBNull.Value?"Manual payment status recorded by administrator":"Verified Razorpay gateway payment";
        string[] labels={"Receipt Reference","Student","Enrollment","Route","Pass Validity","Amount","Payment Status","Payment Source","Gateway Payment ID"};
        string[] values={Convert.ToString(r["PassNumber"]),Convert.ToString(r["FullName"]),Convert.ToString(r["EnrollmentNo"]),
          Convert.ToString(r["RouteName"]),Convert.ToDateTime(r["ValidFrom"]).ToString("dd MMM yyyy")+" - "+Convert.ToDateTime(r["ValidTo"]).ToString("dd MMM yyyy"),
          "INR "+Convert.ToDecimal(r["Amount"]).ToString("N2"),"Paid",source,r["PaymentId"]==DBNull.Value?"Not applicable":Convert.ToString(r["PaymentId"])};
        var sb=new System.Text.StringBuilder("<table>");
        for(int i=0;i<labels.Length;i++)sb.Append("<tr><th>").Append(htmlEncode(labels[i])).Append("</th><td>").Append(htmlEncode(values[i])).Append("</td></tr>");
        litReceipt.Text=sb.Append("</table>").ToString();
    }
}

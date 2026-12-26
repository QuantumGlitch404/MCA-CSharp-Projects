using System;
using System.Data;
using System.Web;
public partial class PassPrint : SecurePage
{
    protected void Page_Load(object sender,EventArgs e)
    {
        int id;if(!Int32.TryParse(Request.QueryString["id"],out id)||id<=0){Response.StatusCode=400;Response.End();return;}
        var t=Db.Table(@"SELECT bp.PassNumber,s.FullName,s.EnrollmentNo,r.RouteName,b.BusNumber,st.StopName,
         bp.ValidFrom,bp.ValidTo,bp.PaymentStatus,bp.Amount FROM dbo.BusPasses bp
         JOIN dbo.TransportRequests tr ON tr.RequestId=bp.RequestId
         JOIN dbo.Students s ON s.StudentId=tr.StudentId JOIN dbo.Routes r ON r.RouteId=tr.RouteId
         JOIN dbo.Buses b ON b.BusId=r.BusId JOIN dbo.Stops st ON st.StopId=tr.StopId
         WHERE bp.PassId=@id",Db.P("@id",id));
        if(t.Rows.Count==0){Response.StatusCode=404;Response.End();return;}
        DataRow x=t.Rows[0];
        litNumber.Text=H(x["PassNumber"]);litStudent.Text=H(x["FullName"]);
        litEnrollment.Text=H(x["EnrollmentNo"]);litRoute.Text=H(x["RouteName"])+" / "+H(x["BusNumber"]);
        litStop.Text=H(x["StopName"]);
        litValidity.Text=Convert.ToDateTime(x["ValidFrom"]).ToString("dd MMM yyyy")+" - "+Convert.ToDateTime(x["ValidTo"]).ToString("dd MMM yyyy");
        litPayment.Text=H(x["PaymentStatus"]);litAmount.Text="INR "+Convert.ToDecimal(x["Amount"]).ToString("N2");
    }
    private string H(object value){return HttpUtility.HtmlEncode(Convert.ToString(value));}
}

using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI.WebControls;

public partial class Passes : SecurePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;
        BindRequests(); BindGrid(); Clear();
    }

    private void BindRequests()
    {
        ddlRequest.DataSource=Db.Table(@"
            SELECT tr.RequestId,s.EnrollmentNo+' - '+s.FullName+' / '+r.RouteName AS DisplayName
            FROM dbo.TransportRequests tr
            JOIN dbo.Students s ON s.StudentId=tr.StudentId
            JOIN dbo.Routes r ON r.RouteId=tr.RouteId
            WHERE tr.Status='Approved' AND s.IsActive=1
            ORDER BY s.FullName");
        ddlRequest.DataValueField="RequestId";
        ddlRequest.DataTextField="DisplayName";
        ddlRequest.DataBind();
        ddlRequest.Items.Insert(0,new ListItem("Select Approved Request","0"));
    }

    private void BindGrid()
    {
        string search=txtSearch.Text.Trim();
        gvPasses.DataSource=Db.Table(@"
            SELECT bp.PassId,bp.PassNumber,s.FullName,r.RouteName,
                   bp.ValidFrom,bp.ValidTo,bp.Amount,bp.PaymentStatus
            FROM dbo.BusPasses bp
            JOIN dbo.TransportRequests tr ON tr.RequestId=bp.RequestId
            JOIN dbo.Students s ON s.StudentId=tr.StudentId
            JOIN dbo.Routes r ON r.RouteId=tr.RouteId
            WHERE @search='' OR bp.PassNumber LIKE @like OR s.FullName LIKE @like
                  OR r.RouteName LIKE @like OR s.EnrollmentNo LIKE @like
            ORDER BY bp.IssuedOn DESC,bp.PassId DESC",
            Db.P("@search",search),Db.P("@like","%"+search+"%"));
        gvPasses.DataBind();
    }

    private void Clear()
    {
        hidId.Value="";
        if (ddlRequest.Items.Count > 0) ddlRequest.SelectedIndex=0;
        txtFrom.Text=DateTime.Today.ToString("yyyy-MM-dd");
        txtTo.Text=DateTime.Today.AddMonths(1).ToString("yyyy-MM-dd");
        txtAmount.Text="";
        ddlPayment.SelectedValue="Pending";
    }

    protected void btnClear_Click(object sender, EventArgs e) { Clear(); }
    protected void btnSearch_Click(object sender, EventArgs e) { BindGrid(); }

    private void ParseDetails(out DateTime from, out DateTime to, out decimal amount)
    {
        from=Input.Date(txtFrom.Text,"Valid from");
        to=Input.Date(txtTo.Text,"Valid until");
        if (!Decimal.TryParse(txtAmount.Text,NumberStyles.Number,CultureInfo.InvariantCulture,out amount))
            throw new ArgumentException("Enter a valid fare using digits and an optional decimal point.");
    }

    protected void btnIssue_Click(object sender, EventArgs e)
    {
        try
        {
            int request=Input.SelectId(ddlRequest,"approved request");
            DateTime from,to;decimal amount;
            ParseDetails(out from,out to,out amount);
            string pass=PassService.Issue(request,from,to,amount,ddlPayment.SelectedValue);
            Clear(); BindGrid();
            Input.Message(lblMessage,"Bus pass created: "+pass,false);
        }
        catch (ArgumentException ex) { Input.Message(lblMessage,ex.Message,true); }
        catch (SqlException) { Input.Message(lblMessage,"Database error while issuing the pass.",true); }
    }

    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            int passId;
            if (!Int32.TryParse(hidId.Value,out passId) || passId <= 0)
                throw new ArgumentException("Select a pass using Edit before clicking Update.");
            DateTime from,to;decimal amount;
            ParseDetails(out from,out to,out amount);
            PassService.Update(passId,from,to,amount,ddlPayment.SelectedValue);
            Clear(); BindGrid();
            Input.Message(lblMessage,"Bus pass updated.",false);
        }
        catch (ArgumentException ex) { Input.Message(lblMessage,ex.Message,true); }
        catch (SqlException) { Input.Message(lblMessage,"Database error while updating the pass.",true); }
    }

    protected void gvPasses_SelectedIndexChanged(object sender, EventArgs e)
    {
        int id=Convert.ToInt32(gvPasses.SelectedDataKey.Value);
        DataTable t=Db.Table(@"SELECT bp.PassId,bp.RequestId,bp.ValidFrom,bp.ValidTo,
               bp.Amount,bp.PaymentStatus,s.FullName,r.RouteName
            FROM dbo.BusPasses bp
            JOIN dbo.TransportRequests tr ON tr.RequestId=bp.RequestId
            JOIN dbo.Students s ON s.StudentId=tr.StudentId
            JOIN dbo.Routes r ON r.RouteId=tr.RouteId
            WHERE bp.PassId=@id",Db.P("@id",id));
        if (t.Rows.Count == 0)
        { Input.Message(lblMessage,"Pass no longer exists.",true); return; }
        DataRow row=t.Rows[0];
        string requestId=row["RequestId"].ToString();
        ListItem option=ddlRequest.Items.FindByValue(requestId);
        if (option == null)
        {
            // Existing historical records may refer to inactive students.
            ddlRequest.Items.Add(new ListItem("Existing: "+row["FullName"]+" / "+row["RouteName"],requestId));
        }
        ddlRequest.SelectedValue=requestId;
        hidId.Value=id.ToString();
        txtFrom.Text=Convert.ToDateTime(row["ValidFrom"]).ToString("yyyy-MM-dd");
        txtTo.Text=Convert.ToDateTime(row["ValidTo"]).ToString("yyyy-MM-dd");
        txtAmount.Text=Convert.ToDecimal(row["Amount"]).ToString("0.00",CultureInfo.InvariantCulture);
        ddlPayment.SelectedValue=row["PaymentStatus"].ToString();
        Input.Message(lblMessage,"Pass loaded. Modify validity, amount, or payment, then click Update Bus Pass.",false);
    }

    protected void gvPasses_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName != "MarkPaid" && e.CommandName != "DeletePass") return;
        int id;
        if (!Int32.TryParse(Convert.ToString(e.CommandArgument),out id) || id <= 0)
        { Input.Message(lblMessage,"Invalid pass selection.",true);return; }
        try
        {
            int count;
            if (e.CommandName == "DeletePass")
            {
                count=Db.Run("DELETE FROM dbo.BusPasses WHERE PassId=@id",Db.P("@id",id));
                Clear(); gvPasses.SelectedIndex=-1;
                BindGrid();
                Input.Message(lblMessage,count==1 ? "Bus pass deleted." : "Pass not found.",count != 1);
            }
            else
            {
                count=Db.Run(@"UPDATE dbo.BusPasses SET PaymentStatus='Paid'
                    WHERE PassId=@id AND PaymentStatus='Pending'",Db.P("@id",id));
                BindGrid();
                Input.Message(lblMessage,count==1 ? "Payment marked as paid." : "Payment status already updated.",count != 1);
            }
        }
        catch (SqlException) { Input.Message(lblMessage,"Could not change the pass record.",true); }
    }
}

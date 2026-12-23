<%@ Page Language="C#" %>
<script runat="server">
protected void Page_Load(object sender, EventArgs e)
{
    if (Session["UserID"] != null)
        Response.Redirect(Convert.ToString(Session["Role"]) == "Admin" ? "~/Admin/AdminDashboard.aspx" : "~/UserDashboard.aspx");
    else
        Response.Redirect("~/Login.aspx");
}
</script>

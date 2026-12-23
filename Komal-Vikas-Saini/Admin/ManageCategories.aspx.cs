using System;
using System.Data.SqlClient;

public partial class ManageCategories : AdminPage
{
    protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) BindGrid(); }
    private void BindGrid()
    {
        gvCategories.DataSource = Db.GetTable("SELECT CategoryID,CategoryName,Description,IsActive FROM ServiceCategories ORDER BY CategoryName");
        gvCategories.DataBind();
    }
    protected void btnAdd_Click(object sender, EventArgs e)
    {
        if (txtCategory.Text.Trim() == "") { lblMessage.Text = "Enter category name."; return; }
        try
        {
            Db.Execute("INSERT INTO ServiceCategories(CategoryName,Description,IsActive) VALUES(@N,@D,1)",
                new SqlParameter("@N", txtCategory.Text.Trim()), new SqlParameter("@D", txtDescription.Text.Trim()));
            lblMessage.Text = "Category added."; lblMessage.CssClass = "message success"; txtCategory.Text = ""; txtDescription.Text = ""; BindGrid();
        }
        catch { lblMessage.Text = "Category already exists or could not be saved."; }
    }
}

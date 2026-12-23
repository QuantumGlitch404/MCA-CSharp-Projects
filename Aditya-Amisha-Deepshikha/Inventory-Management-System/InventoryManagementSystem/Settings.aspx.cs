using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace InventoryManagementSystem
{
    public partial class Settings : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] == null || Session["UserID"] == null)
            {
                Response.Redirect("~/Login.aspx?msg=unauthorized");
                return;
            }

            if (!IsPostBack)
            {
                LoadConfigurationInfo();
            }
        }

        private void LoadConfigurationInfo()
        {
            litJwtIssuer.Text = ConfigurationManager.AppSettings["JwtIssuer"] ?? "InventoryProAuth";

            string rzpKey = ConfigurationManager.AppSettings["RazorpayKeyId"] ?? "rzp_test_placeholder_key";
            if (rzpKey.Length > 8)
            {
                litRazorpayKeyMasked.Text = rzpKey.Substring(0, 8) + "*******";
            }
            else
            {
                litRazorpayKeyMasked.Text = rzpKey;
            }
        }

        protected void BtnTestDbConnection_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*), @@SERVERNAME, DB_NAME() FROM dbo.Products", con))
                    {
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                int productCount = Convert.ToInt32(rdr[0]);
                                string serverName = rdr[1].ToString();
                                string dbName = rdr[2].ToString();
                                pnlAlert.Visible = true;
                                pnlAlert.CssClass = "alert alert-success alert-dismissible fade show";
                                litAlertMessage.Text = string.Format("<strong>Success:</strong> Connected to permanent SQL Server instance <code>{0}</code> (Database: <strong>{1}</strong>). Queried {2} products.", Server.HtmlEncode(serverName), Server.HtmlEncode(dbName), productCount);
                                lblDbStatusBadge.Text = "ONLINE";
                                lblDbStatusBadge.CssClass = "status-pill bg-success text-white";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                pnlAlert.Visible = true;
                pnlAlert.CssClass = "alert alert-danger alert-dismissible fade show";
                litAlertMessage.Text = "Database connection test failed: " + ex.Message;
                lblDbStatusBadge.Text = "OFFLINE";
                lblDbStatusBadge.CssClass = "status-pill bg-danger text-white";
            }
        }
    }
}

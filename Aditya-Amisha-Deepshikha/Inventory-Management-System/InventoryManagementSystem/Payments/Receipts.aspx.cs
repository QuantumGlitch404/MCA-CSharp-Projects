using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace InventoryManagementSystem.Payments
{
    public partial class Receipts : Page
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
                LoadReceipts();
            }
        }

        private void LoadReceipts()
        {
            try
            {
                string search = txtReceiptSearch.Text.Trim();
                string status = ddlStatus.SelectedValue;

                string query = @"
                    SELECT PaymentID, ReceiptNumber, OrderId, TransactionId, CustomerName, CustomerContact, Amount, PaymentMethod, PaymentStatus, PaymentDate
                    FROM dbo.Payments
                    WHERE (@Search = '' OR ReceiptNumber LIKE '%' + @Search + '%' OR CustomerName LIKE '%' + @Search + '%' OR TransactionId LIKE '%' + @Search + '%')
                      AND (@Status = 'All' OR PaymentStatus = @Status)
                    ORDER BY PaymentDate DESC;";

                SqlParameter[] p = new SqlParameter[]
                {
                    new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = search },
                    new SqlParameter("@Status", SqlDbType.NVarChar, 30) { Value = status }
                };

                DataTable dt = DBConnection.ExecuteDataTable(query, p);
                gvReceipts.DataSource = dt;
                gvReceipts.DataBind();

                lblReceiptCount.Text = dt != null ? dt.Rows.Count.ToString("N0") : "0";
            }
            catch (Exception ex)
            {
                pnlAlert.Visible = true;
                litAlertMessage.Text = "Error loading receipts: " + ex.Message;
            }
        }

        protected void BtnSearchReceipts_Click(object sender, EventArgs e)
        {
            LoadReceipts();
        }

        protected void BtnReset_Click(object sender, EventArgs e)
        {
            txtReceiptSearch.Text = string.Empty;
            ddlStatus.SelectedValue = "All";
            LoadReceipts();
        }

        protected void FilterChanged(object sender, EventArgs e)
        {
            LoadReceipts();
        }
    }
}

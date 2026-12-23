using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InventoryManagementSystem.Stock
{
    public partial class StockManagement : Page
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
                LoadCategoryFilter();
                LoadAdjustProductDropdown();
                LoadStockKPIs();
                LoadStockGrid();
            }
        }

        private void LoadCategoryFilter()
        {
            try
            {
                string query = "SELECT DISTINCT Category FROM dbo.Products ORDER BY Category ASC";
                DataTable dt = DBConnection.ExecuteDataTable(query);

                ddlCategory.Items.Clear();
                ddlCategory.Items.Add(new ListItem("All Categories", "All"));

                foreach (DataRow row in dt.Rows)
                {
                    ddlCategory.Items.Add(new ListItem(row["Category"].ToString(), row["Category"].ToString()));
                }
            }
            catch { }
        }

        private void LoadAdjustProductDropdown()
        {
            try
            {
                string query = "SELECT ProductID, ProductName, Quantity FROM dbo.Products ORDER BY ProductName ASC";
                DataTable dt = DBConnection.ExecuteDataTable(query);

                ddlAdjustProduct.Items.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    string text = string.Format("{0} (Current Stock: {1})", row["ProductName"], row["Quantity"]);
                    ddlAdjustProduct.Items.Add(new ListItem(text, row["ProductID"].ToString()));
                }
            }
            catch { }
        }

        private void LoadStockKPIs()
        {
            try
            {
                string query = @"
                    SELECT 
                        ISNULL(SUM(Quantity), 0) AS TotalUnits,
                        ISNULL(SUM(Quantity * PurchasePrice), 0.00) AS TotalValuation,
                        COUNT(CASE WHEN Quantity <= MinimumStock AND Quantity > 0 THEN 1 END) AS LowStockCount,
                        COUNT(CASE WHEN Quantity = 0 THEN 1 END) AS OutOfStockCount
                    FROM dbo.Products;";

                DataTable dt = DBConnection.ExecuteDataTable(query);
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    lblTotalUnits.Text = Convert.ToInt32(row["TotalUnits"]).ToString("N0");
                    lblTotalValuation.Text = string.Format("&#8377;{0:N2}", Convert.ToDecimal(row["TotalValuation"]));
                    lblLowStockCount.Text = Convert.ToInt32(row["LowStockCount"]).ToString("N0");
                    lblOutOfStockCount.Text = Convert.ToInt32(row["OutOfStockCount"]).ToString("N0");
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading stock KPIs: " + ex.Message, "danger");
            }
        }

        private void LoadStockGrid()
        {
            try
            {
                string search = txtSearch.Text.Trim();
                string category = ddlCategory.SelectedValue;
                string status = ddlStockStatus.SelectedValue;

                string query = @"
                    SELECT ProductID, ProductName, Category, SupplierName, PurchasePrice, SellingPrice, Quantity, MinimumStock, StockStatus, TotalStockValue
                    FROM dbo.vw_ProductStockStatus
                    WHERE (@Search = '' OR ProductName LIKE '%' + @Search + '%' OR Category LIKE '%' + @Search + '%')
                      AND (@Category = 'All' OR Category = @Category)
                      AND (@Status = 'All' OR StockStatus = @Status)
                    ORDER BY Quantity ASC, ProductName ASC;";

                SqlParameter[] p = new SqlParameter[]
                {
                    new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = search },
                    new SqlParameter("@Category", SqlDbType.NVarChar, 50) { Value = category },
                    new SqlParameter("@Status", SqlDbType.NVarChar, 30) { Value = status }
                };

                DataTable dt = DBConnection.ExecuteDataTable(query, p);
                gvStock.DataSource = dt;
                gvStock.DataBind();
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading stock records: " + ex.Message, "danger");
            }
        }

        protected void BtnFilter_Click(object sender, EventArgs e)
        {
            LoadStockGrid();
        }

        protected void FilterChanged(object sender, EventArgs e)
        {
            LoadStockGrid();
        }

        protected void BtnApplyAdjustment_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int productId;
            if (!int.TryParse(ddlAdjustProduct.SelectedValue, out productId))
            {
                ShowAlert("Please select a product.", "warning");
                return;
            }

            int qty;
            if (!int.TryParse(txtAdjustQuantity.Text.Trim(), out qty) || qty <= 0)
            {
                ShowAlert("Quantity must be a positive integer greater than zero.", "danger");
                return;
            }

            string adjustType = ddlAdjustType.SelectedValue;
            string reason = txtAdjustReason.Text.Trim();
            string username = Session["Username"].ToString();

            try
            {
                string updateQuery = "";
                if (adjustType == "ADD")
                {
                    updateQuery = "UPDATE dbo.Products SET Quantity = Quantity + @Qty WHERE ProductID = @ProductID";
                }
                else if (adjustType == "DEDUCT")
                {
                    updateQuery = "UPDATE dbo.Products SET Quantity = CASE WHEN Quantity >= @Qty THEN Quantity - @Qty ELSE 0 END WHERE ProductID = @ProductID";
                }
                else if (adjustType == "THRESHOLD")
                {
                    updateQuery = "UPDATE dbo.Products SET MinimumStock = @Qty WHERE ProductID = @ProductID";
                }

                SqlParameter[] p = new SqlParameter[]
                {
                    new SqlParameter("@Qty", SqlDbType.Int) { Value = qty },
                    new SqlParameter("@ProductID", SqlDbType.Int) { Value = productId }
                };

                DBConnection.ExecuteNonQuery(updateQuery, p);

                // Fetch new state for notification check
                DataTable dt = DBConnection.ExecuteDataTable("SELECT ProductName, Quantity, MinimumStock FROM dbo.Products WHERE ProductID = " + productId);
                if (dt != null && dt.Rows.Count > 0)
                {
                    string pName = dt.Rows[0]["ProductName"].ToString();
                    int newQty = Convert.ToInt32(dt.Rows[0]["Quantity"]);
                    int minStock = Convert.ToInt32(dt.Rows[0]["MinimumStock"]);

                    NotificationService.AddNotification(
                        "Stock Adjustment Applied",
                        string.Format("Stock adjustment ({0} {1} units) applied to '{2}' by {3}. Reason: {4}.", adjustType, qty, pName, username, string.IsNullOrEmpty(reason) ? "Manual audit" : reason),
                        "System",
                        "~/Stock/StockManagement.aspx"
                    );

                    if (newQty == 0)
                    {
                        NotificationService.AddNotification(
                            "Critical Out of Stock Alert",
                            string.Format("Product '{0}' reached 0 units remaining after stock adjustment.", pName),
                            "OutOfStock",
                            "~/Reports/LowStock.aspx"
                        );
                    }
                    else if (newQty <= minStock)
                    {
                        NotificationService.AddNotification(
                            "Low Stock Warning",
                            string.Format("Product '{0}' is now at LOW STOCK ({1} units remaining, Min threshold: {2}).", pName, newQty, minStock),
                            "LowStock",
                            "~/Reports/LowStock.aspx"
                        );
                    }
                }

                txtAdjustQuantity.Text = string.Empty;
                txtAdjustReason.Text = string.Empty;

                ShowAlert("Stock adjustment applied successfully!", "success");
                LoadStockKPIs();
                LoadStockGrid();
                LoadAdjustProductDropdown();
            }
            catch (Exception ex)
            {
                ShowAlert("Error updating stock: " + ex.Message, "danger");
            }
        }

        private void ShowAlert(string message, string alertType)
        {
            pnlAlert.Visible = true;
            pnlAlert.CssClass = string.Format("alert alert-{0} alert-dismissible fade show", alertType);
            litAlertMessage.Text = message;
        }
    }
}

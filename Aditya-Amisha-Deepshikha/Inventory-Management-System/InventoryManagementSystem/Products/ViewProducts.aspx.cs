using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InventoryManagementSystem.Products
{
    public partial class ViewProducts : Page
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
                string msg = Request.QueryString["msg"];
                if (string.Equals(msg, "added", StringComparison.OrdinalIgnoreCase))
                {
                    ShowAlert("New product has been added successfully.", "success");
                }
                else if (string.Equals(msg, "updated", StringComparison.OrdinalIgnoreCase))
                {
                    ShowAlert("Product details have been updated successfully.", "success");
                }

                PopulateCategories();
                BindProductsGrid();
            }
        }

        private void PopulateCategories()
        {
            try
            {
                DataTable dt = DBConnection.ExecuteDataTable("SELECT DISTINCT Category FROM dbo.Products ORDER BY Category ASC");
                ddlCategoryFilter.Items.Clear();
                ddlCategoryFilter.Items.Add(new ListItem("All Categories", ""));

                foreach (DataRow row in dt.Rows)
                {
                    string cat = row["Category"].ToString();
                    ddlCategoryFilter.Items.Add(new ListItem(cat, cat));
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading categories: " + ex.Message, "danger");
            }
        }

        private void BindProductsGrid()
        {
            try
            {
                string query = @"
                    SELECT 
                        p.ProductID, 
                        p.ProductName, 
                        p.Category, 
                        s.SupplierName,
                        p.PurchasePrice, 
                        p.SellingPrice, 
                        p.Quantity, 
                        p.MinimumStock
                    FROM dbo.Products p
                    INNER JOIN dbo.Suppliers s ON p.SupplierID = s.SupplierID
                    WHERE 1 = 1 ";

                List<SqlParameter> paramList = new List<SqlParameter>();

                // Search Filter
                string searchTerm = txtSearch.Text.Trim();
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query += " AND (p.ProductName LIKE @Search OR p.Category LIKE @Search) ";
                    paramList.Add(new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = "%" + searchTerm + "%" });
                }

                // Category Filter
                string selectedCategory = ddlCategoryFilter.SelectedValue;
                if (!string.IsNullOrEmpty(selectedCategory))
                {
                    query += " AND p.Category = @Category ";
                    paramList.Add(new SqlParameter("@Category", SqlDbType.NVarChar, 50) { Value = selectedCategory });
                }

                // Stock Level Filter
                string selectedStock = ddlStockFilter.SelectedValue;
                if (string.Equals(selectedStock, "InStock", StringComparison.OrdinalIgnoreCase))
                {
                    query += " AND p.Quantity > p.MinimumStock ";
                }
                else if (string.Equals(selectedStock, "LowStock", StringComparison.OrdinalIgnoreCase))
                {
                    query += " AND (p.Quantity <= p.MinimumStock AND p.Quantity > 0) ";
                }
                else if (string.Equals(selectedStock, "OutOfStock", StringComparison.OrdinalIgnoreCase))
                {
                    query += " AND p.Quantity = 0 ";
                }

                query += " ORDER BY p.ProductID DESC";

                DataTable dt = DBConnection.ExecuteDataTable(query, paramList.ToArray());
                gvProducts.DataSource = dt;
                gvProducts.DataBind();

                lblProductCount.Text = (dt != null ? dt.Rows.Count.ToString("N0") : "0");
            }
            catch (Exception ex)
            {
                ShowAlert("Failed to load products: " + ex.Message, "danger");
            }
        }

        protected void BtnFilter_Click(object sender, EventArgs e)
        {
            gvProducts.PageIndex = 0;
            BindProductsGrid();
        }

        protected void BtnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            ddlCategoryFilter.SelectedIndex = 0;
            ddlStockFilter.SelectedIndex = 0;
            gvProducts.PageIndex = 0;
            BindProductsGrid();
        }

        protected void gvProducts_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvProducts.PageIndex = e.NewPageIndex;
            BindProductsGrid();
        }

        protected void gvProducts_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int productId = Convert.ToInt32(gvProducts.DataKeys[e.RowIndex].Value);

                // Business Rule Check: Verify if product exists in any transaction history
                SqlParameter[] checkParams = new SqlParameter[]
                {
                    new SqlParameter("@ProductID", SqlDbType.Int) { Value = productId }
                };

                string checkQuery = @"
                    SELECT 
                        (SELECT COUNT(*) FROM dbo.PurchaseItems WHERE ProductID = @ProductID) +
                        (SELECT COUNT(*) FROM dbo.SaleItems WHERE ProductID = @ProductID) AS TxCount";

                int txCount = Convert.ToInt32(DBConnection.ExecuteScalar(checkQuery, checkParams));

                if (txCount > 0)
                {
                    ShowAlert(string.Format("Cannot delete Product ID #{0}: It is referenced in {1} past purchase/sales transaction(s). Removing it would corrupt audit records.", productId, txCount), "danger");
                    return;
                }

                // If safe, perform deletion
                SqlParameter[] deleteParams = new SqlParameter[]
                {
                    new SqlParameter("@ProductID", SqlDbType.Int) { Value = productId }
                };

                int rows = DBConnection.ExecuteNonQuery("DELETE FROM dbo.Products WHERE ProductID = @ProductID", deleteParams);
                if (rows > 0)
                {
                    ShowAlert(string.Format("Product ID #{0} deleted successfully.", productId), "success");
                    BindProductsGrid();
                }
                else
                {
                    ShowAlert("Product could not be deleted or was already removed.", "warning");
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error deleting product: " + ex.Message, "danger");
            }
        }

        private void ShowAlert(string message, string alertType)
        {
            pnlAlert.Visible = true;
            pnlAlert.CssClass = string.Format("alert alert-{0} alert-dismissible fade show", alertType);
            litAlertMessage.Text = string.Format("<i class='bi bi-info-circle-fill me-2'></i>{0}", message);
        }
    }
}

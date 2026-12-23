using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InventoryManagementSystem.Reports
{
    public partial class StockReport : Page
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
                PopulateCategories();
                BindStockReport();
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
                ShowAlert("Failed to load categories: " + ex.Message);
            }
        }

        private void BindStockReport()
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
                        p.MinimumStock,
                        CAST((p.Quantity * p.PurchasePrice) AS DECIMAL(14,2)) AS TotalCostValue,
                        CAST((p.Quantity * p.SellingPrice) AS DECIMAL(14,2)) AS TotalRetailValue
                    FROM dbo.Products p
                    INNER JOIN dbo.Suppliers s ON p.SupplierID = s.SupplierID
                    WHERE 1 = 1 ";

                List<SqlParameter> paramList = new List<SqlParameter>();

                // Search Box
                string search = txtSearch.Text.Trim();
                if (!string.IsNullOrEmpty(search))
                {
                    query += " AND (p.ProductName LIKE @Search OR p.Category LIKE @Search OR s.SupplierName LIKE @Search) ";
                    paramList.Add(new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = "%" + search + "%" });
                }

                // Category Filter
                string category = ddlCategoryFilter.SelectedValue;
                if (!string.IsNullOrEmpty(category))
                {
                    query += " AND p.Category = @Category ";
                    paramList.Add(new SqlParameter("@Category", SqlDbType.NVarChar, 50) { Value = category });
                }

                // Stock Filter
                string stockFilter = ddlStockFilter.SelectedValue;
                if (string.Equals(stockFilter, "InStock", StringComparison.OrdinalIgnoreCase))
                {
                    query += " AND p.Quantity > p.MinimumStock ";
                }
                else if (string.Equals(stockFilter, "LowStock", StringComparison.OrdinalIgnoreCase))
                {
                    query += " AND (p.Quantity <= p.MinimumStock AND p.Quantity > 0) ";
                }
                else if (string.Equals(stockFilter, "OutOfStock", StringComparison.OrdinalIgnoreCase))
                {
                    query += " AND p.Quantity = 0 ";
                }

                query += " ORDER BY p.ProductName ASC";

                DataTable dt = DBConnection.ExecuteDataTable(query, paramList.ToArray());
                gvStockReport.DataSource = dt;
                gvStockReport.DataBind();

                // Compute Valuation Metrics
                int totalSkus = (dt != null ? dt.Rows.Count : 0);
                int totalUnits = 0;
                decimal totalCost = 0;
                decimal totalRetail = 0;

                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        totalUnits += Convert.ToInt32(row["Quantity"]);
                        totalCost += Convert.ToDecimal(row["TotalCostValue"]);
                        totalRetail += Convert.ToDecimal(row["TotalRetailValue"]);
                    }
                }

                lblTotalSkus.Text = totalSkus.ToString("N0");
                lblTotalUnits.Text = totalUnits.ToString("N0");
                lblTotalCostValuation.Text = string.Format("&#8377;{0:N2}", totalCost);
                lblTotalRetailValuation.Text = string.Format("&#8377;{0:N2}", totalRetail);
                lblRowCount.Text = totalSkus.ToString("N0");
            }
            catch (Exception ex)
            {
                ShowAlert("Failed to load stock valuation report: " + ex.Message);
            }
        }

        protected void BtnFilter_Click(object sender, EventArgs e)
        {
            gvStockReport.PageIndex = 0;
            BindStockReport();
        }

        protected void BtnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            ddlCategoryFilter.SelectedIndex = 0;
            ddlStockFilter.SelectedIndex = 0;
            gvStockReport.PageIndex = 0;
            BindStockReport();
        }

        protected void gvStockReport_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvStockReport.PageIndex = e.NewPageIndex;
            BindStockReport();
        }

        private void ShowAlert(string message)
        {
            pnlAlert.Visible = true;
            litAlertMessage.Text = string.Format("<i class='bi bi-info-circle-fill me-2'></i>{0}", message);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InventoryManagementSystem.Reports
{
    public partial class LowStock : Page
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
                BindLowStockGrid();
            }
        }

        private void BindLowStockGrid()
        {
            try
            {
                string query = @"
                    SELECT 
                        p.ProductID,
                        p.ProductName,
                        p.Category,
                        s.SupplierName,
                        s.ContactNumber,
                        p.PurchasePrice,
                        p.Quantity,
                        p.MinimumStock,
                        (p.MinimumStock - p.Quantity) AS Shortage,
                        CAST(((p.MinimumStock - p.Quantity) * p.PurchasePrice) AS DECIMAL(12,2)) AS ReplenishmentCost
                    FROM dbo.Products p
                    INNER JOIN dbo.Suppliers s ON p.SupplierID = s.SupplierID
                    WHERE p.Quantity <= p.MinimumStock ";

                List<SqlParameter> paramList = new List<SqlParameter>();

                // Search keyword
                string search = txtSearch.Text.Trim();
                if (!string.IsNullOrEmpty(search))
                {
                    query += " AND (p.ProductName LIKE @Search OR p.Category LIKE @Search OR s.SupplierName LIKE @Search) ";
                    paramList.Add(new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = "%" + search + "%" });
                }

                // Severity Filter
                string severity = ddlSeverityFilter.SelectedValue;
                if (string.Equals(severity, "OutOfStock", StringComparison.OrdinalIgnoreCase))
                {
                    query += " AND p.Quantity = 0 ";
                }
                else if (string.Equals(severity, "LowStock", StringComparison.OrdinalIgnoreCase))
                {
                    query += " AND p.Quantity > 0 ";
                }

                query += " ORDER BY p.Quantity ASC, (p.MinimumStock - p.Quantity) DESC";

                DataTable dt = DBConnection.ExecuteDataTable(query, paramList.ToArray());
                gvLowStock.DataSource = dt;
                gvLowStock.DataBind();

                // Compute Summary KPI Stat Cards
                int totalAlerts = (dt != null ? dt.Rows.Count : 0);
                int outOfStock = 0;
                int lowStock = 0;
                decimal estCost = 0;

                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        int q = Convert.ToInt32(row["Quantity"]);
                        if (q == 0) outOfStock++;
                        else lowStock++;

                        estCost += Convert.ToDecimal(row["ReplenishmentCost"]);
                    }
                }

                lblTotalAlerts.Text = totalAlerts.ToString("N0");
                lblOutOfStockCount.Text = outOfStock.ToString("N0");
                lblLowStockCount.Text = lowStock.ToString("N0");
                lblEstRestockCost.Text = string.Format("&#8377;{0:N2}", estCost);
                lblItemCountBadge.Text = totalAlerts.ToString("N0");
            }
            catch (Exception ex)
            {
                ShowAlert("Failed to load low stock inventory: " + ex.Message, "danger");
            }
        }

        protected void BtnFilter_Click(object sender, EventArgs e)
        {
            gvLowStock.PageIndex = 0;
            BindLowStockGrid();
        }

        protected void BtnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            ddlSeverityFilter.SelectedIndex = 0;
            gvLowStock.PageIndex = 0;
            BindLowStockGrid();
        }

        protected void gvLowStock_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvLowStock.PageIndex = e.NewPageIndex;
            BindLowStockGrid();
        }

        private void ShowAlert(string message, string alertType)
        {
            pnlAlert.Visible = true;
            pnlAlert.CssClass = string.Format("alert alert-{0} alert-dismissible fade show", alertType);
            litAlertMessage.Text = string.Format("<i class='bi bi-info-circle-fill me-2'></i>{0}", message);
        }
    }
}

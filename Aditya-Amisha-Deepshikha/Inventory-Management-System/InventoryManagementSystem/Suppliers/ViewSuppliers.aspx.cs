using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InventoryManagementSystem.Suppliers
{
    public partial class ViewSuppliers : Page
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
                    ShowAlert("New supplier registered successfully.", "success");
                }
                else if (string.Equals(msg, "updated", StringComparison.OrdinalIgnoreCase))
                {
                    ShowAlert("Supplier details updated successfully.", "success");
                }

                BindSuppliersGrid();
            }
        }

        private void BindSuppliersGrid()
        {
            try
            {
                string query = @"
                    SELECT 
                        s.SupplierID, 
                        s.SupplierName, 
                        s.ContactNumber, 
                        s.Email, 
                        s.Address, 
                        s.CreatedDate,
                        COUNT(p.PurchaseID) AS TotalOrders,
                        ISNULL(SUM(p.TotalAmount), 0.00) AS TotalPurchasesAmount
                    FROM dbo.Suppliers s
                    LEFT JOIN dbo.Purchases p ON s.SupplierID = p.SupplierID
                    WHERE 1 = 1 ";

                List<SqlParameter> paramList = new List<SqlParameter>();

                string searchTerm = txtSearch.Text.Trim();
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query += " AND (s.SupplierName LIKE @Search OR s.ContactNumber LIKE @Search OR s.Email LIKE @Search) ";
                    paramList.Add(new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = "%" + searchTerm + "%" });
                }

                query += " GROUP BY s.SupplierID, s.SupplierName, s.ContactNumber, s.Email, s.Address, s.CreatedDate ";
                query += " ORDER BY s.SupplierID DESC";

                DataTable dt = DBConnection.ExecuteDataTable(query, paramList.ToArray());
                gvSuppliers.DataSource = dt;
                gvSuppliers.DataBind();

                lblSupplierCount.Text = (dt != null ? dt.Rows.Count.ToString("N0") : "0");
            }
            catch (Exception ex)
            {
                ShowAlert("Failed to load suppliers: " + ex.Message, "danger");
            }
        }

        protected void BtnFilter_Click(object sender, EventArgs e)
        {
            gvSuppliers.PageIndex = 0;
            BindSuppliersGrid();
        }

        protected void BtnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            gvSuppliers.PageIndex = 0;
            BindSuppliersGrid();
        }

        protected void gvSuppliers_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvSuppliers.PageIndex = e.NewPageIndex;
            BindSuppliersGrid();
        }

        protected void gvSuppliers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewHistory")
            {
                int supplierId = Convert.ToInt32(e.CommandArgument);
                LoadSupplierPurchaseHistory(supplierId);
            }
        }

        private void LoadSupplierPurchaseHistory(int supplierId)
        {
            try
            {
                // Retrieve Supplier Name
                SqlParameter[] nameParams = new SqlParameter[]
                {
                    new SqlParameter("@SupplierID", SqlDbType.Int) { Value = supplierId }
                };
                object nameObj = DBConnection.ExecuteScalar("SELECT SupplierName FROM dbo.Suppliers WHERE SupplierID = @SupplierID", nameParams);
                litHistorySupplierName.Text = (nameObj != null ? nameObj.ToString() : "#" + supplierId);

                // Retrieve Orders
                string historyQuery = @"
                    SELECT 
                        p.PurchaseID, 
                        p.PurchaseDate, 
                        COUNT(pi.PurchaseItemID) AS TotalItems, 
                        ISNULL(SUM(pi.Quantity), 0) AS TotalUnitsPurchased, 
                        p.TotalAmount, 
                        p.Remarks
                    FROM dbo.Purchases p
                    LEFT JOIN dbo.PurchaseItems pi ON p.PurchaseID = pi.PurchaseID
                    WHERE p.SupplierID = @SupplierID
                    GROUP BY p.PurchaseID, p.PurchaseDate, p.TotalAmount, p.Remarks
                    ORDER BY p.PurchaseDate DESC";

                SqlParameter[] histParams = new SqlParameter[]
                {
                    new SqlParameter("@SupplierID", SqlDbType.Int) { Value = supplierId }
                };

                DataTable dtHistory = DBConnection.ExecuteDataTable(historyQuery, histParams);
                gvSupplierHistory.DataSource = dtHistory;
                gvSupplierHistory.DataBind();

                pnlHistory.Visible = true;
            }
            catch (Exception ex)
            {
                ShowAlert("Failed to load purchase history: " + ex.Message, "danger");
            }
        }

        protected void BtnCloseHistory_Click(object sender, EventArgs e)
        {
            pnlHistory.Visible = false;
        }

        protected void gvSuppliers_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int supplierId = Convert.ToInt32(gvSuppliers.DataKeys[e.RowIndex].Value);

                // Safe Deletion Integrity Check: Verify if supplier is linked to products or purchases
                SqlParameter[] checkParams = new SqlParameter[]
                {
                    new SqlParameter("@SupplierID", SqlDbType.Int) { Value = supplierId }
                };

                string checkQuery = @"
                    SELECT 
                        (SELECT COUNT(*) FROM dbo.Products WHERE SupplierID = @SupplierID) +
                        (SELECT COUNT(*) FROM dbo.Purchases WHERE SupplierID = @SupplierID) AS RefCount";

                int refCount = Convert.ToInt32(DBConnection.ExecuteScalar(checkQuery, checkParams));

                if (refCount > 0)
                {
                    ShowAlert(string.Format("Cannot delete Supplier ID #{0}: This supplier is currently linked to {1} product(s) or purchase order(s). Deletion is prohibited to preserve data integrity.", supplierId, refCount), "danger");
                    return;
                }

                SqlParameter[] deleteParams = new SqlParameter[]
                {
                    new SqlParameter("@SupplierID", SqlDbType.Int) { Value = supplierId }
                };

                int rows = DBConnection.ExecuteNonQuery("DELETE FROM dbo.Suppliers WHERE SupplierID = @SupplierID", deleteParams);
                if (rows > 0)
                {
                    ShowAlert(string.Format("Supplier ID #{0} deleted successfully.", supplierId), "success");
                    BindSuppliersGrid();
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error deleting supplier: " + ex.Message, "danger");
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

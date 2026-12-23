using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InventoryManagementSystem.Purchases
{
    public partial class PurchaseReport : Page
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
                string poId = Request.QueryString["poid"];

                if (string.Equals(msg, "saved", StringComparison.OrdinalIgnoreCase))
                {
                    ShowAlert(string.Format("Purchase Order PO-{0} has been successfully recorded! Available inventory stock has been automatically increased.", poId), "success");
                }

                PopulateSuppliersFilter();

                // If supplier query param is passed (e.g. from Suppliers/ViewSuppliers.aspx)
                string querySupplier = Request.QueryString["supplierId"];
                if (!string.IsNullOrEmpty(querySupplier))
                {
                    if (ddlSupplierFilter.Items.FindByValue(querySupplier) != null)
                    {
                        ddlSupplierFilter.SelectedValue = querySupplier;
                    }
                }

                BindPurchasesGrid();
            }
        }

        private void PopulateSuppliersFilter()
        {
            try
            {
                DataTable dt = DBConnection.ExecuteDataTable("SELECT SupplierID, SupplierName FROM dbo.Suppliers ORDER BY SupplierName ASC");
                ddlSupplierFilter.Items.Clear();
                ddlSupplierFilter.Items.Add(new ListItem("All Suppliers", ""));

                foreach (DataRow row in dt.Rows)
                {
                    ddlSupplierFilter.Items.Add(new ListItem(row["SupplierName"].ToString(), row["SupplierID"].ToString()));
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Failed to load suppliers filter: " + ex.Message, "danger");
            }
        }

        private void BindPurchasesGrid()
        {
            try
            {
                string query = @"
                    SELECT 
                        p.PurchaseID, 
                        p.PurchaseDate, 
                        s.SupplierName, 
                        COUNT(pi.PurchaseItemID) AS TotalItems, 
                        ISNULL(SUM(pi.Quantity), 0) AS TotalUnitsPurchased, 
                        p.TotalAmount, 
                        p.Remarks
                    FROM dbo.Purchases p
                    INNER JOIN dbo.Suppliers s ON p.SupplierID = s.SupplierID
                    LEFT JOIN dbo.PurchaseItems pi ON p.PurchaseID = pi.PurchaseID
                    WHERE 1 = 1 ";

                List<SqlParameter> paramList = new List<SqlParameter>();

                // Supplier Filter
                string supplierVal = ddlSupplierFilter.SelectedValue;
                if (!string.IsNullOrEmpty(supplierVal))
                {
                    query += " AND p.SupplierID = @SupplierID ";
                    paramList.Add(new SqlParameter("@SupplierID", SqlDbType.Int) { Value = Convert.ToInt32(supplierVal) });
                }

                // From Date
                string fromDateStr = txtFromDate.Text.Trim();
                if (!string.IsNullOrEmpty(fromDateStr))
                {
                    DateTime fromDate;
                    if (DateTime.TryParse(fromDateStr, out fromDate))
                    {
                        query += " AND p.PurchaseDate >= @FromDate ";
                        paramList.Add(new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = fromDate.Date });
                    }
                }

                // To Date
                string toDateStr = txtToDate.Text.Trim();
                if (!string.IsNullOrEmpty(toDateStr))
                {
                    DateTime toDate;
                    if (DateTime.TryParse(toDateStr, out toDate))
                    {
                        query += " AND p.PurchaseDate <= @ToDate ";
                        paramList.Add(new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = toDate.Date.AddDays(1).AddTicks(-1) });
                    }
                }

                query += " GROUP BY p.PurchaseID, p.PurchaseDate, s.SupplierName, p.TotalAmount, p.Remarks ";
                query += " ORDER BY p.PurchaseDate DESC, p.PurchaseID DESC";

                DataTable dt = DBConnection.ExecuteDataTable(query, paramList.ToArray());
                gvPurchases.DataSource = dt;
                gvPurchases.DataBind();

                // Compute Summary Totals for KPI Cards
                int totalOrders = (dt != null ? dt.Rows.Count : 0);
                int totalUnits = 0;
                decimal totalExpense = 0;

                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        totalUnits += Convert.ToInt32(row["TotalUnitsPurchased"]);
                        totalExpense += Convert.ToDecimal(row["TotalAmount"]);
                    }
                }

                lblKpiTotalOrders.Text = totalOrders.ToString("N0");
                lblKpiTotalUnits.Text = totalUnits.ToString("N0");
                lblKpiTotalExpense.Text = string.Format("&#8377;{0:N2}", totalExpense);
                lblRecordCount.Text = totalOrders.ToString("N0");
            }
            catch (Exception ex)
            {
                ShowAlert("Failed to load purchase records: " + ex.Message, "danger");
            }
        }

        protected void BtnFilter_Click(object sender, EventArgs e)
        {
            gvPurchases.PageIndex = 0;
            BindPurchasesGrid();
        }

        protected void BtnReset_Click(object sender, EventArgs e)
        {
            ddlSupplierFilter.SelectedIndex = 0;
            txtFromDate.Text = string.Empty;
            txtToDate.Text = string.Empty;
            gvPurchases.PageIndex = 0;
            BindPurchasesGrid();
        }

        protected void gvPurchases_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvPurchases.PageIndex = e.NewPageIndex;
            BindPurchasesGrid();
        }

        protected void gvPurchases_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewDetails")
            {
                int purchaseId = Convert.ToInt32(e.CommandArgument);
                LoadPurchaseDetails(purchaseId);
            }
        }

        private void LoadPurchaseDetails(int purchaseId)
        {
            try
            {
                // 1. Fetch Header Details
                string headerQuery = @"
                    SELECT p.PurchaseID, p.PurchaseDate, s.SupplierName, p.TotalAmount, p.Remarks
                    FROM dbo.Purchases p
                    INNER JOIN dbo.Suppliers s ON p.SupplierID = s.SupplierID
                    WHERE p.PurchaseID = @PurchaseID";

                SqlParameter[] hParams = new SqlParameter[]
                {
                    new SqlParameter("@PurchaseID", SqlDbType.Int) { Value = purchaseId }
                };

                DataTable dtH = DBConnection.ExecuteDataTable(headerQuery, hParams);
                if (dtH != null && dtH.Rows.Count > 0)
                {
                    DataRow r = dtH.Rows[0];
                    litDetailPONumber.Text = string.Format("PO-{0:D4}", purchaseId);
                    litDetailSupplier.Text = r["SupplierName"].ToString();
                    litDetailDate.Text = Convert.ToDateTime(r["PurchaseDate"]).ToString("dd MMM yyyy hh:mm tt");
                    litDetailTotal.Text = string.Format("&#8377;{0:N2}", Convert.ToDecimal(r["TotalAmount"]));
                }

                // 2. Fetch Line Items
                string itemsQuery = @"
                    SELECT pi.PurchaseItemID, pi.ProductID, pr.ProductName, pr.Category,
                           pi.Quantity, pi.PurchasePrice, pi.Subtotal
                    FROM dbo.PurchaseItems pi
                    INNER JOIN dbo.Products pr ON pi.ProductID = pr.ProductID
                    WHERE pi.PurchaseID = @PurchaseID";

                SqlParameter[] iParams = new SqlParameter[]
                {
                    new SqlParameter("@PurchaseID", SqlDbType.Int) { Value = purchaseId }
                };

                DataTable dtItems = DBConnection.ExecuteDataTable(itemsQuery, iParams);
                gvDetailItems.DataSource = dtItems;
                gvDetailItems.DataBind();

                pnlPurchaseDetail.Visible = true;
            }
            catch (Exception ex)
            {
                ShowAlert("Failed to load purchase line item details: " + ex.Message, "danger");
            }
        }

        protected void BtnCloseDetail_Click(object sender, EventArgs e)
        {
            pnlPurchaseDetail.Visible = false;
        }

        private void ShowAlert(string message, string alertType)
        {
            pnlAlert.Visible = true;
            pnlAlert.CssClass = string.Format("alert alert-{0} alert-dismissible fade show", alertType);
            litAlertMessage.Text = string.Format("<i class='bi bi-info-circle-fill me-2'></i>{0}", message);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InventoryManagementSystem.Sales
{
    public partial class SalesReport : Page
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
                string saleIdStr = Request.QueryString["saleid"];

                if (string.Equals(msg, "completed", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(saleIdStr))
                {
                    int saleId;
                    if (int.TryParse(saleIdStr, out saleId))
                    {
                        ShowAlert(string.Format("Sale completed successfully! Invoice #INV-{0:D4} generated and warehouse stock automatically deducted.", saleId), "success");
                        LoadInvoiceDetails(saleId);
                    }
                }

                BindSalesGrid();
            }
        }

        private void BindSalesGrid()
        {
            try
            {
                string query = @"
                    SELECT 
                        s.SaleID, 
                        s.SaleDate, 
                        s.CustomerName, 
                        s.CustomerContact, 
                        s.TotalAmount, 
                        COUNT(si.SaleItemID) AS TotalItems, 
                        ISNULL(SUM(si.Quantity), 0) AS TotalUnitsSold
                    FROM dbo.Sales s
                    LEFT JOIN dbo.SaleItems si ON s.SaleID = si.SaleID
                    WHERE 1 = 1 ";

                List<SqlParameter> paramList = new List<SqlParameter>();

                // Customer Search
                string search = txtCustomerSearch.Text.Trim();
                if (!string.IsNullOrEmpty(search))
                {
                    query += " AND (s.CustomerName LIKE @Search OR s.CustomerContact LIKE @Search) ";
                    paramList.Add(new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = "%" + search + "%" });
                }

                // From Date
                string fromDateStr = txtFromDate.Text.Trim();
                if (!string.IsNullOrEmpty(fromDateStr))
                {
                    DateTime fromDate;
                    if (DateTime.TryParse(fromDateStr, out fromDate))
                    {
                        query += " AND s.SaleDate >= @FromDate ";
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
                        query += " AND s.SaleDate <= @ToDate ";
                        paramList.Add(new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = toDate.Date.AddDays(1).AddTicks(-1) });
                    }
                }

                query += " GROUP BY s.SaleID, s.SaleDate, s.CustomerName, s.CustomerContact, s.TotalAmount ";
                query += " ORDER BY s.SaleDate DESC, s.SaleID DESC";

                DataTable dt = DBConnection.ExecuteDataTable(query, paramList.ToArray());
                gvSales.DataSource = dt;
                gvSales.DataBind();

                // Calculate Summary KPI metrics
                int totalInvoices = (dt != null ? dt.Rows.Count : 0);
                int totalUnitsSold = 0;
                decimal totalRevenue = 0;

                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        totalUnitsSold += Convert.ToInt32(row["TotalUnitsSold"]);
                        totalRevenue += Convert.ToDecimal(row["TotalAmount"]);
                    }
                }

                lblKpiTotalSalesCount.Text = totalInvoices.ToString("N0");
                lblKpiTotalUnitsSold.Text = totalUnitsSold.ToString("N0");
                lblKpiTotalRevenue.Text = string.Format("&#8377;{0:N2}", totalRevenue);
                lblRecordCount.Text = totalInvoices.ToString("N0");
            }
            catch (Exception ex)
            {
                ShowAlert("Failed to load sales log: " + ex.Message, "danger");
            }
        }

        protected void BtnFilter_Click(object sender, EventArgs e)
        {
            gvSales.PageIndex = 0;
            BindSalesGrid();
        }

        protected void BtnReset_Click(object sender, EventArgs e)
        {
            txtCustomerSearch.Text = string.Empty;
            txtFromDate.Text = string.Empty;
            txtToDate.Text = string.Empty;
            gvSales.PageIndex = 0;
            BindSalesGrid();
        }

        protected void gvSales_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvSales.PageIndex = e.NewPageIndex;
            BindSalesGrid();
        }

        protected void gvSales_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewInvoice")
            {
                int saleId = Convert.ToInt32(e.CommandArgument);
                LoadInvoiceDetails(saleId);
            }
        }

        private void LoadInvoiceDetails(int saleId)
        {
            try
            {
                // 1. Fetch Header
                SqlParameter[] hParams = new SqlParameter[]
                {
                    new SqlParameter("@SaleID", SqlDbType.Int) { Value = saleId }
                };

                DataTable dtHeader = DBConnection.ExecuteDataTable("SELECT * FROM dbo.Sales WHERE SaleID = @SaleID", hParams);
                if (dtHeader != null && dtHeader.Rows.Count > 0)
                {
                    DataRow r = dtHeader.Rows[0];
                    litInvoiceNumber.Text = string.Format("INV-{0:D4}", saleId);
                    litInvoiceDate.Text = Convert.ToDateTime(r["SaleDate"]).ToString("dd MMM yyyy hh:mm tt");
                    litCustomerName.Text = r["CustomerName"].ToString();
                    litCustomerContact.Text = !string.IsNullOrEmpty(r["CustomerContact"].ToString()) ? r["CustomerContact"].ToString() : "N/A";

                    decimal total = Convert.ToDecimal(r["TotalAmount"]);
                    litInvoiceSubtotal.Text = string.Format("&#8377;{0:N2}", total);
                    litInvoiceTotal.Text = string.Format("&#8377;{0:N2}", total);
                }

                // 2. Fetch Line Items
                string itemQuery = @"
                    SELECT si.SaleItemID, pr.ProductName, pr.Category, si.Quantity, si.SellingPrice, si.Subtotal
                    FROM dbo.SaleItems si
                    INNER JOIN dbo.Products pr ON si.ProductID = pr.ProductID
                    WHERE si.SaleID = @SaleID";

                SqlParameter[] iParams = new SqlParameter[]
                {
                    new SqlParameter("@SaleID", SqlDbType.Int) { Value = saleId }
                };

                DataTable dtItems = DBConnection.ExecuteDataTable(itemQuery, iParams);
                gvInvoiceItems.DataSource = dtItems;
                gvInvoiceItems.DataBind();

                pnlInvoice.Visible = true;
            }
            catch (Exception ex)
            {
                ShowAlert("Failed to load invoice details: " + ex.Message, "danger");
            }
        }

        protected void BtnCloseInvoice_Click(object sender, EventArgs e)
        {
            pnlInvoice.Visible = false;
        }

        private void ShowAlert(string message, string alertType)
        {
            pnlAlert.Visible = true;
            pnlAlert.CssClass = string.Format("alert alert-{0} alert-dismissible fade show", alertType);
            litAlertMessage.Text = string.Format("<i class='bi bi-info-circle-fill me-2'></i>{0}", message);
        }
    }
}

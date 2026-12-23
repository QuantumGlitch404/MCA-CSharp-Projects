using System;
using System.Data;
using System.Text;
using System.Web.UI;

namespace InventoryManagementSystem.Data
{
    public partial class ExportData : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] == null || Session["UserID"] == null)
            {
                Response.Redirect("~/Login.aspx?msg=unauthorized");
            }
        }

        protected void BtnExportProducts_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"
                    SELECT ProductID, ProductName, Category, SupplierName, PurchasePrice, SellingPrice, Quantity, MinimumStock, StockStatus, TotalStockValue, CreatedDate
                    FROM dbo.vw_ProductStockStatus
                    ORDER BY ProductName ASC";

                DataTable dt = DBConnection.ExecuteDataTable(query);
                ExportDataTableToCsv(dt, "Products_Export_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv");
            }
            catch (Exception ex)
            {
                ShowError("Error exporting products: " + ex.Message);
            }
        }

        protected void BtnExportSales_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"
                    SELECT SaleID, CustomerName, CustomerContact, SaleDate, TotalAmount, TotalItems, TotalUnitsSold
                    FROM dbo.vw_SaleSummary
                    ORDER BY SaleDate DESC";

                DataTable dt = DBConnection.ExecuteDataTable(query);
                ExportDataTableToCsv(dt, "Sales_Export_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv");
            }
            catch (Exception ex)
            {
                ShowError("Error exporting sales: " + ex.Message);
            }
        }

        protected void BtnExportPurchases_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"
                    SELECT PurchaseID, SupplierName, ContactNumber, PurchaseDate, TotalAmount, TotalItems, TotalUnitsPurchased, Remarks
                    FROM dbo.vw_PurchaseSummary
                    ORDER BY PurchaseDate DESC";

                DataTable dt = DBConnection.ExecuteDataTable(query);
                ExportDataTableToCsv(dt, "Purchases_Export_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv");
            }
            catch (Exception ex)
            {
                ShowError("Error exporting purchases: " + ex.Message);
            }
        }

        protected void BtnExportSuppliers_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "SELECT SupplierID, SupplierName, ContactNumber, Email, Address, CreatedDate FROM dbo.Suppliers ORDER BY SupplierName ASC";
                DataTable dt = DBConnection.ExecuteDataTable(query);
                ExportDataTableToCsv(dt, "Suppliers_Export_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv");
            }
            catch (Exception ex)
            {
                ShowError("Error exporting suppliers: " + ex.Message);
            }
        }

        protected void BtnExportPayments_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"
                    SELECT PaymentID, ReceiptNumber, OrderId, TransactionId, CustomerName, CustomerEmail, CustomerContact, Amount, PaymentMethod, PaymentStatus, Notes, PaymentDate
                    FROM dbo.Payments
                    ORDER BY PaymentDate DESC";

                DataTable dt = DBConnection.ExecuteDataTable(query);
                ExportDataTableToCsv(dt, "Payment_Receipts_Export_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv");
            }
            catch (Exception ex)
            {
                ShowError("Error exporting payments: " + ex.Message);
            }
        }

        private void ExportDataTableToCsv(DataTable dt, string fileName)
        {
            StringBuilder sb = new StringBuilder();

            // Headers
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                sb.Append("\"" + dt.Columns[i].ColumnName.Replace("\"", "\"\"") + "\"");
                if (i < dt.Columns.Count - 1) sb.Append(",");
            }
            sb.AppendLine();

            // Rows
            foreach (DataRow row in dt.Rows)
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    string value = row[i] != DBNull.Value ? row[i].ToString() : "";
                    sb.Append("\"" + value.Replace("\"", "\"\"") + "\"");
                    if (i < dt.Columns.Count - 1) sb.Append(",");
                }
                sb.AppendLine();
            }

            Response.Clear();
            Response.Buffer = true;
            Response.ContentType = "text/csv";
            Response.AddHeader("Content-Disposition", "attachment;filename=" + fileName);
            Response.Charset = "utf-8";
            Response.Output.Write(sb.ToString());
            Response.Flush();
            Response.End();
        }

        private void ShowError(string msg)
        {
            pnlAlert.Visible = true;
            litAlertMessage.Text = msg;
        }
    }
}

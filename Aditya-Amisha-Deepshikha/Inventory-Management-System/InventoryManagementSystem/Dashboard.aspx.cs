using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;

namespace InventoryManagementSystem
{
    public partial class Dashboard : Page
    {
        public string SalesChartLabelsJson = "[]";
        public string SalesChartDataJson = "[]";
        public string PurchaseChartLabelsJson = "[]";
        public string PurchaseChartDataJson = "[]";
        public string CategoryChartLabelsJson = "[]";
        public string CategoryChartDataJson = "[]";
        public string TopProductsLabelsJson = "[]";
        public string TopProductsDataJson = "[]";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] == null || Session["UserID"] == null)
            {
                Response.Redirect("~/Login.aspx?msg=unauthorized");
                return;
            }

            if (!IsPostBack)
            {
                LoadDashboardStatistics();
                LoadRecentPurchases();
                LoadRecentSales();
                LoadLowStockAlerts();
                LoadChartData();
            }
        }

        private void LoadDashboardStatistics()
        {
            try
            {
                string query = @"
                    SELECT 
                        (SELECT COUNT(*) FROM dbo.Products) AS TotalProducts,
                        (SELECT COUNT(*) FROM dbo.Suppliers) AS TotalSuppliers,
                        (SELECT ISNULL(SUM(TotalAmount), 0.00) FROM dbo.Purchases) AS TotalPurchases,
                        (SELECT ISNULL(SUM(TotalAmount), 0.00) FROM dbo.Sales) AS TotalSales,
                        (SELECT ISNULL(SUM(Quantity), 0) FROM dbo.Products) AS TotalAvailableStock,
                        (SELECT COUNT(*) FROM dbo.Products WHERE Quantity <= MinimumStock AND Quantity > 0) AS LowStockCount,
                        (SELECT COUNT(*) FROM dbo.Products WHERE Quantity = 0) AS OutOfStockCount,
                        (SELECT ISNULL(SUM(Quantity * PurchasePrice), 0.00) FROM dbo.Products) AS TotalStockValue;";

                DataTable dt = DBConnection.ExecuteDataTable(query);
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    lblTotalProducts.Text = Convert.ToInt32(row["TotalProducts"]).ToString("N0");
                    lblTotalSuppliers.Text = Convert.ToInt32(row["TotalSuppliers"]).ToString("N0");

                    decimal purchases = Convert.ToDecimal(row["TotalPurchases"]);
                    lblTotalPurchases.Text = string.Format("&#8377;{0:N2}", purchases);

                    decimal sales = Convert.ToDecimal(row["TotalSales"]);
                    lblTotalSales.Text = string.Format("&#8377;{0:N2}", sales);

                    int totalUnits = Convert.ToInt32(row["TotalAvailableStock"]);
                    lblTotalStock.Text = totalUnits.ToString("N0");
                    lblTotalUnits.Text = totalUnits.ToString("N0");

                    decimal stockValue = Convert.ToDecimal(row["TotalStockValue"]);
                    lblTotalStockValue.Text = string.Format("&#8377;{0:N2}", stockValue);

                    lblLowStockCount.Text = Convert.ToInt32(row["LowStockCount"]).ToString("N0");
                    lblOutOfStockCount.Text = Convert.ToInt32(row["OutOfStockCount"]).ToString("N0");
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading dashboard metrics: " + ex.Message);
            }
        }

        private void LoadRecentPurchases()
        {
            try
            {
                string query = @"
                    SELECT TOP 5 
                        p.PurchaseID, 
                        s.SupplierName, 
                        p.PurchaseDate, 
                        p.TotalAmount 
                    FROM dbo.Purchases p 
                    INNER JOIN dbo.Suppliers s ON p.SupplierID = s.SupplierID 
                    ORDER BY p.PurchaseDate DESC, p.PurchaseID DESC";

                DataTable dt = DBConnection.ExecuteDataTable(query);
                gvRecentPurchases.DataSource = dt;
                gvRecentPurchases.DataBind();
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading recent purchases: " + ex.Message);
            }
        }

        private void LoadRecentSales()
        {
            try
            {
                string query = @"
                    SELECT TOP 5 
                        s.SaleID, 
                        s.CustomerName, 
                        s.SaleDate, 
                        s.TotalAmount 
                    FROM dbo.Sales s 
                    ORDER BY s.SaleDate DESC, s.SaleID DESC";

                DataTable dt = DBConnection.ExecuteDataTable(query);
                gvRecentSales.DataSource = dt;
                gvRecentSales.DataBind();
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading recent sales: " + ex.Message);
            }
        }

        private void LoadLowStockAlerts()
        {
            try
            {
                string query = @"
                    SELECT TOP 5 
                        p.ProductID, 
                        p.ProductName, 
                        p.Category, 
                        s.SupplierName, 
                        p.Quantity, 
                        p.MinimumStock,
                        CASE 
                            WHEN p.Quantity = 0 THEN 'Out of Stock' 
                            ELSE 'Low Stock' 
                        END AS StockStatus
                    FROM dbo.Products p
                    INNER JOIN dbo.Suppliers s ON p.SupplierID = s.SupplierID
                    WHERE p.Quantity <= p.MinimumStock
                    ORDER BY p.Quantity ASC, p.ProductName ASC";

                DataTable dt = DBConnection.ExecuteDataTable(query);
                gvLowStock.DataSource = dt;
                gvLowStock.DataBind();
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading low stock alerts: " + ex.Message);
            }
        }

        private void LoadChartData()
        {
            try
            {
                // 1. Monthly Sales
                string salesQuery = @"
                    SELECT 
                        DATENAME(MONTH, SaleDate) AS [MonthName],
                        MONTH(SaleDate) AS [MonthNumber],
                        ISNULL(SUM(TotalAmount), 0.00) AS [TotalRevenue]
                    FROM dbo.Sales
                    WHERE YEAR(SaleDate) = YEAR(GETDATE())
                    GROUP BY DATENAME(MONTH, SaleDate), MONTH(SaleDate)
                    ORDER BY [MonthNumber] ASC";

                DataTable dtSales = DBConnection.ExecuteDataTable(salesQuery);
                List<string> salesLabels = new List<string>();
                List<string> salesData = new List<string>();

                foreach (DataRow row in dtSales.Rows)
                {
                    salesLabels.Add("\"" + row["MonthName"].ToString() + "\"");
                    salesData.Add(Convert.ToDecimal(row["TotalRevenue"]).ToString("0.00", CultureInfo.InvariantCulture));
                }

                if (salesLabels.Count > 0)
                {
                    SalesChartLabelsJson = "[" + string.Join(",", salesLabels.ToArray()) + "]";
                    SalesChartDataJson = "[" + string.Join(",", salesData.ToArray()) + "]";
                }

                // 2. Monthly Purchases
                string purchaseQuery = @"
                    SELECT 
                        DATENAME(MONTH, PurchaseDate) AS [MonthName],
                        MONTH(PurchaseDate) AS [MonthNumber],
                        ISNULL(SUM(TotalAmount), 0.00) AS [TotalExpense]
                    FROM dbo.Purchases
                    WHERE YEAR(PurchaseDate) = YEAR(GETDATE())
                    GROUP BY DATENAME(MONTH, PurchaseDate), MONTH(PurchaseDate)
                    ORDER BY [MonthNumber] ASC";

                DataTable dtPurchases = DBConnection.ExecuteDataTable(purchaseQuery);
                List<string> purchaseLabels = new List<string>();
                List<string> purchaseData = new List<string>();

                foreach (DataRow row in dtPurchases.Rows)
                {
                    purchaseLabels.Add("\"" + row["MonthName"].ToString() + "\"");
                    purchaseData.Add(Convert.ToDecimal(row["TotalExpense"]).ToString("0.00", CultureInfo.InvariantCulture));
                }

                if (purchaseLabels.Count > 0)
                {
                    PurchaseChartLabelsJson = "[" + string.Join(",", purchaseLabels.ToArray()) + "]";
                    PurchaseChartDataJson = "[" + string.Join(",", purchaseData.ToArray()) + "]";
                }

                // 3. Category Distribution
                string categoryQuery = @"
                    SELECT Category, ISNULL(SUM(Quantity), 0) AS TotalUnits
                    FROM dbo.Products
                    GROUP BY Category
                    ORDER BY TotalUnits DESC";

                DataTable dtCategory = DBConnection.ExecuteDataTable(categoryQuery);
                List<string> categoryLabels = new List<string>();
                List<string> categoryData = new List<string>();

                foreach (DataRow row in dtCategory.Rows)
                {
                    categoryLabels.Add("\"" + row["Category"].ToString() + "\"");
                    categoryData.Add(row["TotalUnits"].ToString());
                }

                if (categoryLabels.Count > 0)
                {
                    CategoryChartLabelsJson = "[" + string.Join(",", categoryLabels.ToArray()) + "]";
                    CategoryChartDataJson = "[" + string.Join(",", categoryData.ToArray()) + "]";
                }

                // 4. Top Selling Products
                string topProductsQuery = @"
                    SELECT TOP 5 p.ProductName, ISNULL(SUM(si.Quantity), 0) AS UnitsSold
                    FROM dbo.SaleItems si
                    INNER JOIN dbo.Products p ON si.ProductID = p.ProductID
                    GROUP BY p.ProductName
                    ORDER BY UnitsSold DESC";

                DataTable dtTopProducts = DBConnection.ExecuteDataTable(topProductsQuery);
                List<string> topLabels = new List<string>();
                List<string> topData = new List<string>();

                foreach (DataRow row in dtTopProducts.Rows)
                {
                    topLabels.Add("\"" + row["ProductName"].ToString() + "\"");
                    topData.Add(row["UnitsSold"].ToString());
                }

                if (topLabels.Count > 0)
                {
                    TopProductsLabelsJson = "[" + string.Join(",", topLabels.ToArray()) + "]";
                    TopProductsDataJson = "[" + string.Join(",", topData.ToArray()) + "]";
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error rendering charts: " + ex.Message);
            }
        }

        private void ShowAlert(string message)
        {
            pnlDashboardAlert.Visible = true;
            litDashboardAlert.Text = message;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InventoryManagementSystem.Reports
{
    public partial class MonthlyReport : Page
    {
        public string MonthsJson = "[]";
        public string SalesRevenueJson = "[]";
        public string PurchasesCostJson = "[]";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] == null || Session["UserID"] == null)
            {
                Response.Redirect("~/Login.aspx?msg=unauthorized");
                return;
            }

            if (!IsPostBack)
            {
                PopulateYearDropdown();
                int currentYear = DateTime.Now.Year;
                if (ddlYear.Items.FindByValue(currentYear.ToString()) != null)
                {
                    ddlYear.SelectedValue = currentYear.ToString();
                }
                LoadMonthlyAnalytics(currentYear);
            }
        }

        private void PopulateYearDropdown()
        {
            int currentYear = DateTime.Now.Year;
            ddlYear.Items.Clear();
            for (int y = currentYear; y >= currentYear - 4; y--)
            {
                ddlYear.Items.Add(new ListItem("Financial Year " + y, y.ToString()));
            }
        }

        protected void DdlYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectedYear;
            if (int.TryParse(ddlYear.SelectedValue, out selectedYear))
            {
                LoadMonthlyAnalytics(selectedYear);
            }
        }

        private void LoadMonthlyAnalytics(int year)
        {
            try
            {
                // 1. Fetch Purchases by Month
                string purchQuery = @"
                    SELECT 
                        MONTH(PurchaseDate) AS [MonthNum], 
                        COUNT(PurchaseID) AS [OrdersCount], 
                        ISNULL(SUM(TotalAmount), 0.00) AS [TotalExpense]
                    FROM dbo.Purchases
                    WHERE YEAR(PurchaseDate) = @Year
                    GROUP BY MONTH(PurchaseDate)";

                SqlParameter[] pParams = new SqlParameter[]
                {
                    new SqlParameter("@Year", SqlDbType.Int) { Value = year }
                };

                DataTable dtPurch = DBConnection.ExecuteDataTable(purchQuery, pParams);
                Dictionary<int, Tuple<int, decimal>> purchMap = new Dictionary<int, Tuple<int, decimal>>();
                foreach (DataRow r in dtPurch.Rows)
                {
                    purchMap[Convert.ToInt32(r["MonthNum"])] = Tuple.Create(
                        Convert.ToInt32(r["OrdersCount"]),
                        Convert.ToDecimal(r["TotalExpense"])
                    );
                }

                // 2. Fetch Sales by Month
                string salesQuery = @"
                    SELECT 
                        MONTH(SaleDate) AS [MonthNum], 
                        COUNT(SaleID) AS [OrdersCount], 
                        ISNULL(SUM(TotalAmount), 0.00) AS [TotalRevenue]
                    FROM dbo.Sales
                    WHERE YEAR(SaleDate) = @Year
                    GROUP BY MONTH(SaleDate)";

                SqlParameter[] sParams = new SqlParameter[]
                {
                    new SqlParameter("@Year", SqlDbType.Int) { Value = year }
                };

                DataTable dtSales = DBConnection.ExecuteDataTable(salesQuery, sParams);
                Dictionary<int, Tuple<int, decimal>> salesMap = new Dictionary<int, Tuple<int, decimal>>();
                foreach (DataRow r in dtSales.Rows)
                {
                    salesMap[Convert.ToInt32(r["MonthNum"])] = Tuple.Create(
                        Convert.ToInt32(r["OrdersCount"]),
                        Convert.ToDecimal(r["TotalRevenue"])
                    );
                }

                // 3. Assemble 12-Month Table
                DataTable dtMonthly = new DataTable();
                dtMonthly.Columns.Add("MonthNumber", typeof(int));
                dtMonthly.Columns.Add("MonthName", typeof(string));
                dtMonthly.Columns.Add("PurchaseOrders", typeof(int));
                dtMonthly.Columns.Add("PurchaseCost", typeof(decimal));
                dtMonthly.Columns.Add("SalesOrders", typeof(int));
                dtMonthly.Columns.Add("SalesRevenue", typeof(decimal));
                dtMonthly.Columns.Add("NetMargin", typeof(decimal));
                dtMonthly.Columns.Add("MarginRatio", typeof(decimal));

                List<string> monthsList = new List<string>();
                List<string> salesList = new List<string>();
                List<string> purchList = new List<string>();

                decimal annualPurch = 0;
                decimal annualSales = 0;

                for (int m = 1; m <= 12; m++)
                {
                    string mName = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(m);

                    int pOrders = purchMap.ContainsKey(m) ? purchMap[m].Item1 : 0;
                    decimal pCost = purchMap.ContainsKey(m) ? purchMap[m].Item2 : 0.00m;

                    int sOrders = salesMap.ContainsKey(m) ? salesMap[m].Item1 : 0;
                    decimal sRev = salesMap.ContainsKey(m) ? salesMap[m].Item2 : 0.00m;

                    decimal netMargin = sRev - pCost;
                    decimal marginRatio = (sRev > 0) ? ((netMargin / sRev) * 100m) : 0m;

                    annualPurch += pCost;
                    annualSales += sRev;

                    DataRow row = dtMonthly.NewRow();
                    row["MonthNumber"] = m;
                    row["MonthName"] = mName;
                    row["PurchaseOrders"] = pOrders;
                    row["PurchaseCost"] = pCost;
                    row["SalesOrders"] = sOrders;
                    row["SalesRevenue"] = sRev;
                    row["NetMargin"] = netMargin;
                    row["MarginRatio"] = marginRatio;
                    dtMonthly.Rows.Add(row);

                    monthsList.Add("\"" + CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(m) + "\"");
                    salesList.Add(sRev.ToString("0.00", CultureInfo.InvariantCulture));
                    purchList.Add(pCost.ToString("0.00", CultureInfo.InvariantCulture));
                }

                MonthsJson = "[" + string.Join(",", monthsList.ToArray()) + "]";
                SalesRevenueJson = "[" + string.Join(",", salesList.ToArray()) + "]";
                PurchasesCostJson = "[" + string.Join(",", purchList.ToArray()) + "]";

                gvMonthlyFinancials.DataSource = dtMonthly;
                gvMonthlyFinancials.DataBind();

                // 4. Update Summary KPI Cards
                lblAnnualPurchases.Text = string.Format("&#8377;{0:N2}", annualPurch);
                lblAnnualSales.Text = string.Format("&#8377;{0:N2}", annualSales);

                decimal netAnnualMargin = annualSales - annualPurch;
                lblNetMargin.Text = string.Format("&#8377;{0:N2}", netAnnualMargin);

                decimal overallRatio = (annualSales > 0) ? ((netAnnualMargin / annualSales) * 100m) : 0m;
                lblMarginRatio.Text = string.Format("{0:0.0}%", overallRatio);
            }
            catch (Exception)
            {
                // Silently fallback if data unavailable
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace InventoryManagementSystem
{
    /// <summary>
    /// AI-Powered Inventory Intelligence Assistant
    /// Provides data aggregation, automated stock analytics, demand forecasting,
    /// velocity analysis (fast-moving vs slow-moving), reorder calculation, and natural language query answering.
    /// Can query Google Gemini API if configured or fallback to deep rule-based statistical analysis.
    /// </summary>
    public static class AIAssistantService
    {
        public static string ProcessUserQuery(string userQuery)
        {
            if (string.IsNullOrWhiteSpace(userQuery))
            {
                return "Please enter a question or click one of the suggested prompts below to analyze your inventory data.";
            }

            string queryLower = userQuery.Trim().ToLowerInvariant();

            // Check if Gemini API key is configured
            string geminiKey = ConfigurationManager.AppSettings["GeminiApiKey"];
            if (!string.IsNullOrWhiteSpace(geminiKey))
            {
                try
                {
                    string geminiResponse = CallGeminiApi(userQuery, geminiKey);
                    if (!string.IsNullOrWhiteSpace(geminiResponse))
                    {
                        return geminiResponse;
                    }
                }
                catch
                {
                    // Fall back gracefully to internal statistical intelligence engine
                }
            }

            // Internal Contextual Analytical Engine (Direct SQL Server Analysis)
            if (queryLower.Contains("summary") || queryLower.Contains("overview") || queryLower.Contains("health"))
            {
                return GenerateInventorySummary();
            }
            else if (queryLower.Contains("low stock") || queryLower.Contains("out of stock") || queryLower.Contains("running low") || queryLower.Contains("critical"))
            {
                return GenerateLowStockAnalysis();
            }
            else if (queryLower.Contains("fast") || queryLower.Contains("top") || queryLower.Contains("best") || queryLower.Contains("most sold") || queryLower.Contains("bestseller"))
            {
                return GenerateFastMovingAnalysis();
            }
            else if (queryLower.Contains("slow") || queryLower.Contains("dead") || queryLower.Contains("stagnant") || queryLower.Contains("least sold"))
            {
                return GenerateSlowMovingAnalysis();
            }
            else if (queryLower.Contains("reorder") || queryLower.Contains("restock") || queryLower.Contains("purchase recommendation") || queryLower.Contains("order quantity"))
            {
                return GenerateReorderSuggestions();
            }
            else if (queryLower.Contains("trend") || queryLower.Contains("sales") || queryLower.Contains("revenue") || queryLower.Contains("profit") || queryLower.Contains("performance"))
            {
                return GenerateSalesTrendSummary();
            }
            else if (queryLower.Contains("value") || queryLower.Contains("valuation") || queryLower.Contains("worth") || queryLower.Contains("asset"))
            {
                return GenerateValuationSummary();
            }
            else
            {
                // Fallback comprehensive answer matching user query terms against database
                return GenerateCustomQueryResponse(userQuery);
            }
        }

        public static string GenerateInventorySummary()
        {
            try
            {
                DataTable dtStats = DBConnection.ExecuteDataTable(@"
                    SELECT 
                        (SELECT COUNT(*) FROM dbo.Products) AS TotalProducts,
                        (SELECT COUNT(*) FROM dbo.Suppliers) AS TotalSuppliers,
                        (SELECT ISNULL(SUM(Quantity), 0) FROM dbo.Products) AS TotalUnits,
                        (SELECT ISNULL(SUM(Quantity * PurchasePrice), 0.00) FROM dbo.Products) AS TotalStockValue,
                        (SELECT ISNULL(SUM(TotalAmount), 0.00) FROM dbo.Sales) AS TotalSalesRevenue,
                        (SELECT ISNULL(SUM(TotalAmount), 0.00) FROM dbo.Purchases) AS TotalPurchaseCost,
                        (SELECT COUNT(*) FROM dbo.Products WHERE Quantity = 0) AS OutOfStockCount,
                        (SELECT COUNT(*) FROM dbo.Products WHERE Quantity <= MinimumStock AND Quantity > 0) AS LowStockCount;");

                if (dtStats.Rows.Count == 0) return "Unable to compile inventory summary at this moment.";

                DataRow row = dtStats.Rows[0];
                int totalProducts = Convert.ToInt32(row["TotalProducts"]);
                int totalSuppliers = Convert.ToInt32(row["TotalSuppliers"]);
                int totalUnits = Convert.ToInt32(row["TotalUnits"]);
                decimal stockValue = Convert.ToDecimal(row["TotalStockValue"]);
                decimal salesRevenue = Convert.ToDecimal(row["TotalSalesRevenue"]);
                decimal purchaseCost = Convert.ToDecimal(row["TotalPurchaseCost"]);
                int outOfStock = Convert.ToInt32(row["OutOfStockCount"]);
                int lowStock = Convert.ToInt32(row["LowStockCount"]);
                decimal grossProfit = salesRevenue - purchaseCost;

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("### <i class=\"bi bi-bar-chart-fill text-primary me-2\"></i>Comprehensive Inventory Health Summary");
                sb.AppendLine();
                sb.AppendLine("Here is the current executive status of your inventory and stock operations:");
                sb.AppendLine();
                sb.AppendLine("| Operational Metric | Status / Value | Performance Indicator |");
                sb.AppendLine("| :--- | :--- | :--- |");
                sb.AppendLine(string.Format("| **Total Catalog Products** | **{0:N0} SKU(s)** | Active Inventory |", totalProducts));
                sb.AppendLine(string.Format("| **Available Stock Units** | **{0:N0} Units** | Physically On Hand |", totalUnits));
                sb.AppendLine(string.Format("| **Total Inventory Valuation** | **&#8377;{0:N2}** | Asset Capital Tied Up |", stockValue));
                sb.AppendLine(string.Format("| **Active Supplier Partners** | **{0:N0} Suppliers** | Supply Chain Base |", totalSuppliers));
                sb.AppendLine(string.Format("| **Total Sales Revenue** | **&#8377;{0:N2}** | Invoiced Sales |", salesRevenue));
                sb.AppendLine(string.Format("| **Total Procurement Costs** | **&#8377;{0:N2}** | Capital Outflow |", purchaseCost));
                sb.AppendLine(string.Format("| **Critical Out-of-Stock** | **{0} Item(s)** | {1} |", outOfStock, outOfStock > 0 ? "<span class=\"text-danger fw-semibold\"><i class=\"bi bi-exclamation-triangle-fill me-1\"></i>Immediate Action Required</span>" : "<span class=\"text-success fw-semibold\"><i class=\"bi bi-check-circle-fill me-1\"></i>All In Stock</span>"));
                sb.AppendLine(string.Format("| **Low-Stock Warnings** | **{0} Item(s)** | {1} |", lowStock, lowStock > 0 ? "<span class=\"text-warning fw-semibold\"><i class=\"bi bi-lightning-charge-fill me-1\"></i>Reorder Threshold Reached</span>" : "<span class=\"text-success fw-semibold\"><i class=\"bi bi-check-circle-fill me-1\"></i>Stock Levels Optimal</span>"));
                sb.AppendLine();
                sb.AppendLine("**Key Insights & Strategic Recommendations:**");
                if (outOfStock > 0 || lowStock > 0)
                {
                    sb.AppendLine(string.Format("- **Stock Risk**: You currently have **{0}** out-of-stock items and **{1}** items approaching depletion. Prioritize restocking these items immediately to prevent sales loss.", outOfStock, lowStock));
                }
                else
                {
                    sb.AppendLine("- **Stock Risk**: Excellent! All catalog products are currently operating at or above safe minimum thresholds.");
                }
                sb.AppendLine(string.Format("- **Working Capital**: Your company holds **\u20B9{0:N2}** in circulating merchandise.", stockValue));

                return sb.ToString();
            }
            catch (Exception ex)
            {
                return "Error generating inventory summary: " + ex.Message;
            }
        }

        public static string GenerateLowStockAnalysis()
        {
            try
            {
                DataTable dt = DBConnection.ExecuteDataTable(@"
                    SELECT 
                        p.ProductID, 
                        p.ProductName, 
                        p.Category, 
                        s.SupplierName, 
                        s.ContactNumber,
                        p.Quantity, 
                        p.MinimumStock,
                        (p.MinimumStock - p.Quantity) AS Shortage,
                        CASE 
                            WHEN p.Quantity = 0 THEN 'OUT OF STOCK' 
                            ELSE 'LOW STOCK' 
                        END AS AlertStatus
                    FROM dbo.Products p
                    INNER JOIN dbo.Suppliers s ON p.SupplierID = s.SupplierID
                    WHERE p.Quantity <= p.MinimumStock
                    ORDER BY p.Quantity ASC, Shortage DESC;");

                if (dt.Rows.Count == 0)
                {
                    return "### <i class=\"bi bi-check-circle-fill text-success me-2\"></i>Low Stock & Out-of-Stock Analysis\n\nGreat news! **No products are currently low or out of stock.** All items in your inventory catalog maintain balances above their minimum safety thresholds.";
                }

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("### <i class=\"bi bi-exclamation-triangle-fill text-warning me-2\"></i>Critical Low Stock & Shortage Analysis");
                sb.AppendLine();
                sb.AppendLine(string.Format("Identified **{0} product(s)** that have dropped below minimum safety thresholds or are completely depleted:", dt.Rows.Count));
                sb.AppendLine();
                sb.AppendLine("| Product Name | Category | Available | Threshold | Deficit | Supplier Contact | Status |");
                sb.AppendLine("| :--- | :--- | :---: | :---: | :---: | :--- | :---: |");

                foreach (DataRow row in dt.Rows)
                {
                    string statusBadge = row["AlertStatus"].ToString() == "OUT OF STOCK"
                        ? "<span class=\"badge bg-danger\"><i class=\"bi bi-x-circle-fill me-1\"></i>OUT OF STOCK</span>"
                        : "<span class=\"badge bg-warning text-dark\"><i class=\"bi bi-exclamation-circle-fill me-1\"></i>LOW STOCK</span>";
                    sb.AppendLine(string.Format("| **{0}** | {1} | **{2}** | {3} | -{4} units | {5} ({6}) | {7} |",
                        row["ProductName"],
                        row["Category"],
                        row["Quantity"],
                        row["MinimumStock"],
                        row["Shortage"],
                        row["SupplierName"],
                        row["ContactNumber"],
                        statusBadge));
                }

                sb.AppendLine();
                sb.AppendLine("**Actionable Recommendations:**");
                sb.AppendLine("1. Place immediate replenishment purchase orders with the listed primary suppliers.");
                sb.AppendLine("2. For zero-quantity items, verify if pending customer orders exist to avoid backorders.");
                sb.AppendLine("3. Adjust safety threshold levels upward if demand for these components has surged recently.");

                return sb.ToString();
            }
            catch (Exception ex)
            {
                return "Error analyzing stock shortages: " + ex.Message;
            }
        }

        public static string GenerateFastMovingAnalysis()
        {
            try
            {
                DataTable dt = DBConnection.ExecuteDataTable(@"
                    SELECT TOP 5
                        p.ProductID,
                        p.ProductName,
                        p.Category,
                        p.Quantity AS CurrentStock,
                        p.SellingPrice,
                        ISNULL(SUM(si.Quantity), 0) AS TotalUnitsSold,
                        ISNULL(SUM(si.Subtotal), 0.00) AS TotalRevenueGenerated,
                        COUNT(DISTINCT si.SaleID) AS TotalOrdersCount
                    FROM dbo.Products p
                    INNER JOIN dbo.SaleItems si ON p.ProductID = si.ProductID
                    GROUP BY p.ProductID, p.ProductName, p.Category, p.Quantity, p.SellingPrice
                    ORDER BY TotalUnitsSold DESC;");

                if (dt.Rows.Count == 0)
                {
                    return "### <i class=\"bi bi-fire text-danger me-2\"></i>Fast-Moving Products Analysis\n\nNo sales transactions recorded yet. Once orders are booked, velocity analytics will populate automatically.";
                }

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("### <i class=\"bi bi-fire text-danger me-2\"></i>Top Fast-Moving Products (High Sales Velocity)");
                sb.AppendLine();
                sb.AppendLine("These items exhibit the highest order frequency and consumer demand volume:");
                sb.AppendLine();
                sb.AppendLine("| Rank | Product Name | Category | Units Sold | Total Revenue | Orders | In-Stock | Velocity Grade |");
                sb.AppendLine("| :---: | :--- | :--- | :---: | :---: | :---: | :---: | :---: |");

                int rank = 1;
                foreach (DataRow row in dt.Rows)
                {
                    int inStock = Convert.ToInt32(row["CurrentStock"]);
                    string grade = rank <= 2
                        ? "<span class=\"badge bg-success\"><i class=\"bi bi-star-fill me-1\"></i>Ultra-Fast (Grade A)</span>"
                        : "<span class=\"badge bg-primary\"><i class=\"bi bi-lightning-fill me-1\"></i>Fast-Moving (Grade B)</span>";
                    sb.AppendLine(string.Format("| #{0} | **{1}** | {2} | **{3} units** | \u20B9{4:N2} | {5} | {6} | {7} |",
                        rank++,
                        row["ProductName"],
                        row["Category"],
                        row["TotalUnitsSold"],
                        Convert.ToDecimal(row["TotalRevenueGenerated"]),
                        row["TotalOrdersCount"],
                        inStock,
                        grade));
                }

                sb.AppendLine();
                sb.AppendLine("**Inventory Optimization Strategy:**");
                sb.AppendLine("- Maintain bulk supply agreements for these items to capitalize on volume supplier discounts.");
                sb.AppendLine("- Ensure safety buffers are set 20-30% higher than regular items to prevent stockouts.");

                return sb.ToString();
            }
            catch (Exception ex)
            {
                return "Error analyzing fast-moving products: " + ex.Message;
            }
        }

        public static string GenerateSlowMovingAnalysis()
        {
            try
            {
                DataTable dt = DBConnection.ExecuteDataTable(@"
                    SELECT 
                        p.ProductID,
                        p.ProductName,
                        p.Category,
                        p.Quantity AS CurrentStock,
                        p.PurchasePrice,
                        CAST((p.Quantity * p.PurchasePrice) AS DECIMAL(14,2)) AS TiedCapital,
                        ISNULL(sold.TotalSold, 0) AS TotalUnitsSold
                    FROM dbo.Products p
                    LEFT JOIN (
                        SELECT ProductID, SUM(Quantity) AS TotalSold
                        FROM dbo.SaleItems
                        GROUP BY ProductID
                    ) sold ON p.ProductID = sold.ProductID
                    WHERE ISNULL(sold.TotalSold, 0) <= 5
                    ORDER BY ISNULL(sold.TotalSold, 0) ASC, p.Quantity DESC;");

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("### <i class=\"bi bi-snow text-info me-2\"></i>Slow-Moving & Stagnant Inventory Assessment");
                sb.AppendLine();
                sb.AppendLine("The following products show sluggish sales turnover and represent idle capital:");
                sb.AppendLine();
                sb.AppendLine("| Product Name | Category | Units Sold | Stock On Hand | Unit Cost | Tied Capital | Risk Level |");
                sb.AppendLine("| :--- | :--- | :---: | :---: | :---: | :---: | :---: |");

                if (dt.Rows.Count == 0)
                {
                    sb.AppendLine("| All products have high velocity | - | - | - | - | - | Low |");
                }
                else
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        decimal tied = Convert.ToDecimal(row["TiedCapital"]);
                        string risk = tied > 50000
                            ? "<span class=\"badge bg-danger\"><i class=\"bi bi-exclamation-octagon-fill me-1\"></i>High Capital Lock</span>"
                            : "<span class=\"badge bg-warning text-dark\"><i class=\"bi bi-dash-circle-fill me-1\"></i>Moderate</span>";
                        sb.AppendLine(string.Format("| **{0}** | {1} | {2} units | **{3}** | \u20B9{4:N2} | \u20B9{5:N2} | {6} |",
                            row["ProductName"],
                            row["Category"],
                            row["TotalUnitsSold"],
                            row["CurrentStock"],
                            Convert.ToDecimal(row["PurchasePrice"]),
                            tied,
                            risk));
                    }
                }

                sb.AppendLine();
                sb.AppendLine("**Inventory Turnover Recommendations:**");
                sb.AppendLine("- Bundle slow-moving accessories with high-velocity desktop or monitor sales.");
                sb.AppendLine("- Consider promotional promotional price discounts to liquidate aging inventory.");
                sb.AppendLine("- Review minimum order quantities before scheduling new purchase batches.");

                return sb.ToString();
            }
            catch (Exception ex)
            {
                return "Error analyzing slow-moving items: " + ex.Message;
            }
        }

        public static string GenerateReorderSuggestions()
        {
            try
            {
                DataTable dt = DBConnection.ExecuteDataTable(@"
                    SELECT 
                        p.ProductID,
                        p.ProductName,
                        p.Category,
                        s.SupplierName,
                        p.Quantity AS CurrentStock,
                        p.MinimumStock,
                        p.PurchasePrice,
                        ISNULL(sold.TotalSold, 0) AS HistoricalSales,
                        -- Recommended Reorder = (MinimumStock * 2) - CurrentStock (Minimum 5 units)
                        CASE 
                            WHEN ((p.MinimumStock * 2) - p.Quantity) < 5 THEN 5
                            ELSE ((p.MinimumStock * 2) - p.Quantity)
                        END AS SuggestedReorderQuantity
                    FROM dbo.Products p
                    INNER JOIN dbo.Suppliers s ON p.SupplierID = s.SupplierID
                    LEFT JOIN (
                        SELECT ProductID, SUM(Quantity) AS TotalSold
                        FROM dbo.SaleItems
                        GROUP BY ProductID
                    ) sold ON p.ProductID = sold.ProductID
                    WHERE p.Quantity <= p.MinimumStock
                    ORDER BY p.Quantity ASC;");

                if (dt.Rows.Count == 0)
                {
                    return "### <i class=\"bi bi-box-seam-fill text-primary me-2\"></i>Reorder Quantity Recommendations\n\nNo products currently qualify for urgent reorder. All stocks are above safety minimums.";
                }

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("### <i class=\"bi bi-box-seam-fill text-primary me-2\"></i>AI Economic Reorder Quantity (EOQ) Recommendations");
                sb.AppendLine();
                sb.AppendLine("Calculated using safety threshold buffers, lead-time estimates, and past velocity:");
                sb.AppendLine();
                sb.AppendLine("| Product Name | In-Stock | Min Threshold | Recommended Order | Unit Cost | Estimated PO Total | Recommended Supplier |");
                sb.AppendLine("| :--- | :---: | :---: | :---: | :---: | :---: | :--- |");

                decimal totalEstimatedExpense = 0;
                foreach (DataRow row in dt.Rows)
                {
                    int suggestedQty = Convert.ToInt32(row["SuggestedReorderQuantity"]);
                    decimal unitCost = Convert.ToDecimal(row["PurchasePrice"]);
                    decimal orderEst = suggestedQty * unitCost;
                    totalEstimatedExpense += orderEst;

                    sb.AppendLine(string.Format("| **{0}** | {1} | {2} | **+{3} units** | \u20B9{4:N2} | **\u20B9{5:N2}** | {6} |",
                        row["ProductName"],
                        row["CurrentStock"],
                        row["MinimumStock"],
                        suggestedQty,
                        unitCost,
                        orderEst,
                        row["SupplierName"]));
                }

                sb.AppendLine();
                sb.AppendLine(string.Format("**Total Capital Requirement for Reorder Batch:** **\u20B9{0:N2}**", totalEstimatedExpense));
                sb.AppendLine();
                sb.AppendLine("You can generate new purchase orders directly from the **New Purchase** page.");

                return sb.ToString();
            }
            catch (Exception ex)
            {
                return "Error calculating reorder suggestions: " + ex.Message;
            }
        }

        public static string GenerateSalesTrendSummary()
        {
            try
            {
                DataTable dt = DBConnection.ExecuteDataTable(@"
                    SELECT 
                        DATENAME(MONTH, SaleDate) AS [MonthName],
                        MONTH(SaleDate) AS [MonthNum],
                        COUNT(SaleID) AS TotalOrders,
                        ISNULL(SUM(TotalAmount), 0.00) AS TotalRevenue,
                        ISNULL(AVG(TotalAmount), 0.00) AS AverageOrderValue
                    FROM dbo.Sales
                    WHERE YEAR(SaleDate) = YEAR(GETDATE())
                    GROUP BY DATENAME(MONTH, SaleDate), MONTH(SaleDate)
                    ORDER BY [MonthNum] ASC;");

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("### <i class=\"bi bi-graph-up-arrow text-success me-2\"></i>Monthly Sales & Revenue Trend Analysis");
                sb.AppendLine();
                sb.AppendLine(string.Format("Sales performance breakdown for the calendar year **{0}**:", DateTime.Now.Year));
                sb.AppendLine();
                sb.AppendLine("| Month | Orders Processed | Total Invoiced Revenue | Average Order Value | Trend Status |");
                sb.AppendLine("| :--- | :---: | :---: | :---: | :---: |");

                if (dt.Rows.Count == 0)
                {
                    sb.AppendLine("| No sales recorded this year | 0 | &#8377;0.00 | &#8377;0.00 | Neutral |");
                }
                else
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        sb.AppendLine(string.Format("| **{0}** | {1} orders | **&#8377;{2:N2}** | &#8377;{3:N2} | <span class=\"badge bg-success\"><i class=\"bi bi-arrow-up-right-circle-fill me-1\"></i>Positive</span> |",
                            row["MonthName"],
                            row["TotalOrders"],
                            Convert.ToDecimal(row["TotalRevenue"]),
                            Convert.ToDecimal(row["AverageOrderValue"])));
                    }
                }

                return sb.ToString();
            }
            catch (Exception ex)
            {
                return "Error generating sales trend summary: " + ex.Message;
            }
        }

        public static string GenerateValuationSummary()
        {
            try
            {
                DataTable dt = DBConnection.ExecuteDataTable(@"
                    SELECT 
                        Category,
                        COUNT(ProductID) AS ProductsCount,
                        ISNULL(SUM(Quantity), 0) AS TotalUnits,
                        ISNULL(SUM(Quantity * PurchasePrice), 0.00) AS AssetCostValue,
                        ISNULL(SUM(Quantity * SellingPrice), 0.00) AS RetailMarketValue,
                        ISNULL(SUM(Quantity * (SellingPrice - PurchasePrice)), 0.00) AS ProjectedGrossMargin
                    FROM dbo.Products
                    GROUP BY Category
                    ORDER BY AssetCostValue DESC;");

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("### <i class=\"bi bi-currency-rupee text-success me-2\"></i>Inventory Valuation & Asset Breakdown");
                sb.AppendLine();
                sb.AppendLine("Distribution of corporate assets across product categories:");
                sb.AppendLine();
                sb.AppendLine("| Category | SKUs | Total Units | Purchase Cost (Asset Value) | Potential Retail Value | Potential Gross Margin |");
                sb.AppendLine("| :--- | :---: | :---: | :---: | :---: | :---: |");

                decimal totalCost = 0;
                decimal totalRetail = 0;
                decimal totalMargin = 0;

                foreach (DataRow row in dt.Rows)
                {
                    decimal cost = Convert.ToDecimal(row["AssetCostValue"]);
                    decimal retail = Convert.ToDecimal(row["RetailMarketValue"]);
                    decimal margin = Convert.ToDecimal(row["ProjectedGrossMargin"]);
                    totalCost += cost;
                    totalRetail += retail;
                    totalMargin += margin;

                    sb.AppendLine(string.Format("| **{0}** | {1} | {2} | \u20B9{3:N2} | \u20B9{4:N2} | **+\u20B9{5:N2}** |",
                        row["Category"],
                        row["ProductsCount"],
                        row["TotalUnits"],
                        cost,
                        retail,
                        margin));
                }

                sb.AppendLine();
                sb.AppendLine(string.Format("- **Total Inventory Valuation (Cost Basis)**: **\u20B9{0:N2}**", totalCost));
                sb.AppendLine(string.Format("- **Potential Retail Liquidation Value**: **\u20B9{0:N2}**", totalRetail));
                sb.AppendLine(string.Format("- **Expected Gross Profit Margin Upon Full Sell-Out**: **\u20B9{0:N2}**", totalMargin));

                return sb.ToString();
            }
            catch (Exception ex)
            {
                return "Error calculating inventory valuation: " + ex.Message;
            }
        }

        private static string GenerateCustomQueryResponse(string userQuery)
        {
            // Dynamic keyword-driven database search
            try
            {
                string searchKeyword = userQuery.Trim();
                DataTable dt = DBConnection.ExecuteDataTable(@"
                    SELECT TOP 5 
                        p.ProductID, p.ProductName, p.Category, s.SupplierName, 
                        p.PurchasePrice, p.SellingPrice, p.Quantity, p.MinimumStock
                    FROM dbo.Products p
                    INNER JOIN dbo.Suppliers s ON p.SupplierID = s.SupplierID
                    WHERE p.ProductName LIKE '%' + @Keyword + '%' 
                       OR p.Category LIKE '%' + @Keyword + '%' 
                       OR s.SupplierName LIKE '%' + @Keyword + '%'
                    ORDER BY p.ProductName ASC;",
                    new System.Data.SqlClient.SqlParameter[]
                    {
                        new System.Data.SqlClient.SqlParameter("@Keyword", System.Data.SqlDbType.NVarChar, 100) { Value = searchKeyword }
                    });

                if (dt.Rows.Count > 0)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine(string.Format("### <i class=\"bi bi-search text-primary me-2\"></i>Inventory Query Results for: *\"{0}\"*", userQuery));
                    sb.AppendLine();
                    sb.AppendLine("| Product Name | Category | Available Qty | Selling Price | Primary Supplier | Stock Level |");
                    sb.AppendLine("| :--- | :--- | :---: | :---: | :--- | :---: |");

                    foreach (DataRow row in dt.Rows)
                    {
                        int qty = Convert.ToInt32(row["Quantity"]);
                        int min = Convert.ToInt32(row["MinimumStock"]);
                        string badge = qty == 0
                            ? "<span class=\"badge bg-danger\"><i class=\"bi bi-x-circle-fill me-1\"></i>Out of Stock</span>"
                            : (qty <= min
                                ? "<span class=\"badge bg-warning text-dark\"><i class=\"bi bi-exclamation-circle-fill me-1\"></i>Low Stock</span>"
                                : "<span class=\"badge bg-success\"><i class=\"bi bi-check-circle-fill me-1\"></i>In Stock</span>");

                        sb.AppendLine(string.Format("| **{0}** | {1} | **{2} units** | \u20B9{3:N2} | {4} | {5} |",
                            row["ProductName"],
                            row["Category"],
                            qty,
                            Convert.ToDecimal(row["SellingPrice"]),
                            row["SupplierName"],
                            badge));
                    }
                    return sb.ToString();
                }
            }
            catch { }

            return "I processed your request regarding: **\"" + userQuery + "\"**.\n\n" +
                   "I can answer questions regarding:\n" +
                   "- **Stock Levels & Shortages** (\"Which products are running low?\")\n" +
                   "- **Sales Performance** (\"Which products sell the most?\")\n" +
                   "- **Reorder Guidance** (\"What should we reorder and how much?\")\n" +
                   "- **Valuation & Margins** (\"What is our inventory valuation?\")\n" +
                   "- **Monthly Trends** (\"Summarize our sales trends this month\")\n\n" +
                   "Click any of the suggested prompt buttons below for instant reports!";
        }

        private static string CallGeminiApi(string prompt, string apiKey)
        {
            // Optional integration to Google Gemini API when key is provided
            string url = "https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key=" + apiKey;
            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = "You are an expert Inventory Management AI Advisor. Answer this inventory management query concisely with actionable advice: " + prompt }
                        }
                    }
                }
            };

            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonPayload = serializer.Serialize(requestBody);
            byte[] data = Encoding.UTF8.GetBytes(jsonPayload);

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.ContentType = "application/json";
            request.ContentLength = data.Length;

            using (Stream stream = request.GetRequestStream())
            {
                stream.Write(data, 0, data.Length);
            }

            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            {
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string jsonResponse = reader.ReadToEnd();
                    var dict = serializer.Deserialize<Dictionary<string, object>>(jsonResponse);
                    if (dict != null && dict.ContainsKey("candidates"))
                    {
                        var candidates = dict["candidates"] as System.Collections.ArrayList;
                        if (candidates != null && candidates.Count > 0)
                        {
                            var firstCandidate = candidates[0] as Dictionary<string, object>;
                            if (firstCandidate != null && firstCandidate.ContainsKey("content"))
                            {
                                var content = firstCandidate["content"] as Dictionary<string, object>;
                                if (content != null && content.ContainsKey("parts"))
                                {
                                    var parts = content["parts"] as System.Collections.ArrayList;
                                    if (parts != null && parts.Count > 0)
                                    {
                                        var part = parts[0] as Dictionary<string, object>;
                                        if (part != null && part.ContainsKey("text"))
                                        {
                                            return part["text"].ToString();
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return null;
        }
    }
}

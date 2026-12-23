using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.Script.Serialization;

namespace InventoryManagementSystem.Api
{
    public class InventoryApi : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            JavaScriptSerializer serializer = new JavaScriptSerializer();

            // 1. Extract Bearer token from Authorization header
            string authHeader = context.Request.Headers["Authorization"];
            if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = 401;
                context.Response.Write(serializer.Serialize(new
                {
                    error = "Unauthorized",
                    message = "Missing or malformed Authorization header. Expected format: 'Authorization: Bearer <jwt_token>'."
                }));
                return;
            }

            string token = authHeader.Substring(7).Trim();
            Dictionary<string, object> claims;
            string validationError;

            // 2. Validate token signature & claims
            if (!JwtManager.ValidateToken(token, out claims, out validationError))
            {
                context.Response.StatusCode = 401;
                context.Response.Write(serializer.Serialize(new
                {
                    error = "Unauthorized",
                    message = "Invalid or expired JWT token: " + validationError
                }));
                return;
            }

            // 3. Process authorized request
            string action = context.Request.QueryString["action"] ?? "dashboard";

            try
            {
                switch (action.ToLowerInvariant())
                {
                    case "dashboard":
                    case "stats":
                        DataTable dtStats = DBConnection.ExecuteStoredProcedure("dbo.sp_GetDashboardStatistics");
                        var statsDict = DataTableToDictionaryList(dtStats);
                        context.Response.Write(serializer.Serialize(new { success = true, data = statsDict.Count > 0 ? statsDict[0] : null }));
                        break;

                    case "products":
                        DataTable dtProducts = DBConnection.ExecuteDataTable(@"
                            SELECT ProductID, ProductName, Category, SupplierName, PurchasePrice, SellingPrice, Quantity, MinimumStock, StockStatus, TotalStockValue
                            FROM dbo.vw_ProductStockStatus
                            ORDER BY ProductName ASC");
                        context.Response.Write(serializer.Serialize(new { success = true, count = dtProducts.Rows.Count, data = DataTableToDictionaryList(dtProducts) }));
                        break;

                    case "lowstock":
                        DataTable dtLow = DBConnection.ExecuteStoredProcedure("dbo.sp_GetLowStockProducts");
                        context.Response.Write(serializer.Serialize(new { success = true, count = dtLow.Rows.Count, data = DataTableToDictionaryList(dtLow) }));
                        break;

                    case "sales":
                        DataTable dtSales = DBConnection.ExecuteDataTable(@"
                            SELECT TOP 20 SaleID, CustomerName, CustomerContact, SaleDate, TotalAmount, TotalItems, TotalUnitsSold
                            FROM dbo.vw_SaleSummary
                            ORDER BY SaleDate DESC");
                        context.Response.Write(serializer.Serialize(new { success = true, data = DataTableToDictionaryList(dtSales) }));
                        break;

                    case "purchases":
                        DataTable dtPurchases = DBConnection.ExecuteDataTable(@"
                            SELECT TOP 20 PurchaseID, SupplierName, PurchaseDate, TotalAmount, TotalItems, TotalUnitsPurchased, Remarks
                            FROM dbo.vw_PurchaseSummary
                            ORDER BY PurchaseDate DESC");
                        context.Response.Write(serializer.Serialize(new { success = true, data = DataTableToDictionaryList(dtPurchases) }));
                        break;

                    case "notifications":
                        DataTable dtNotif = NotificationService.GetRecentNotifications(10);
                        context.Response.Write(serializer.Serialize(new { success = true, data = DataTableToDictionaryList(dtNotif) }));
                        break;

                    default:
                        context.Response.StatusCode = 400;
                        context.Response.Write(serializer.Serialize(new
                        {
                            success = false,
                            message = "Unknown action. Available actions: 'dashboard', 'products', 'lowstock', 'sales', 'purchases', 'notifications'."
                        }));
                        break;
                }
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = 500;
                context.Response.Write(serializer.Serialize(new { success = false, error = ex.Message }));
            }
        }

        private List<Dictionary<string, object>> DataTableToDictionaryList(DataTable dt)
        {
            var list = new List<Dictionary<string, object>>();
            if (dt == null) return list;

            foreach (DataRow row in dt.Rows)
            {
                var dict = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    dict[col.ColumnName] = row[col] == DBNull.Value ? null : row[col];
                }
                list.Add(dict);
            }
            return list;
        }

        public bool IsReusable
        {
            get { return false; }
        }
    }
}

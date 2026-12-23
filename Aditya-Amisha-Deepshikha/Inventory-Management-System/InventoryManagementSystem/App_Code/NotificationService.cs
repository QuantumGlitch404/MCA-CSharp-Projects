using System;
using System.Data;
using System.Data.SqlClient;

namespace InventoryManagementSystem
{
    /// <summary>
    /// In-App Notification Service for Inventory & Stock Management System
    /// Handles database persistence, querying, unread counting, and state updates.
    /// </summary>
    public static class NotificationService
    {
        public static void AddNotification(string title, string message, string type, string linkUrl, int? userId = null)
        {
            try
            {
                string query = @"
                    INSERT INTO dbo.Notifications (UserID, Title, Message, Type, IsRead, LinkUrl, CreatedDate)
                    VALUES (@UserID, @Title, @Message, @Type, 0, @LinkUrl, GETDATE());";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@UserID", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value },
                    new SqlParameter("@Title", SqlDbType.NVarChar, 150) { Value = title },
                    new SqlParameter("@Message", SqlDbType.NVarChar, 500) { Value = message },
                    new SqlParameter("@Type", SqlDbType.NVarChar, 50) { Value = type },
                    new SqlParameter("@LinkUrl", SqlDbType.NVarChar, 255) { Value = (object)linkUrl ?? DBNull.Value }
                };

                DBConnection.ExecuteNonQuery(query, parameters);
            }
            catch
            {
                // Silently handle if table is temporarily unreachable
            }
        }

        public static int GetUnreadCount(int? userId = null)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM dbo.Notifications WHERE IsRead = 0 AND (@UserID IS NULL OR UserID = @UserID OR UserID IS NULL)";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@UserID", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value }
                };

                object result = DBConnection.ExecuteScalar(query, parameters);
                return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
            }
            catch
            {
                return 0;
            }
        }

        public static DataTable GetRecentNotifications(int limit = 5, int? userId = null)
        {
            try
            {
                string query = string.Format(@"
                    SELECT TOP {0} NotificationID, UserID, Title, Message, Type, IsRead, LinkUrl, CreatedDate
                    FROM dbo.Notifications
                    WHERE (@UserID IS NULL OR UserID = @UserID OR UserID IS NULL)
                    ORDER BY IsRead ASC, CreatedDate DESC", limit);

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@UserID", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value }
                };

                return DBConnection.ExecuteDataTable(query, parameters);
            }
            catch
            {
                return new DataTable();
            }
        }

        public static DataTable GetAllNotifications(int? userId = null, string typeFilter = null)
        {
            try
            {
                string query = @"
                    SELECT NotificationID, UserID, Title, Message, Type, IsRead, LinkUrl, CreatedDate
                    FROM dbo.Notifications
                    WHERE (@UserID IS NULL OR UserID = @UserID OR UserID IS NULL)
                      AND (@TypeFilter IS NULL OR @TypeFilter = '' OR Type = @TypeFilter)
                    ORDER BY CreatedDate DESC";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@UserID", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value },
                    new SqlParameter("@TypeFilter", SqlDbType.NVarChar, 50) { Value = string.IsNullOrEmpty(typeFilter) || typeFilter == "All" ? (object)DBNull.Value : typeFilter }
                };

                return DBConnection.ExecuteDataTable(query, parameters);
            }
            catch
            {
                return new DataTable();
            }
        }

        public static void MarkAsRead(int notificationId)
        {
            try
            {
                string query = "UPDATE dbo.Notifications SET IsRead = 1 WHERE NotificationID = @NotificationID";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@NotificationID", SqlDbType.Int) { Value = notificationId }
                };
                DBConnection.ExecuteNonQuery(query, parameters);
            }
            catch { }
        }

        public static void MarkAllAsRead(int? userId = null)
        {
            try
            {
                string query = "UPDATE dbo.Notifications SET IsRead = 1 WHERE (@UserID IS NULL OR UserID = @UserID OR UserID IS NULL)";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@UserID", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value }
                };
                DBConnection.ExecuteNonQuery(query, parameters);
            }
            catch { }
        }

        public static void ClearReadNotifications(int? userId = null)
        {
            try
            {
                string query = "DELETE FROM dbo.Notifications WHERE IsRead = 1 AND (@UserID IS NULL OR UserID = @UserID OR UserID IS NULL)";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@UserID", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value }
                };
                DBConnection.ExecuteNonQuery(query, parameters);
            }
            catch { }
        }
    }
}

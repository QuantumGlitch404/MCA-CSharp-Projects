using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace InventoryManagementSystem
{
    /// <summary>
    /// Centralized ADO.NET Database Utility for Inventory & Stock Management System
    /// Handles database connections, parameterized queries, stored procedures,
    /// transactions, secure cryptographic password hashing, and auto-initialization.
    /// </summary>
    public static class DBConnection
    {
        private static readonly string ConnectionStringName = "InventoryConnectionString";
        private static bool _databaseInitialized = false;
        private static readonly object _initLock = new object();

        /// <summary>
        /// Retrieves the connection string from Web.config
        /// </summary>
        public static string GetConnectionString()
        {
            var connSetting = ConfigurationManager.ConnectionStrings[ConnectionStringName];
            if (connSetting == null || string.IsNullOrWhiteSpace(connSetting.ConnectionString))
            {
                throw new InvalidOperationException(string.Format("Connection string '{0}' not found in Web.config.", ConnectionStringName));
            }
            return connSetting.ConnectionString;
        }

        /// <summary>
        /// Automatically checks and initializes InventoryDB schema & tables if they do not exist
        /// </summary>
        public static void EnsureDatabaseInitialized()
        {
            if (_databaseInitialized) return;

            lock (_initLock)
            {
                if (_databaseInitialized) return;

                try
                {
                    string appConnStr = GetConnectionString();
                    SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(appConnStr);
                    string targetDb = string.IsNullOrEmpty(builder.InitialCatalog) ? "InventoryDB" : builder.InitialCatalog;

                    // 1. Connect to master database on the same SQL instance to check/create InventoryDB
                    SqlConnectionStringBuilder masterBuilder = new SqlConnectionStringBuilder(appConnStr);
                    masterBuilder.InitialCatalog = "master";

                    using (SqlConnection masterCon = new SqlConnection(masterBuilder.ConnectionString))
                    {
                        masterCon.Open();

                        bool dbExists = false;
                        using (SqlCommand cmdCheck = new SqlCommand("SELECT COUNT(*) FROM sys.databases WHERE name = @dbName", masterCon))
                        {
                            cmdCheck.Parameters.Add("@dbName", SqlDbType.NVarChar, 128).Value = targetDb;
                            dbExists = (Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0);
                        }

                        if (!dbExists)
                        {
                            using (SqlCommand cmdCreate = new SqlCommand(string.Format("CREATE DATABASE [{0}]", targetDb), masterCon))
                            {
                                cmdCreate.ExecuteNonQuery();
                            }
                        }
                    }

                    // 2. Connect to the target InventoryDB database to verify tables exist & apply upgrades
                    using (SqlConnection targetCon = new SqlConnection(appConnStr))
                    {
                        targetCon.Open();

                        bool tablesExist = false;
                        using (SqlCommand cmdTableCheck = new SqlCommand("SELECT COUNT(*) FROM sys.tables WHERE name = 'Users'", targetCon))
                        {
                            tablesExist = (Convert.ToInt32(cmdTableCheck.ExecuteScalar()) > 0);
                        }

                        bool upgradeRequired = false;
                        using (SqlCommand cmdTableCheck = new SqlCommand(@"
                            SELECT CASE 
                                WHEN NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Notifications')
                                  OR NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Users') AND name = 'IsActive')
                                  OR NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Users') AND name = 'Department')
                                THEN 1 ELSE 0 END", targetCon))
                        {
                            upgradeRequired = (Convert.ToInt32(cmdTableCheck.ExecuteScalar()) == 1);
                        }

                        if (!tablesExist || upgradeRequired)
                        {
                            // Load InventoryDB.sql script and execute it
                            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                            string sqlPath = Path.Combine(baseDir, "Database", "InventoryDB.sql");

                            if (!File.Exists(sqlPath))
                            {
                                // Fallback path if running in nested directory
                                sqlPath = Path.Combine(baseDir, "..", "Database", "InventoryDB.sql");
                            }

                            if (File.Exists(sqlPath))
                            {
                                string scriptText = File.ReadAllText(sqlPath);
                                // Split on GO statements
                                string[] batches = Regex.Split(scriptText, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

                                foreach (string batch in batches)
                                {
                                    string trimmed = batch.Trim();
                                    if (string.IsNullOrEmpty(trimmed)) continue;
                                    if (trimmed.StartsWith("CREATE DATABASE", StringComparison.OrdinalIgnoreCase)) continue;
                                    if (trimmed.StartsWith("USE ", StringComparison.OrdinalIgnoreCase)) continue;

                                    try
                                    {
                                        using (SqlCommand cmdBatch = new SqlCommand(trimmed, targetCon))
                                        {
                                            cmdBatch.ExecuteNonQuery();
                                        }
                                    }
                                    catch (Exception)
                                    {
                                        // Continue executing subsequent batches
                                    }
                                }
                            }
                        }
                    }

                    _databaseInitialized = true;
                }
                catch (Exception)
                {
                    // If master connection is not permitted, allow standard execution to attempt connecting
                }
            }
        }

        /// <summary>
        /// Returns a new SqlConnection instance ready to be used
        /// </summary>
        public static SqlConnection GetConnection()
        {
            EnsureDatabaseInitialized();
            return new SqlConnection(GetConnectionString());
        }

        /// <summary>
        /// Executes a parameterized query (INSERT, UPDATE, DELETE) and returns rows affected
        /// </summary>
        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null, CommandType commandType = CommandType.Text)
        {
            EnsureDatabaseInitialized();
            using (SqlConnection con = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.CommandType = commandType;
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Executes a parameterized query and returns the first column of the first row
        /// </summary>
        public static object ExecuteScalar(string query, SqlParameter[] parameters = null, CommandType commandType = CommandType.Text)
        {
            EnsureDatabaseInitialized();
            using (SqlConnection con = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.CommandType = commandType;
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    con.Open();
                    return cmd.ExecuteScalar();
                }
            }
        }

        /// <summary>
        /// Executes a parameterized query and fills a DataTable using SqlDataAdapter
        /// </summary>
        public static DataTable ExecuteDataTable(string query, SqlParameter[] parameters = null, CommandType commandType = CommandType.Text)
        {
            EnsureDatabaseInitialized();
            using (SqlConnection con = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.CommandType = commandType;
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        /// <summary>
        /// Executes a Stored Procedure and returns the results in a DataTable
        /// </summary>
        public static DataTable ExecuteStoredProcedure(string spName, SqlParameter[] parameters = null)
        {
            return ExecuteDataTable(spName, parameters, CommandType.StoredProcedure);
        }

        /// <summary>
        /// Executes a Stored Procedure and returns scalar result
        /// </summary>
        public static object ExecuteStoredProcedureScalar(string spName, SqlParameter[] parameters = null)
        {
            return ExecuteScalar(spName, parameters, CommandType.StoredProcedure);
        }

        /// <summary>
        /// Computes SHA-256 hash for secure user passwords (matches SQL Server HASHBYTES SHA2_256)
        /// </summary>
        public static string ComputeSHA256Hash(string rawData)
        {
            if (string.IsNullOrEmpty(rawData)) return string.Empty;

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("X2")); // Uppercase hex representation
                }
                return builder.ToString();
            }
        }
    }
}

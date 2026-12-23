using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Web.UI;

namespace InventoryManagementSystem.Data
{
    public partial class ImportData : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] == null || Session["UserID"] == null)
            {
                Response.Redirect("~/Login.aspx?msg=unauthorized");
            }
        }

        protected void BtnDownloadTemplate_Click(object sender, EventArgs e)
        {
            string target = ddlImportTarget.SelectedValue;
            string csvContent;
            string fileName;

            if (target == "Suppliers")
            {
                fileName = "Suppliers_Import_Template.csv";
                csvContent = "SupplierName,ContactNumber,Email,Address\r\n" +
                             "Apex Tech Components,9876543210,orders@apextech.com,\"Plot 42, Electronic City, Bengaluru\"\r\n" +
                             "Global Micro Devices,9811223344,sales@globalmicro.in,\"Cyber City, Sector 24, Gurugram\"\r\n";
            }
            else
            {
                fileName = "Products_Import_Template.csv";
                csvContent = "ProductName,Category,SupplierID,PurchasePrice,SellingPrice,Quantity,MinimumStock\r\n" +
                             "Wireless Bluetooth Keyboard,Accessories,1,1200.00,1650.00,20,5\r\n" +
                             "USB-C Multiport Hub 7-in-1,Accessories,2,2400.00,3200.00,15,4\r\n";
            }

            Response.Clear();
            Response.ContentType = "text/csv";
            Response.AddHeader("Content-Disposition", "attachment;filename=" + fileName);
            Response.Write(csvContent);
            Response.End();
        }

        protected void BtnStartImport_Click(object sender, EventArgs e)
        {
            if (!fuCsvFile.HasFile)
            {
                ShowAlert("Please choose a CSV file to upload.", "warning");
                return;
            }

            string ext = Path.GetExtension(fuCsvFile.FileName).ToLowerInvariant();
            if (ext != ".csv")
            {
                ShowAlert("Only .csv files are supported for data import.", "danger");
                return;
            }

            string target = ddlImportTarget.SelectedValue;
            StringBuilder log = new StringBuilder();
            int total = 0;
            int success = 0;
            int skipped = 0;

            try
            {
                using (StreamReader reader = new StreamReader(fuCsvFile.PostedFile.InputStream, Encoding.UTF8))
                {
                    string headerLine = reader.ReadLine();
                    if (string.IsNullOrWhiteSpace(headerLine))
                    {
                        ShowAlert("Uploaded CSV file is empty.", "danger");
                        return;
                    }

                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        total++;

                        string[] parts = ParseCsvLine(line);

                        if (target == "Suppliers")
                        {
                            if (parts.Length < 4)
                            {
                                log.AppendLine(string.Format("Row #{0} [SKIPPED]: Insufficient columns ({1}/4).", total, parts.Length));
                                skipped++;
                                continue;
                            }

                            string sName = parts[0].Trim();
                            string sContact = parts[1].Trim();
                            string sEmail = parts[2].Trim();
                            string sAddress = parts[3].Trim();

                            if (string.IsNullOrEmpty(sName))
                            {
                                log.AppendLine(string.Format("Row #{0} [SKIPPED]: Supplier name is blank.", total));
                                skipped++;
                                continue;
                            }

                            // Duplicate check
                            int exists = Convert.ToInt32(DBConnection.ExecuteScalar(
                                "SELECT COUNT(*) FROM dbo.Suppliers WHERE SupplierName = @Name",
                                new SqlParameter[] { new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = sName } }
                            ));

                            if (exists > 0)
                            {
                                log.AppendLine(string.Format("Row #{0} [SKIPPED]: Supplier '{1}' already exists in directory.", total, sName));
                                skipped++;
                                continue;
                            }

                            DBConnection.ExecuteNonQuery(@"
                                INSERT INTO dbo.Suppliers (SupplierName, ContactNumber, Email, Address, CreatedDate)
                                VALUES (@Name, @Contact, @Email, @Address, GETDATE())",
                                new SqlParameter[]
                                {
                                    new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = sName },
                                    new SqlParameter("@Contact", SqlDbType.NVarChar, 15) { Value = sContact },
                                    new SqlParameter("@Email", SqlDbType.NVarChar, 100) { Value = sEmail },
                                    new SqlParameter("@Address", SqlDbType.NVarChar, 250) { Value = sAddress }
                                }
                            );

                            log.AppendLine(string.Format("Row #{0} [SUCCESS]: Supplier '{1}' created.", total, sName));
                            success++;
                        }
                        else // Products
                        {
                            if (parts.Length < 7)
                            {
                                log.AppendLine(string.Format("Row #{0} [SKIPPED]: Insufficient columns ({1}/7).", total, parts.Length));
                                skipped++;
                                continue;
                            }

                            string pName = parts[0].Trim();
                            string category = parts[1].Trim();
                            int supplierId;
                            decimal purchasePrice;
                            decimal sellingPrice;
                            int quantity;
                            int minStock;

                            if (!int.TryParse(parts[2].Trim(), out supplierId) ||
                                !decimal.TryParse(parts[3].Trim(), out purchasePrice) ||
                                !decimal.TryParse(parts[4].Trim(), out sellingPrice) ||
                                !int.TryParse(parts[5].Trim(), out quantity) ||
                                !int.TryParse(parts[6].Trim(), out minStock))
                            {
                                log.AppendLine(string.Format("Row #{0} [SKIPPED]: Numeric formatting error in row '{1}'.", total, pName));
                                skipped++;
                                continue;
                            }

                            // Verify supplier exists
                            int suppExists = Convert.ToInt32(DBConnection.ExecuteScalar(
                                "SELECT COUNT(*) FROM dbo.Suppliers WHERE SupplierID = " + supplierId));
                            if (suppExists == 0)
                            {
                                log.AppendLine(string.Format("Row #{0} [SKIPPED]: Supplier ID {1} not found in database.", total, supplierId));
                                skipped++;
                                continue;
                            }

                            // Duplicate check
                            int prodExists = Convert.ToInt32(DBConnection.ExecuteScalar(
                                "SELECT COUNT(*) FROM dbo.Products WHERE ProductName = @Name",
                                new SqlParameter[] { new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = pName } }
                            ));

                            if (prodExists > 0)
                            {
                                log.AppendLine(string.Format("Row #{0} [SKIPPED]: Product '{1}' already exists in catalog.", total, pName));
                                skipped++;
                                continue;
                            }

                            DBConnection.ExecuteNonQuery(@"
                                INSERT INTO dbo.Products (ProductName, Category, SupplierID, PurchasePrice, SellingPrice, Quantity, MinimumStock, CreatedDate)
                                VALUES (@Name, @Category, @SupplierID, @PurchasePrice, @SellingPrice, @Quantity, @MinimumStock, GETDATE())",
                                new SqlParameter[]
                                {
                                    new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = pName },
                                    new SqlParameter("@Category", SqlDbType.NVarChar, 50) { Value = category },
                                    new SqlParameter("@SupplierID", SqlDbType.Int) { Value = supplierId },
                                    new SqlParameter("@PurchasePrice", SqlDbType.Decimal) { Value = purchasePrice },
                                    new SqlParameter("@SellingPrice", SqlDbType.Decimal) { Value = sellingPrice },
                                    new SqlParameter("@Quantity", SqlDbType.Int) { Value = quantity },
                                    new SqlParameter("@MinimumStock", SqlDbType.Int) { Value = minStock }
                                }
                            );

                            log.AppendLine(string.Format("Row #{0} [SUCCESS]: Product '{1}' created ({2} units).", total, pName, quantity));
                            success++;
                        }
                    }
                }

                // Render Results
                litTotalRows.Text = total.ToString();
                litSuccessRows.Text = success.ToString();
                litSkippedRows.Text = skipped.ToString();
                txtImportLog.Text = log.ToString();

                pnlResults.Visible = true;
                pnlNoImportYet.Visible = false;

                NotificationService.AddNotification(
                    "Data Import Completed",
                    string.Format("Batch import finished: {0} {1} imported successfully, {2} skipped.", success, target, skipped),
                    "System",
                    target == "Products" ? "~/Products/ViewProducts.aspx" : "~/Suppliers/ViewSuppliers.aspx"
                );

                ShowAlert(string.Format("Data import job completed! Successfully imported {0} {1}.", success, target), "success");
            }
            catch (Exception ex)
            {
                ShowAlert("Import error: " + ex.Message, "danger");
            }
        }

        private string[] ParseCsvLine(string line)
        {
            var list = new System.Collections.Generic.List<string>();
            bool inQuotes = false;
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    list.Add(sb.ToString().Trim('"', ' '));
                    sb.Clear();
                }
                else
                {
                    sb.Append(c);
                }
            }
            list.Add(sb.ToString().Trim('"', ' '));
            return list.ToArray();
        }

        private void ShowAlert(string message, string alertType)
        {
            pnlAlert.Visible = true;
            pnlAlert.CssClass = string.Format("alert alert-{0} alert-dismissible fade show", alertType);
            litAlertMessage.Text = message;
        }
    }
}

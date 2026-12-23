using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InventoryManagementSystem.Products
{
    public partial class AddProduct : Page
    {
        private int editProductId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] == null || Session["UserID"] == null)
            {
                Response.Redirect("~/Login.aspx?msg=unauthorized");
                return;
            }

            if (!string.IsNullOrEmpty(Request.QueryString["id"]))
            {
                int.TryParse(Request.QueryString["id"], out editProductId);
            }

            if (!IsPostBack)
            {
                PopulateSuppliersDropdown();

                if (editProductId > 0)
                {
                    litFormTitle.Text = "Edit Product Details";
                    litBreadcrumbAction.Text = "Edit Product #" + editProductId;
                    btnSaveProduct.Text = "Update Product";
                    LoadProductForEdit(editProductId);
                }
            }
        }

        private void PopulateSuppliersDropdown()
        {
            try
            {
                DataTable dt = DBConnection.ExecuteDataTable("SELECT SupplierID, SupplierName FROM dbo.Suppliers ORDER BY SupplierName ASC");
                ddlSupplier.Items.Clear();
                ddlSupplier.Items.Add(new ListItem("-- Select Supplier --", ""));

                foreach (DataRow row in dt.Rows)
                {
                    ddlSupplier.Items.Add(new ListItem(row["SupplierName"].ToString(), row["SupplierID"].ToString()));
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Failed to load suppliers: " + ex.Message, "danger");
            }
        }

        private void LoadProductForEdit(int productId)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@ProductID", SqlDbType.Int) { Value = productId }
                };

                DataTable dt = DBConnection.ExecuteDataTable("SELECT * FROM dbo.Products WHERE ProductID = @ProductID", parameters);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtProductName.Text = row["ProductName"].ToString();

                    if (ddlCategory.Items.FindByValue(row["Category"].ToString()) != null)
                    {
                        ddlCategory.SelectedValue = row["Category"].ToString();
                    }
                    else
                    {
                        ddlCategory.Items.Add(new ListItem(row["Category"].ToString(), row["Category"].ToString()));
                        ddlCategory.SelectedValue = row["Category"].ToString();
                    }

                    if (ddlSupplier.Items.FindByValue(row["SupplierID"].ToString()) != null)
                    {
                        ddlSupplier.SelectedValue = row["SupplierID"].ToString();
                    }

                    txtPurchasePrice.Text = Convert.ToDecimal(row["PurchasePrice"]).ToString("0.00");
                    txtSellingPrice.Text = Convert.ToDecimal(row["SellingPrice"]).ToString("0.00");
                    txtQuantity.Text = row["Quantity"].ToString();
                    txtMinStock.Text = row["MinimumStock"].ToString();
                }
                else
                {
                    ShowAlert("Product not found.", "warning");
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Failed to load product details: " + ex.Message, "danger");
            }
        }

        protected void BtnSaveProduct_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string productName = txtProductName.Text.Trim();
            string category = ddlCategory.SelectedValue;
            int supplierId;
            decimal purchasePrice, sellingPrice;
            int quantity, minStock;

            if (!int.TryParse(ddlSupplier.SelectedValue, out supplierId))
            {
                ShowAlert("Please select a valid supplier.", "danger");
                return;
            }

            if (!decimal.TryParse(txtPurchasePrice.Text.Trim(), out purchasePrice) || purchasePrice < 0)
            {
                ShowAlert("Please enter a valid purchase price >= 0.", "danger");
                return;
            }

            if (!decimal.TryParse(txtSellingPrice.Text.Trim(), out sellingPrice) || sellingPrice < 0)
            {
                ShowAlert("Please enter a valid selling price >= 0.", "danger");
                return;
            }

            if (!int.TryParse(txtQuantity.Text.Trim(), out quantity) || quantity < 0)
            {
                ShowAlert("Please enter a valid stock quantity >= 0.", "danger");
                return;
            }

            if (!int.TryParse(txtMinStock.Text.Trim(), out minStock) || minStock < 0)
            {
                ShowAlert("Please enter a valid minimum stock level >= 0.", "danger");
                return;
            }

            try
            {
                if (editProductId > 0)
                {
                    // Update existing product
                    string updateQuery = @"
                        UPDATE dbo.Products
                        SET ProductName = @ProductName,
                            Category = @Category,
                            SupplierID = @SupplierID,
                            PurchasePrice = @PurchasePrice,
                            SellingPrice = @SellingPrice,
                            Quantity = @Quantity,
                            MinimumStock = @MinimumStock
                        WHERE ProductID = @ProductID";

                    SqlParameter[] updateParams = new SqlParameter[]
                    {
                        new SqlParameter("@ProductID", SqlDbType.Int) { Value = editProductId },
                        new SqlParameter("@ProductName", SqlDbType.NVarChar, 100) { Value = productName },
                        new SqlParameter("@Category", SqlDbType.NVarChar, 50) { Value = category },
                        new SqlParameter("@SupplierID", SqlDbType.Int) { Value = supplierId },
                        new SqlParameter("@PurchasePrice", SqlDbType.Decimal) { Value = purchasePrice },
                        new SqlParameter("@SellingPrice", SqlDbType.Decimal) { Value = sellingPrice },
                        new SqlParameter("@Quantity", SqlDbType.Int) { Value = quantity },
                        new SqlParameter("@MinimumStock", SqlDbType.Int) { Value = minStock }
                    };

                    DBConnection.ExecuteNonQuery(updateQuery, updateParams);
                    Response.Redirect("~/Products/ViewProducts.aspx?msg=updated", false);
                }
                else
                {
                    // Insert new product
                    string insertQuery = @"
                        INSERT INTO dbo.Products 
                        (ProductName, Category, SupplierID, PurchasePrice, SellingPrice, Quantity, MinimumStock)
                        VALUES 
                        (@ProductName, @Category, @SupplierID, @PurchasePrice, @SellingPrice, @Quantity, @MinimumStock)";

                    SqlParameter[] insertParams = new SqlParameter[]
                    {
                        new SqlParameter("@ProductName", SqlDbType.NVarChar, 100) { Value = productName },
                        new SqlParameter("@Category", SqlDbType.NVarChar, 50) { Value = category },
                        new SqlParameter("@SupplierID", SqlDbType.Int) { Value = supplierId },
                        new SqlParameter("@PurchasePrice", SqlDbType.Decimal) { Value = purchasePrice },
                        new SqlParameter("@SellingPrice", SqlDbType.Decimal) { Value = sellingPrice },
                        new SqlParameter("@Quantity", SqlDbType.Int) { Value = quantity },
                        new SqlParameter("@MinimumStock", SqlDbType.Int) { Value = minStock }
                    };

                    DBConnection.ExecuteNonQuery(insertQuery, insertParams);
                    Response.Redirect("~/Products/ViewProducts.aspx?msg=added", false);
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error saving product: " + ex.Message, "danger");
            }
        }

        private void ShowAlert(string message, string alertType)
        {
            pnlAlert.Visible = true;
            pnlAlert.CssClass = string.Format("alert alert-{0} alert-dismissible fade show", alertType);
            litAlertMessage.Text = string.Format("<i class='bi bi-info-circle-fill me-2'></i>{0}", message);
        }
    }
}

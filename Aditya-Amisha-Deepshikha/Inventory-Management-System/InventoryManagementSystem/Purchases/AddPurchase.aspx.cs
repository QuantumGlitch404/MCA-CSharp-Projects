using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InventoryManagementSystem.Purchases
{
    public partial class AddPurchase : Page
    {
        private DataTable PurchaseCart
        {
            get
            {
                if (ViewState["PurchaseCart"] == null)
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("ProductID", typeof(int));
                    dt.Columns.Add("ProductName", typeof(string));
                    dt.Columns.Add("Quantity", typeof(int));
                    dt.Columns.Add("PurchasePrice", typeof(decimal));
                    dt.Columns.Add("Subtotal", typeof(decimal));
                    ViewState["PurchaseCart"] = dt;
                }
                return (DataTable)ViewState["PurchaseCart"];
            }
            set
            {
                ViewState["PurchaseCart"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] == null || Session["UserID"] == null)
            {
                Response.Redirect("~/Login.aspx?msg=unauthorized");
                return;
            }

            if (!IsPostBack)
            {
                txtPurchaseDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                PopulateSuppliers();
                PopulateProducts();

                // Check for incoming preselected product (e.g. from Low Stock alert or Dashboard)
                string preProdId = Request.QueryString["prodId"];
                if (!string.IsNullOrEmpty(preProdId))
                {
                    if (ddlProduct.Items.FindByValue(preProdId) != null)
                    {
                        ddlProduct.SelectedValue = preProdId;
                        DdlProduct_SelectedIndexChanged(null, EventArgs.Empty);
                    }
                }

                BindCartGrid();
            }
        }

        private void PopulateSuppliers()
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
                ShowAlert("Error loading suppliers: " + ex.Message, "danger");
            }
        }

        private void PopulateProducts(int supplierId = 0)
        {
            try
            {
                string query = "SELECT ProductID, ProductName, PurchasePrice, Quantity FROM dbo.Products";
                SqlParameter[] parameters = null;

                if (supplierId > 0)
                {
                    query += " WHERE SupplierID = @SupplierID";
                    parameters = new SqlParameter[]
                    {
                        new SqlParameter("@SupplierID", SqlDbType.Int) { Value = supplierId }
                    };
                }

                query += " ORDER BY ProductName ASC";

                DataTable dt = DBConnection.ExecuteDataTable(query, parameters);
                ddlProduct.Items.Clear();
                ddlProduct.Items.Add(new ListItem("-- Select Product to Purchase --", ""));

                foreach (DataRow row in dt.Rows)
                {
                    ddlProduct.Items.Add(new ListItem(row["ProductName"].ToString(), row["ProductID"].ToString()));
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading products: " + ex.Message, "danger");
            }
        }

        protected void DdlSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            int supplierId;
            if (int.TryParse(ddlSupplier.SelectedValue, out supplierId))
            {
                PopulateProducts(supplierId);
            }
            else
            {
                PopulateProducts(0);
            }
        }

        protected void DdlProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            int productId;
            if (int.TryParse(ddlProduct.SelectedValue, out productId))
            {
                try
                {
                    SqlParameter[] parameters = new SqlParameter[]
                    {
                        new SqlParameter("@ProductID", SqlDbType.Int) { Value = productId }
                    };

                    DataTable dt = DBConnection.ExecuteDataTable("SELECT PurchasePrice, Quantity FROM dbo.Products WHERE ProductID = @ProductID", parameters);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        decimal cost = Convert.ToDecimal(dt.Rows[0]["PurchasePrice"]);
                        int currentStock = Convert.ToInt32(dt.Rows[0]["Quantity"]);

                        txtItemPrice.Text = cost.ToString("0.00");
                        lblCurrentStockHint.Text = string.Format("{0} units currently in warehouse", currentStock);
                    }
                }
                catch (Exception ex)
                {
                    ShowAlert("Error fetching product details: " + ex.Message, "danger");
                }
            }
            else
            {
                txtItemPrice.Text = string.Empty;
                lblCurrentStockHint.Text = "-";
            }
        }

        protected void BtnAddItem_Click(object sender, EventArgs e)
        {
            int productId;
            if (!int.TryParse(ddlProduct.SelectedValue, out productId))
            {
                ShowAlert("Please select a product to add.", "warning");
                return;
            }

            int quantity;
            if (!int.TryParse(txtItemQuantity.Text.Trim(), out quantity) || quantity <= 0)
            {
                ShowAlert("Quantity must be a positive integer greater than zero.", "danger");
                return;
            }

            decimal price;
            if (!decimal.TryParse(txtItemPrice.Text.Trim(), out price) || price < 0)
            {
                ShowAlert("Purchase price must be a valid positive number.", "danger");
                return;
            }

            string productName = ddlProduct.SelectedItem.Text;
            decimal subtotal = quantity * price;

            DataTable cart = PurchaseCart;
            bool found = false;

            // If product already in cart, increment quantity and subtotal
            foreach (DataRow row in cart.Rows)
            {
                if (Convert.ToInt32(row["ProductID"]) == productId)
                {
                    int existingQty = Convert.ToInt32(row["Quantity"]);
                    int updatedQty = existingQty + quantity;
                    row["Quantity"] = updatedQty;
                    row["PurchasePrice"] = price;
                    row["Subtotal"] = updatedQty * price;
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                DataRow newRow = cart.NewRow();
                newRow["ProductID"] = productId;
                newRow["ProductName"] = productName;
                newRow["Quantity"] = quantity;
                newRow["PurchasePrice"] = price;
                newRow["Subtotal"] = subtotal;
                cart.Rows.Add(newRow);
            }

            PurchaseCart = cart;
            BindCartGrid();

            // Reset Item form
            ddlProduct.SelectedIndex = 0;
            txtItemQuantity.Text = "1";
            txtItemPrice.Text = string.Empty;
            lblCurrentStockHint.Text = "-";
        }

        protected void gvPurchaseItems_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "RemoveItem")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                DataTable cart = PurchaseCart;
                if (index >= 0 && index < cart.Rows.Count)
                {
                    cart.Rows.RemoveAt(index);
                    PurchaseCart = cart;
                    BindCartGrid();
                }
            }
        }

        protected void BtnClearAllItems_Click(object sender, EventArgs e)
        {
            DataTable cart = PurchaseCart;
            cart.Rows.Clear();
            PurchaseCart = cart;
            BindCartGrid();
        }

        private void BindCartGrid()
        {
            DataTable cart = PurchaseCart;
            gvPurchaseItems.DataSource = cart;
            gvPurchaseItems.DataBind();

            int lineItems = cart.Rows.Count;
            int totalUnits = 0;
            decimal grandTotal = 0;

            foreach (DataRow row in cart.Rows)
            {
                totalUnits += Convert.ToInt32(row["Quantity"]);
                grandTotal += Convert.ToDecimal(row["Subtotal"]);
            }

            lblTotalLineItems.Text = lineItems.ToString();
            lblTotalPhysicalUnits.Text = totalUnits.ToString();
            lblGrandTotal.Text = string.Format("&#8377;{0:N2}", grandTotal);
        }

        protected void BtnSavePurchase_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            DataTable cart = PurchaseCart;
            if (cart.Rows.Count == 0)
            {
                ShowAlert("Please add at least one line item product to the purchase order before saving.", "danger");
                return;
            }

            int supplierId;
            if (!int.TryParse(ddlSupplier.SelectedValue, out supplierId))
            {
                ShowAlert("Please select a valid supplier.", "danger");
                return;
            }

            DateTime purchaseDate;
            if (!DateTime.TryParse(txtPurchaseDate.Text.Trim(), out purchaseDate))
            {
                purchaseDate = DateTime.Now;
            }

            string remarks = txtRemarks.Text.Trim();

            decimal grandTotal = 0;
            foreach (DataRow row in cart.Rows)
            {
                grandTotal += Convert.ToDecimal(row["Subtotal"]);
            }

            // ATOMIC DATABASE OPERATION: SQL TRANSACTION
            using (SqlConnection con = DBConnection.GetConnection())
            {
                con.Open();
                using (SqlTransaction trans = con.BeginTransaction())
                {
                    try
                    {
                        // 1. Insert Purchase Order Master Record
                        string poQuery = @"
                            INSERT INTO dbo.Purchases (SupplierID, PurchaseDate, TotalAmount, Remarks)
                            VALUES (@SupplierID, @PurchaseDate, @TotalAmount, @Remarks);
                            SELECT SCOPE_IDENTITY();";

                        int newPurchaseId;
                        using (SqlCommand cmdPO = new SqlCommand(poQuery, con, trans))
                        {
                            cmdPO.Parameters.Add("@SupplierID", SqlDbType.Int).Value = supplierId;
                            cmdPO.Parameters.Add("@PurchaseDate", SqlDbType.DateTime).Value = purchaseDate;
                            cmdPO.Parameters.Add("@TotalAmount", SqlDbType.Decimal).Value = grandTotal;
                            cmdPO.Parameters.Add("@Remarks", SqlDbType.NVarChar, 250).Value = string.IsNullOrEmpty(remarks) ? (object)DBNull.Value : remarks;

                            newPurchaseId = Convert.ToInt32(cmdPO.ExecuteScalar());
                        }

                        // 2. Insert Purchase Detail Items and Increment Product Stock
                        string itemQuery = @"
                            INSERT INTO dbo.PurchaseItems (PurchaseID, ProductID, Quantity, PurchasePrice, Subtotal)
                            VALUES (@PurchaseID, @ProductID, @Quantity, @PurchasePrice, @Subtotal);";

                        string stockIncrementQuery = @"
                            UPDATE dbo.Products
                            SET Quantity = Quantity + @Quantity
                            WHERE ProductID = @ProductID;";

                        foreach (DataRow row in cart.Rows)
                        {
                            int prodId = Convert.ToInt32(row["ProductID"]);
                            int qty = Convert.ToInt32(row["Quantity"]);
                            decimal costPrice = Convert.ToDecimal(row["PurchasePrice"]);
                            decimal subtotal = Convert.ToDecimal(row["Subtotal"]);

                            // Insert Line Item
                            using (SqlCommand cmdItem = new SqlCommand(itemQuery, con, trans))
                            {
                                cmdItem.Parameters.Add("@PurchaseID", SqlDbType.Int).Value = newPurchaseId;
                                cmdItem.Parameters.Add("@ProductID", SqlDbType.Int).Value = prodId;
                                cmdItem.Parameters.Add("@Quantity", SqlDbType.Int).Value = qty;
                                cmdItem.Parameters.Add("@PurchasePrice", SqlDbType.Decimal).Value = costPrice;
                                cmdItem.Parameters.Add("@Subtotal", SqlDbType.Decimal).Value = subtotal;

                                cmdItem.ExecuteNonQuery();
                            }

                            // Automatically Increase Stock in dbo.Products
                            using (SqlCommand cmdStock = new SqlCommand(stockIncrementQuery, con, trans))
                            {
                                cmdStock.Parameters.Add("@Quantity", SqlDbType.Int).Value = qty;
                                cmdStock.Parameters.Add("@ProductID", SqlDbType.Int).Value = prodId;

                                cmdStock.ExecuteNonQuery();
                            }
                        }

                        // 3. Commit Transaction
                        trans.Commit();

                        // In-App Notification for new Purchase
                        try
                        {
                            string supplierName = ddlSupplier.SelectedItem != null ? ddlSupplier.SelectedItem.Text : "Supplier";
                            NotificationService.AddNotification(
                                "New Purchase Order Recorded",
                                string.Format("PO #{0} placed with {1}. Total: \u20B9{2:N2} ({3} items).", newPurchaseId, supplierName, grandTotal, cart.Rows.Count),
                                "Purchase",
                                string.Format("~/Purchases/PurchaseReport.aspx?poid={0}", newPurchaseId)
                            );
                        }
                        catch { }

                        // Clear Cart
                        cart.Rows.Clear();
                        PurchaseCart = cart;

                        // Redirect to Purchase Report with success message
                        Response.Redirect(string.Format("~/Purchases/PurchaseReport.aspx?msg=saved&poid={0}", newPurchaseId), false);
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        ShowAlert("Failed to save purchase transaction: " + ex.Message + " (All changes safely rolled back).", "danger");
                    }
                }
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

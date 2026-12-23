using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InventoryManagementSystem.Sales
{
    public partial class AddSale : Page
    {
        private DataTable SalesCart
        {
            get
            {
                if (ViewState["SalesCart"] == null)
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("ProductID", typeof(int));
                    dt.Columns.Add("ProductName", typeof(string));
                    dt.Columns.Add("Quantity", typeof(int));
                    dt.Columns.Add("SellingPrice", typeof(decimal));
                    dt.Columns.Add("Subtotal", typeof(decimal));
                    ViewState["SalesCart"] = dt;
                }
                return (DataTable)ViewState["SalesCart"];
            }
            set
            {
                ViewState["SalesCart"] = value;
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
                txtSaleDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                PopulateProductsDropdown();
                BindSalesCartGrid();
            }
        }

        private void PopulateProductsDropdown()
        {
            try
            {
                string query = "SELECT ProductID, ProductName, SellingPrice, Quantity, MinimumStock FROM dbo.Products ORDER BY ProductName ASC";
                DataTable dt = DBConnection.ExecuteDataTable(query);

                ddlProduct.Items.Clear();
                ddlProduct.Items.Add(new ListItem("-- Select Product to Sell --", ""));

                foreach (DataRow row in dt.Rows)
                {
                    int qty = Convert.ToInt32(row["Quantity"]);
                    string itemText = string.Format("{0} (Available: {1})", row["ProductName"], qty);
                    ddlProduct.Items.Add(new ListItem(itemText, row["ProductID"].ToString()));
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Failed to load products: " + ex.Message, "danger");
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

                    DataTable dt = DBConnection.ExecuteDataTable("SELECT ProductName, SellingPrice, Quantity, MinimumStock FROM dbo.Products WHERE ProductID = @ProductID", parameters);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        decimal price = Convert.ToDecimal(dt.Rows[0]["SellingPrice"]);
                        int currentStock = Convert.ToInt32(dt.Rows[0]["Quantity"]);
                        int minStock = Convert.ToInt32(dt.Rows[0]["MinimumStock"]);

                        txtSellingPrice.Text = price.ToString("0.00");
                        lblStockStatusBadge.Visible = true;

                        if (currentStock == 0)
                        {
                            lblStockStatusBadge.CssClass = "badge-stock badge-out-stock";
                            lblStockStatusBadge.Text = "<i class='bi bi-x-circle-fill me-1'></i> OUT OF STOCK (0 units available)";
                            btnAddSaleItem.Enabled = false;
                        }
                        else if (currentStock <= minStock)
                        {
                            lblStockStatusBadge.CssClass = "badge-stock badge-low-stock";
                            lblStockStatusBadge.Text = string.Format("<i class='bi bi-exclamation-triangle-fill me-1'></i> LOW STOCK ({0} units available)", currentStock);
                            btnAddSaleItem.Enabled = true;
                        }
                        else
                        {
                            lblStockStatusBadge.CssClass = "badge-stock badge-in-stock";
                            lblStockStatusBadge.Text = string.Format("<i class='bi bi-check-circle-fill me-1'></i> IN STOCK ({0} units available)", currentStock);
                            btnAddSaleItem.Enabled = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    ShowAlert("Error fetching product stock: " + ex.Message, "danger");
                }
            }
            else
            {
                txtSellingPrice.Text = string.Empty;
                lblStockStatusBadge.Visible = false;
                btnAddSaleItem.Enabled = true;
            }
        }

        protected void BtnAddSaleItem_Click(object sender, EventArgs e)
        {
            int productId;
            if (!int.TryParse(ddlProduct.SelectedValue, out productId))
            {
                ShowAlert("Please select a product from the list.", "warning");
                return;
            }

            int requestedQty;
            if (!int.TryParse(txtQuantity.Text.Trim(), out requestedQty) || requestedQty <= 0)
            {
                ShowAlert("Quantity must be a positive integer greater than zero.", "danger");
                return;
            }

            decimal unitPrice;
            if (!decimal.TryParse(txtSellingPrice.Text.Trim(), out unitPrice) || unitPrice < 0)
            {
                ShowAlert("Selling price must be a valid positive number.", "danger");
                return;
            }

            // CRITICAL SERVER-SIDE STOCK VALIDATION: Query DB for live stock
            SqlParameter[] stockCheckParams = new SqlParameter[]
            {
                new SqlParameter("@ProductID", SqlDbType.Int) { Value = productId }
            };

            DataTable dtStock = DBConnection.ExecuteDataTable("SELECT ProductName, Quantity FROM dbo.Products WHERE ProductID = @ProductID", stockCheckParams);
            if (dtStock == null || dtStock.Rows.Count == 0)
            {
                ShowAlert("Product not found in database.", "danger");
                return;
            }

            string productName = dtStock.Rows[0]["ProductName"].ToString();
            int warehouseStock = Convert.ToInt32(dtStock.Rows[0]["Quantity"]);

            // Calculate quantity already placed in cart for this product
            DataTable cart = SalesCart;
            int alreadyInCart = 0;
            foreach (DataRow r in cart.Rows)
            {
                if (Convert.ToInt32(r["ProductID"]) == productId)
                {
                    alreadyInCart = Convert.ToInt32(r["Quantity"]);
                    break;
                }
            }

            int totalRequested = alreadyInCart + requestedQty;

            // Enforce Rule: Never allow sales exceeding available stock
            if (totalRequested > warehouseStock)
            {
                ShowAlert(string.Format("Insufficient Stock! Warehouse only has {0} unit(s) of '{1}', but total requested in invoice is {2}.", warehouseStock, productName, totalRequested), "danger");
                return;
            }

            // Add or Update in Cart
            bool found = false;
            foreach (DataRow r in cart.Rows)
            {
                if (Convert.ToInt32(r["ProductID"]) == productId)
                {
                    r["Quantity"] = totalRequested;
                    r["SellingPrice"] = unitPrice;
                    r["Subtotal"] = totalRequested * unitPrice;
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                DataRow newRow = cart.NewRow();
                newRow["ProductID"] = productId;
                newRow["ProductName"] = productName;
                newRow["Quantity"] = requestedQty;
                newRow["SellingPrice"] = unitPrice;
                newRow["Subtotal"] = requestedQty * unitPrice;
                cart.Rows.Add(newRow);
            }

            SalesCart = cart;
            BindSalesCartGrid();

            // Reset Item inputs
            ddlProduct.SelectedIndex = 0;
            txtQuantity.Text = "1";
            txtSellingPrice.Text = string.Empty;
            lblStockStatusBadge.Visible = false;
        }

        protected void gvSaleItems_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "RemoveItem")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                DataTable cart = SalesCart;
                if (index >= 0 && index < cart.Rows.Count)
                {
                    cart.Rows.RemoveAt(index);
                    SalesCart = cart;
                    BindSalesCartGrid();
                }
            }
        }

        protected void BtnClearAllSaleItems_Click(object sender, EventArgs e)
        {
            DataTable cart = SalesCart;
            cart.Rows.Clear();
            SalesCart = cart;
            BindSalesCartGrid();
        }

        private void BindSalesCartGrid()
        {
            DataTable cart = SalesCart;
            gvSaleItems.DataSource = cart;
            gvSaleItems.DataBind();

            int lineItems = cart.Rows.Count;
            int totalUnits = 0;
            decimal grandTotal = 0;

            foreach (DataRow row in cart.Rows)
            {
                totalUnits += Convert.ToInt32(row["Quantity"]);
                grandTotal += Convert.ToDecimal(row["Subtotal"]);
            }

            lblTotalSaleItems.Text = lineItems.ToString();
            lblTotalUnitsSold.Text = totalUnits.ToString();
            lblGrandBillTotal.Text = string.Format("&#8377;{0:N2}", grandTotal);
        }

        protected void BtnCompleteSale_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            DataTable cart = SalesCart;
            if (cart.Rows.Count == 0)
            {
                ShowAlert("Please add at least one product item to the invoice before checkout.", "danger");
                return;
            }

            string customerName = txtCustomerName.Text.Trim();
            string customerContact = txtCustomerContact.Text.Trim();

            DateTime saleDate;
            if (!DateTime.TryParse(txtSaleDate.Text.Trim(), out saleDate))
            {
                saleDate = DateTime.Now;
            }

            decimal grandTotal = 0;
            foreach (DataRow row in cart.Rows)
            {
                grandTotal += Convert.ToDecimal(row["Subtotal"]);
            }

            // ATOMIC DATABASE OPERATION: SQL TRANSACTION FOR SALES & STOCK DEDUCTION
            using (SqlConnection con = DBConnection.GetConnection())
            {
                con.Open();
                using (SqlTransaction trans = con.BeginTransaction())
                {
                    try
                    {
                        // 1. Strict Stock Re-verification inside transaction lock
                        foreach (DataRow row in cart.Rows)
                        {
                            int prodId = Convert.ToInt32(row["ProductID"]);
                            int qty = Convert.ToInt32(row["Quantity"]);

                            string chkQuery = "SELECT Quantity, ProductName FROM dbo.Products WITH (UPDLOCK) WHERE ProductID = @ProductID";
                            using (SqlCommand cmdChk = new SqlCommand(chkQuery, con, trans))
                            {
                                cmdChk.Parameters.Add("@ProductID", SqlDbType.Int).Value = prodId;
                                using (SqlDataReader rdr = cmdChk.ExecuteReader())
                                {
                                    if (rdr.Read())
                                    {
                                        int available = Convert.ToInt32(rdr["Quantity"]);
                                        string pName = rdr["ProductName"].ToString();
                                        if (qty > available)
                                        {
                                            throw new InvalidOperationException(string.Format("Transaction aborted: Stock for '{0}' has changed. Available: {1}, Requested: {2}.", pName, available, qty));
                                        }
                                    }
                                    else
                                    {
                                        throw new InvalidOperationException("Product record not found in database.");
                                    }
                                }
                            }
                        }

                        // 2. Insert Master Sales Record
                        string saleQuery = @"
                            INSERT INTO dbo.Sales (CustomerName, CustomerContact, SaleDate, TotalAmount)
                            VALUES (@CustomerName, @CustomerContact, @SaleDate, @TotalAmount);
                            SELECT SCOPE_IDENTITY();";

                        int newSaleId;
                        using (SqlCommand cmdSale = new SqlCommand(saleQuery, con, trans))
                        {
                            cmdSale.Parameters.Add("@CustomerName", SqlDbType.NVarChar, 100).Value = customerName;
                            cmdSale.Parameters.Add("@CustomerContact", SqlDbType.NVarChar, 20).Value = string.IsNullOrEmpty(customerContact) ? (object)DBNull.Value : customerContact;
                            cmdSale.Parameters.Add("@SaleDate", SqlDbType.DateTime).Value = saleDate;
                            cmdSale.Parameters.Add("@TotalAmount", SqlDbType.Decimal).Value = grandTotal;

                            newSaleId = Convert.ToInt32(cmdSale.ExecuteScalar());
                        }

                        // 3. Insert Sale Line Items and Atomically Deduct Stock
                        string itemQuery = @"
                            INSERT INTO dbo.SaleItems (SaleID, ProductID, Quantity, SellingPrice, Subtotal)
                            VALUES (@SaleID, @ProductID, @Quantity, @SellingPrice, @Subtotal);";

                        string deductStockQuery = @"
                            UPDATE dbo.Products
                            SET Quantity = Quantity - @Quantity
                            WHERE ProductID = @ProductID AND Quantity >= @Quantity;";

                        foreach (DataRow row in cart.Rows)
                        {
                            int prodId = Convert.ToInt32(row["ProductID"]);
                            int qty = Convert.ToInt32(row["Quantity"]);
                            decimal price = Convert.ToDecimal(row["SellingPrice"]);
                            decimal subtotal = Convert.ToDecimal(row["Subtotal"]);

                            // Insert Sale Item
                            using (SqlCommand cmdItem = new SqlCommand(itemQuery, con, trans))
                            {
                                cmdItem.Parameters.Add("@SaleID", SqlDbType.Int).Value = newSaleId;
                                cmdItem.Parameters.Add("@ProductID", SqlDbType.Int).Value = prodId;
                                cmdItem.Parameters.Add("@Quantity", SqlDbType.Int).Value = qty;
                                cmdItem.Parameters.Add("@SellingPrice", SqlDbType.Decimal).Value = price;
                                cmdItem.Parameters.Add("@Subtotal", SqlDbType.Decimal).Value = subtotal;

                                cmdItem.ExecuteNonQuery();
                            }

                            // Decrement Stock
                            using (SqlCommand cmdDeduct = new SqlCommand(deductStockQuery, con, trans))
                            {
                                cmdDeduct.Parameters.Add("@Quantity", SqlDbType.Int).Value = qty;
                                cmdDeduct.Parameters.Add("@ProductID", SqlDbType.Int).Value = prodId;

                                int rows = cmdDeduct.ExecuteNonQuery();
                                if (rows == 0)
                                {
                                    throw new InvalidOperationException("Failed to deduct stock. Available stock was insufficient.");
                                }
                            }
                        }

                        // 4. Commit Transaction
                        trans.Commit();

                        // In-App Notification for new Sale & Stock Alerts
                        try
                        {
                            NotificationService.AddNotification(
                                "New Sale Completed",
                                string.Format("Invoice #{0} for {1} completed. Total: \u20B9{2:N2}.", newSaleId, customerName, grandTotal),
                                "Sale",
                                string.Format("~/Sales/SalesReport.aspx?saleid={0}", newSaleId)
                            );

                            foreach (DataRow row in cart.Rows)
                            {
                                int prodId = Convert.ToInt32(row["ProductID"]);
                                string pName = row["ProductName"].ToString();
                                DataTable dtBal = DBConnection.ExecuteDataTable("SELECT Quantity, MinimumStock FROM dbo.Products WHERE ProductID = " + prodId);
                                if (dtBal != null && dtBal.Rows.Count > 0)
                                {
                                    int newQty = Convert.ToInt32(dtBal.Rows[0]["Quantity"]);
                                    int minStock = Convert.ToInt32(dtBal.Rows[0]["MinimumStock"]);
                                    if (newQty == 0)
                                    {
                                        NotificationService.AddNotification(
                                            "Critical Out of Stock Alert",
                                            string.Format("Product '{0}' is now OUT OF STOCK (0 units remaining).", pName),
                                            "OutOfStock",
                                            "~/Reports/LowStock.aspx"
                                        );
                                    }
                                    else if (newQty <= minStock)
                                    {
                                        NotificationService.AddNotification(
                                            "Low Stock Warning",
                                            string.Format("Product '{0}' has reached LOW STOCK level ({1} units remaining, Min: {2}).", pName, newQty, minStock),
                                            "LowStock",
                                            "~/Reports/LowStock.aspx"
                                        );
                                    }
                                }
                            }
                        }
                        catch { }

                        // Clear Cart
                        cart.Rows.Clear();
                        SalesCart = cart;

                        // Redirect to Sales Report with Invoice display
                        Response.Redirect(string.Format("~/Sales/SalesReport.aspx?msg=completed&saleid={0}", newSaleId), false);
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        ShowAlert("Sale transaction aborted: " + ex.Message + " (All stock and database records preserved).", "danger");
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

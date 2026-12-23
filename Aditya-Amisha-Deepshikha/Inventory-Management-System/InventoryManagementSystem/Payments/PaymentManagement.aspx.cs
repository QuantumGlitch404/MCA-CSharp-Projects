using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InventoryManagementSystem.Payments
{
    public partial class PaymentManagement : Page
    {
        public string RazorpayKeyId
        {
            get { return RazorpayService.GetKeyId(); }
        }

        public bool IsRealRazorpayConfigured
        {
            get { return RazorpayService.IsRealKeyConfigured(); }
        }

        public string MerchantUpiId
        {
            get { return ConfigurationManager.AppSettings["MerchantUpiId"] ?? "your-upi-id@bank"; }
        }

        public string MerchantUpiName
        {
            get { return ConfigurationManager.AppSettings["MerchantUpiName"] ?? "YOUR MERCHANT NAME"; }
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
                LoadPayments();
                LoadPaymentStats();
                PopulateSalesDropdown();
            }
        }

        private void PopulateSalesDropdown()
        {
            try
            {
                string query = "SELECT TOP 25 SaleID, CustomerName, ISNULL(CustomerContact, '') AS CustomerContact, TotalAmount FROM dbo.Sales ORDER BY SaleDate DESC";
                DataTable dt = DBConnection.ExecuteDataTable(query);

                ddlLinkSale.Items.Clear();
                ddlLinkSale.Items.Add(new ListItem("-- Manual Payment (Not linked to an invoice) --", ""));

                if (dt != null)
                {
                    foreach (DataRow r in dt.Rows)
                    {
                        int saleId = Convert.ToInt32(r["SaleID"]);
                        string cust = r["CustomerName"].ToString();
                        string contact = r["CustomerContact"].ToString();
                        decimal amt = Convert.ToDecimal(r["TotalAmount"]);
                        string label = string.Format("INV-{0:D4} - {1} (\u20B9{2:N2})", saleId, cust, amt);
                        string val = string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2}|{3:0.00}", saleId, cust.Replace("|", ""), contact.Replace("|", ""), amt);
                        ddlLinkSale.Items.Add(new ListItem(label, val));
                    }
                }
            }
            catch
            {
                // Optional helper dropdown
            }
        }

        private void LoadPaymentStats()
        {
            try
            {
                string query = @"
                    SELECT 
                        ISNULL(SUM(CASE WHEN PaymentStatus = 'Success' THEN Amount ELSE 0 END), 0.00) AS TotalSettled,
                        COUNT(PaymentID) AS TotalCount,
                        COUNT(CASE WHEN PaymentStatus = 'Success' THEN 1 END) AS SuccessCount
                    FROM dbo.Payments;";

                DataTable dt = DBConnection.ExecuteDataTable(query);
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    decimal settled = Convert.ToDecimal(row["TotalSettled"]);
                    int total = Convert.ToInt32(row["TotalCount"]);
                    int success = Convert.ToInt32(row["SuccessCount"]);

                    lblTotalSettled.Text = string.Format("&#8377;{0:N2}", settled);
                    lblTotalCount.Text = total.ToString();

                    if (total > 0)
                    {
                        double rate = ((double)success / total) * 100.0;
                        lblSuccessRate.Text = rate.ToString("F1") + "%";
                    }
                    else
                    {
                        lblSuccessRate.Text = "100%";
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading payment statistics: " + ex.Message, "danger");
            }
        }

        private void LoadPayments()
        {
            try
            {
                string search = txtSearch.Text.Trim();
                string status = ddlStatusFilter.SelectedValue;
                string method = ddlMethodFilter.SelectedValue;

                string query = @"
                    SELECT PaymentID, ReceiptNumber, OrderId, TransactionId, CustomerName, CustomerContact, Amount, PaymentMethod, PaymentStatus, PaymentDate
                    FROM dbo.Payments
                    WHERE (@Search = '' OR ReceiptNumber LIKE '%' + @Search + '%' OR CustomerName LIKE '%' + @Search + '%' OR TransactionId LIKE '%' + @Search + '%')
                      AND (@Status = 'All' OR PaymentStatus = @Status)
                      AND (@Method = 'All' OR PaymentMethod LIKE '%' + @Method + '%')
                    ORDER BY PaymentDate DESC;";

                SqlParameter[] p = new SqlParameter[]
                {
                    new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = search },
                    new SqlParameter("@Status", SqlDbType.NVarChar, 30) { Value = status },
                    new SqlParameter("@Method", SqlDbType.NVarChar, 50) { Value = method }
                };

                DataTable dt = DBConnection.ExecuteDataTable(query, p);
                gvPayments.DataSource = dt;
                gvPayments.DataBind();
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading payments: " + ex.Message, "danger");
            }
        }

        protected void BtnSearch_Click(object sender, EventArgs e)
        {
            LoadPayments();
        }

        protected void FilterChanged(object sender, EventArgs e)
        {
            LoadPayments();
        }

        protected void BtnProcessVerifiedPayment_Click(object sender, EventArgs e)
        {
            string orderId = hfRazorpayOrderId.Value.Trim();
            string paymentId = hfRazorpayPaymentId.Value.Trim();
            string signature = hfRazorpaySignature.Value.Trim();
            string outcome = string.Equals(hfPaymentOutcome.Value, "Failed", StringComparison.OrdinalIgnoreCase) ? "Failed" : "Success";

            string customerName = modalCustomerName.Text.Trim();
            string customerEmail = modalCustomerEmail.Text.Trim();
            string customerContact = modalCustomerContact.Text.Trim();
            string method = !string.IsNullOrWhiteSpace(hfSelectedMethod.Value) ? hfSelectedMethod.Value.Trim() : modalPaymentMethod.SelectedValue;
            string notes = modalNotes.Text.Trim();

            int? linkedSaleId = null;
            if (!string.IsNullOrEmpty(ddlLinkSale.SelectedValue))
            {
                string[] parts = ddlLinkSale.SelectedValue.Split('|');
                int parsedSaleId;
                if (parts.Length > 0 && int.TryParse(parts[0], out parsedSaleId))
                {
                    linkedSaleId = parsedSaleId;
                }
            }

            string cleanAmt = modalAmount.Text.Replace(",", "").Trim();
            decimal amount;
            if (!decimal.TryParse(cleanAmt, NumberStyles.Any, CultureInfo.InvariantCulture, out amount) || amount <= 0)
            {
                ShowAlert("Invalid payment amount entered.", "danger");
                return;
            }

            // CRITICAL SERVER-SIDE VERIFICATION FOR SUCCESSFUL PAYMENTS
            bool isDirectUpi = method.StartsWith("Direct UPI", StringComparison.OrdinalIgnoreCase);
            if (outcome == "Success")
            {
                if (isDirectUpi)
                {
                    if (string.IsNullOrWhiteSpace(paymentId) || paymentId.Length < 6)
                    {
                        ShowAlert("Please enter a valid UPI Transaction / UTR Reference Number (at least 6 characters) after confirming receipt in your bank/Navi app.", "warning");
                        return;
                    }
                    signature = "DIRECT_UPI_UTR_" + paymentId;
                }
                else
                {
                    bool isSignatureValid = RazorpayService.VerifySignature(orderId, paymentId, signature);
                    if (!isSignatureValid)
                    {
                        ShowAlert("Payment signature verification failed on server! Transaction rejected to prevent tampering.", "danger");
                        return;
                    }
                }
            }

            // Record payment in SQL Server
            string receiptNumber;
            string error;
            bool recorded = RazorpayService.RecordPayment(
                orderId,
                paymentId,
                customerName,
                customerEmail,
                customerContact,
                amount,
                method,
                outcome,
                notes,
                linkedSaleId,
                signature,
                out receiptNumber,
                out error
            );

            if (recorded)
            {
                // Fetch generated PaymentID for instant View Receipt link
                object newIdObj = DBConnection.ExecuteScalar(
                    "SELECT TOP 1 PaymentID FROM dbo.Payments WHERE ReceiptNumber = @Rec",
                    new SqlParameter[] { new SqlParameter("@Rec", SqlDbType.NVarChar, 50) { Value = receiptNumber } }
                );
                int newPaymentId = newIdObj != null && newIdObj != DBNull.Value ? Convert.ToInt32(newIdObj) : 0;

                // Reset form fields
                ddlLinkSale.SelectedIndex = 0;
                modalCustomerName.Text = string.Empty;
                modalCustomerEmail.Text = string.Empty;
                modalCustomerContact.Text = string.Empty;
                modalAmount.Text = string.Empty;
                modalNotes.Text = string.Empty;
                hfRazorpayOrderId.Value = string.Empty;
                hfRazorpayPaymentId.Value = string.Empty;
                hfRazorpaySignature.Value = string.Empty;

                if (outcome == "Success")
                {
                    string receiptLink = newPaymentId > 0
                        ? string.Format(" <a href='{0}' class='alert-link ms-2'><i class='bi bi-receipt'></i> View / Download Receipt</a>", ResolveUrl("~/Payments/ViewReceipt.aspx?id=" + newPaymentId))
                        : "";
                    ShowAlert(string.Format("Payment of <strong>\u20B9{0:N2}</strong> verified and recorded via <strong>{1}</strong>! Receipt: <strong>{2}</strong>.{3}", amount, Server.HtmlEncode(method), Server.HtmlEncode(receiptNumber), receiptLink), "success");
                }
                else
                {
                    ShowAlert(string.Format("Simulated payment failure recorded for <strong>{0}</strong> (\u20B9{1:N2}, Ref: {2}). Failure notification dispatched.", Server.HtmlEncode(customerName), amount, Server.HtmlEncode(receiptNumber)), "warning");
                }

                LoadPayments();
                LoadPaymentStats();
            }
            else
            {
                ShowAlert("Failed to complete payment transaction: " + error, "danger");
            }
        }

        private void ShowAlert(string message, string alertType)
        {
            pnlAlert.Visible = true;
            pnlAlert.CssClass = string.Format("alert alert-{0} alert-dismissible fade show", alertType);
            litAlertMessage.Text = message;
        }
    }
}

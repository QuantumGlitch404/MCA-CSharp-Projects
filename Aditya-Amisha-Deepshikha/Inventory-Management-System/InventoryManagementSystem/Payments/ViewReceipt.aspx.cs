using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace InventoryManagementSystem.Payments
{
    public partial class ViewReceipt : Page
    {
        public string ReceiptNumberClean = "REC";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] == null || Session["UserID"] == null)
            {
                Response.Redirect("~/Login.aspx?msg=unauthorized");
                return;
            }

            if (!IsPostBack)
            {
                int paymentId;
                if (int.TryParse(Request.QueryString["id"], out paymentId))
                {
                    LoadReceiptDetails(paymentId);
                }
                else
                {
                    ShowError("Invalid Receipt / Payment ID provided.");
                }
            }
        }

        private void LoadReceiptDetails(int paymentId)
        {
            try
            {
                string query = @"
                    SELECT PaymentID, ReceiptNumber, OrderId, TransactionId, CustomerName, CustomerEmail, 
                           CustomerContact, Amount, PaymentMethod, PaymentStatus, Notes, SaleID, PaymentDate
                    FROM dbo.Payments
                    WHERE PaymentID = @PaymentID";

                SqlParameter[] p = new SqlParameter[] { new SqlParameter("@PaymentID", SqlDbType.Int) { Value = paymentId } };
                DataTable dt = DBConnection.ExecuteDataTable(query, p);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    string receiptNum = row["ReceiptNumber"].ToString();
                    ReceiptNumberClean = receiptNum.Replace("-", "_");
                    litReceiptNumber.Text = receiptNum;

                    litCustomerName.Text = Server.HtmlEncode(row["CustomerName"].ToString());
                    litCustomerEmail.Text = row["CustomerEmail"] != DBNull.Value ? Server.HtmlEncode(row["CustomerEmail"].ToString()) : "N/A";
                    litCustomerContact.Text = row["CustomerContact"] != DBNull.Value ? Server.HtmlEncode(row["CustomerContact"].ToString()) : "N/A";

                    DateTime payDate = Convert.ToDateTime(row["PaymentDate"]);
                    litPaymentDate.Text = payDate.ToString("dd MMM yyyy, hh:mm tt");

                    litTransactionId.Text = row["TransactionId"].ToString();
                    litOrderId.Text = row["OrderId"] != DBNull.Value ? row["OrderId"].ToString() : "N/A";
                    litPaymentMethod.Text = row["PaymentMethod"].ToString();

                    decimal amount = Convert.ToDecimal(row["Amount"]);
                    litAmount.Text = string.Format("&#8377;{0:N2}", amount);
                    litGrandTotal.Text = string.Format("&#8377;{0:N2}", amount);
                    litAmountInWords.Text = ConvertAmountToWords(amount);

                    string notes = row["Notes"] != DBNull.Value ? row["Notes"].ToString() : "Payment cleared through verified payment channel.";
                    litNotes.Text = Server.HtmlEncode(notes);

                    string status = row["PaymentStatus"].ToString();
                    if (status.Equals("Success", StringComparison.OrdinalIgnoreCase))
                    {
                        pnlPaidStamp.Visible = true;
                        pnlFailedStamp.Visible = false;
                        lblStatusBadge.Text = "PAID (Success)";
                        lblStatusBadge.CssClass = "badge bg-success";
                    }
                    else
                    {
                        pnlPaidStamp.Visible = false;
                        pnlFailedStamp.Visible = true;
                        lblStatusBadge.Text = "FAILED";
                        lblStatusBadge.CssClass = "badge bg-danger";
                    }

                    if (row["SaleID"] != DBNull.Value)
                    {
                        litSaleRef.Text = "Invoice #" + row["SaleID"].ToString();
                    }
                    else
                    {
                        litSaleRef.Text = "General Settlement";
                    }
                }
                else
                {
                    ShowError("Payment record not found in system.");
                }
            }
            catch (Exception ex)
            {
                ShowError("Error retrieving payment receipt: " + ex.Message);
            }
        }

        private void ShowError(string msg)
        {
            pnlAlert.Visible = true;
            litAlertMessage.Text = msg;
        }

        private string ConvertAmountToWords(decimal amount)
        {
            long wholeAmount = (long)Math.Floor(amount);
            int paise = (int)Math.Round((amount - wholeAmount) * 100);

            string words = NumberToWords(wholeAmount) + " Rupees";
            if (paise > 0)
            {
                words += " and " + NumberToWords(paise) + " Paise";
            }
            return words + " Only";
        }

        private string NumberToWords(long number)
        {
            if (number == 0) return "Zero";
            if (number < 0) return "Minus " + NumberToWords(Math.Abs(number));

            string words = "";

            if ((number / 10000000) > 0)
            {
                words += NumberToWords(number / 10000000) + " Crore ";
                number %= 10000000;
            }

            if ((number / 100000) > 0)
            {
                words += NumberToWords(number / 100000) + " Lakh ";
                number %= 100000;
            }

            if ((number / 1000) > 0)
            {
                words += NumberToWords(number / 1000) + " Thousand ";
                number %= 1000;
            }

            if ((number / 100) > 0)
            {
                words += NumberToWords(number / 100) + " Hundred ";
                number %= 100;
            }

            if (number > 0)
            {
                string[] unitsMap = new[] { "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
                string[] tensMap = new[] { "Zero", "Ten", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

                if (number < 20)
                {
                    words += unitsMap[number];
                }
                else
                {
                    words += tensMap[number / 10];
                    if ((number % 10) > 0)
                        words += " " + unitsMap[number % 10];
                }
            }

            return words.Trim();
        }
    }
}

using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace InventoryManagementSystem.Suppliers
{
    public partial class AddSupplier : Page
    {
        private int editSupplierId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] == null || Session["UserID"] == null)
            {
                Response.Redirect("~/Login.aspx?msg=unauthorized");
                return;
            }

            if (!string.IsNullOrEmpty(Request.QueryString["id"]))
            {
                int.TryParse(Request.QueryString["id"], out editSupplierId);
            }

            if (!IsPostBack)
            {
                if (editSupplierId > 0)
                {
                    litFormTitle.Text = "Edit Supplier Details";
                    litBreadcrumbAction.Text = "Edit Supplier #" + editSupplierId;
                    btnSaveSupplier.Text = "Update Supplier";
                    LoadSupplierForEdit(editSupplierId);
                }
            }
        }

        private void LoadSupplierForEdit(int supplierId)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@SupplierID", SqlDbType.Int) { Value = supplierId }
                };

                DataTable dt = DBConnection.ExecuteDataTable("SELECT * FROM dbo.Suppliers WHERE SupplierID = @SupplierID", parameters);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtSupplierName.Text = row["SupplierName"].ToString();
                    txtContactNumber.Text = row["ContactNumber"].ToString();
                    txtEmail.Text = row["Email"].ToString();
                    txtAddress.Text = row["Address"].ToString();
                }
                else
                {
                    ShowAlert("Supplier record not found.", "warning");
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Failed to load supplier details: " + ex.Message, "danger");
            }
        }

        protected void BtnSaveSupplier_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string supplierName = txtSupplierName.Text.Trim();
            string contactNumber = txtContactNumber.Text.Trim();
            string email = txtEmail.Text.Trim();
            string address = txtAddress.Text.Trim();

            try
            {
                if (editSupplierId > 0)
                {
                    // Update Supplier
                    string updateQuery = @"
                        UPDATE dbo.Suppliers 
                        SET SupplierName = @SupplierName,
                            ContactNumber = @ContactNumber,
                            Email = @Email,
                            Address = @Address
                        WHERE SupplierID = @SupplierID";

                    SqlParameter[] updateParams = new SqlParameter[]
                    {
                        new SqlParameter("@SupplierID", SqlDbType.Int) { Value = editSupplierId },
                        new SqlParameter("@SupplierName", SqlDbType.NVarChar, 100) { Value = supplierName },
                        new SqlParameter("@ContactNumber", SqlDbType.NVarChar, 15) { Value = contactNumber },
                        new SqlParameter("@Email", SqlDbType.NVarChar, 100) { Value = email },
                        new SqlParameter("@Address", SqlDbType.NVarChar, 250) { Value = address }
                    };

                    DBConnection.ExecuteNonQuery(updateQuery, updateParams);
                    Response.Redirect("~/Suppliers/ViewSuppliers.aspx?msg=updated", false);
                }
                else
                {
                    // Insert Supplier
                    string insertQuery = @"
                        INSERT INTO dbo.Suppliers (SupplierName, ContactNumber, Email, Address)
                        VALUES (@SupplierName, @ContactNumber, @Email, @Address)";

                    SqlParameter[] insertParams = new SqlParameter[]
                    {
                        new SqlParameter("@SupplierName", SqlDbType.NVarChar, 100) { Value = supplierName },
                        new SqlParameter("@ContactNumber", SqlDbType.NVarChar, 15) { Value = contactNumber },
                        new SqlParameter("@Email", SqlDbType.NVarChar, 100) { Value = email },
                        new SqlParameter("@Address", SqlDbType.NVarChar, 250) { Value = address }
                    };

                    DBConnection.ExecuteNonQuery(insertQuery, insertParams);
                    Response.Redirect("~/Suppliers/ViewSuppliers.aspx?msg=added", false);
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error saving supplier: " + ex.Message, "danger");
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

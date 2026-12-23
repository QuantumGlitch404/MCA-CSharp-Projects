using System;
using System.Data.SqlClient;
using System.Configuration;

public partial class Register : System.Web.UI.Page
{
    protected void btnRegister_Click(object sender, EventArgs e)
    {
        string name = txtName.Text.Trim();
        string email = txtEmail.Text.Trim();
        string phone = txtPhone.Text.Trim();
        string password = txtPassword.Text;

        if (name == "" || email == "" ||
            phone == "" || password == "")
        {
            lblMessage.Text = "Please fill all fields.";
            return;
        }

        if (password.Length < 6)
        {
            lblMessage.Text =
                "Password must contain at least 6 characters.";
            return;
        }

        string passwordHash = Security.HashPassword(password);

        string cs = ConfigurationManager
            .ConnectionStrings["AppointmentDB"].ConnectionString;

        using (SqlConnection con = new SqlConnection(cs))
        {
            string query = @"INSERT INTO Users
                (FullName, Email, Phone, PasswordHash, Role)
                VALUES
                (@FullName, @Email, @Phone, @PasswordHash, 'User')";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@FullName", name);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Phone", phone);
                cmd.Parameters.AddWithValue(
                    "@PasswordHash", passwordHash);

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();

                    lblMessage.Text =
                        "Registration successful! Please login.";

                    txtName.Text = "";
                    txtEmail.Text = "";
                    txtPhone.Text = "";
                    txtPassword.Text = "";
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2601 || ex.Number == 2627)
                    {
                        lblMessage.Text =
                            "This email is already registered.";
                    }
                    else
                    {
                        lblMessage.Text =
                            "Registration failed. Please try again.";
                    }
                }
            }
        }
    }
}
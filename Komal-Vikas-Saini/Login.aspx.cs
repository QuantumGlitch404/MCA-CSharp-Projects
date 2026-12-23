using System;
using System.Data.SqlClient;
using System.Configuration;

public partial class Login : System.Web.UI.Page
{
    protected void btnLogin_Click(object sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim();
        string password = txtPassword.Text;

        if (email == "" || password == "")
        {
            lblMessage.Text = "Please enter email and password.";
            return;
        }

        string cs = ConfigurationManager
            .ConnectionStrings["AppointmentDB"].ConnectionString;

        using (SqlConnection con = new SqlConnection(cs))
        {
            string query = @"SELECT UserID, FullName, Email,
                             PasswordHash, Role
                             FROM Users WHERE Email = @Email";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Email", email);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        string storedHash = dr["PasswordHash"].ToString();

                        if (Security.VerifyPassword(password, storedHash))
                        {
                            Session["UserID"] = dr["UserID"];
                            Session["FullName"] = dr["FullName"].ToString();
                            Session["Email"] = dr["Email"].ToString();
                            Session["Role"] = dr["Role"].ToString();

                            string role = dr["Role"].ToString();

                            if (role.Equals("Admin",
                                StringComparison.OrdinalIgnoreCase))
                            {
                                Response.Redirect(
                                    "~/Admin/AdminDashboard.aspx");
                            }
                            else
                            {
                                Response.Redirect("~/UserDashboard.aspx");
                            }
                        }
                        else
                        {
                            lblMessage.Text =
                                "Invalid email or password.";
                        }
                    }
                    else
                    {
                        lblMessage.Text =
                            "Invalid email or password.";
                    }
                }
            }
        }
    }
}

<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Register.aspx.cs" Inherits="Register" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Student Signup | Campus Helpdesk</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link href="Styles/Site.css"
      rel="stylesheet"
      type="text/css" />
</head>

<body>
<form id="form1" runat="server">

    <div class="auth-page">

        <!-- Left Image Section -->
        <div class="auth-visual">

            <div class="brand">
                
                <span>Campus Helpdesk</span>
            </div>

            <div class="visual-content">
                <h1>Welcome to<br />
                    <span>Student Portal</span>
                </h1>

                <p>
                    Create your account and get started
                    with Campus Helpdesk.
                </p>
            </div>

            <div class="visual-footer">
                Your Campus. Your Services. Your Convenience.
            </div>

        </div>

        <!-- Right Registration Section -->
        <div class="auth-content">

            <div class="auth-card register-card">

                

                <h2>Student Signup</h2>
                <p class="form-subtitle">
                    Create your account to get started
                </p>

                <div class="field">
                    <label for="txtName">Full Name</label>
                    <asp:TextBox
                        ID="txtName"
                        runat="server"
                        CssClass="auth-input"
                        placeholder="Enter your full name">
                    </asp:TextBox>
                </div>

                <div class="field">
                    <label for="txtEmail">Email Address</label>
                    <asp:TextBox
                        ID="txtEmail"
                        runat="server"
                        TextMode="Email"
                        CssClass="auth-input"
                        placeholder="Enter your email">
                    </asp:TextBox>
                </div>

                <div class="field">
                    <label for="txtPhone">Phone Number</label>
                    <asp:TextBox
                        ID="txtPhone"
                        runat="server"
                        TextMode="Phone"
                        CssClass="auth-input"
                        placeholder="Enter your phone number">
                    </asp:TextBox>
                </div>

                <div class="field">
                    <label for="txtPassword">Password</label>
                    <asp:TextBox
                        ID="txtPassword"
                        runat="server"
                        TextMode="Password"
                        CssClass="auth-input"
                        placeholder="Minimum 6 characters">
                    </asp:TextBox>
                </div>

                <asp:Button
                    ID="btnRegister"
                    runat="server"
                    Text="Create Account "
                    CssClass="auth-button"
                    OnClick="btnRegister_Click" />

                <asp:Label
                    ID="lblMessage"
                    runat="server"
                    CssClass="auth-message">
                </asp:Label>

                <div class="form-divider">
                    <span>or</span>
                </div>

                <p class="account-link">
                    Already have an account?
                    <a href="Login.aspx">Login here</a>
                </p>

            </div>

        </div>

    </div>

</form>
</body>
</html>
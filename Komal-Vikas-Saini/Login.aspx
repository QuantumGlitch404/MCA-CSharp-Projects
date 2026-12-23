
<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport"
          content="width=device-width, initial-scale=1.0" />

    <title>Student Login | Campus Helpdesk</title>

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
                    Manage your appointments and access
                    campus services easily.
                </p>
            </div>

            <div class="visual-footer">
                Your Campus. Your Services. Your Convenience.
            </div>

        </div>

        <!-- Right Login Section -->
        <div class="auth-content">

            <div class="auth-card">

                

                <h2>Student Login</h2>
                <p class="form-subtitle">Sign in to continue</p>

                <div class="field">
                    <label for="txtEmail">Email Address</label>
                    <asp:TextBox
                        ID="txtEmail"
                        runat="server"
                        TextMode="Email"
                        CssClass="auth-input"
                        placeholder="Enter your email address">
                    </asp:TextBox>
                </div>

                <div class="field">
                    <label for="txtPassword">Password</label>
                    <asp:TextBox
                        ID="txtPassword"
                        runat="server"
                        TextMode="Password"
                        CssClass="auth-input"
                        placeholder="Enter your password">
                    </asp:TextBox>
                </div>

                <div class="form-options">
                    <label class="remember">
                        <input type="checkbox" />
                        Remember Me
                    </label>
                </div>

                <asp:Button
                    ID="btnLogin"
                    runat="server"
                    Text="Login "
                    CssClass="auth-button"
                    OnClick="btnLogin_Click" />

                <asp:Label
                    ID="lblMessage"
                    runat="server"
                    CssClass="auth-message">
                </asp:Label>

                <div class="form-divider">
                    <span>or</span>
                </div>

                <p class="account-link">
                    Don't have an account?
                    <a href="Register.aspx">Register here</a>
                </p>

            </div>

        </div>

    </div>

</form>
</body>
</html>

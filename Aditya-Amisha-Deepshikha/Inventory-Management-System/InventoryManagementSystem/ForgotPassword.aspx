<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ForgotPassword.aspx.cs" Inherits="InventoryManagementSystem.ForgotPassword" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Forgot Password - Inventory &amp; Stock Management System</title>

    <!-- Bootstrap 5 CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <!-- Bootstrap Icons -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <!-- Custom CSS -->
    <link href="~/Content/style.css" rel="stylesheet" />
</head>
<body class="login-page-body">
    <form id="form1" runat="server">
        <div class="container d-flex justify-content-center">
            <div class="login-card" style="max-width: 440px; width: 100%;">
                <div class="login-header mb-3">
                    <div class="icon-box">
                        <i class="bi bi-key-fill"></i>
                    </div>
                    <h3>Account Recovery</h3>
                    <p class="mb-0 text-muted small">Enter your registered username or email to reset your password.</p>
                </div>

                <!-- Alert Messages -->
                <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
                    <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
                    <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
                </asp:Panel>

                <!-- Identifier Field -->
                <div class="mb-3">
                    <label class="form-label" for="txtIdentifier">Username or Email</label>
                    <div class="input-group">
                        <span class="input-group-text bg-light text-muted border-end-0">
                            <i class="bi bi-person-circle"></i>
                        </span>
                        <asp:TextBox ID="txtIdentifier" runat="server" CssClass="form-control border-start-0" 
                            placeholder="Enter username or email address"></asp:TextBox>
                    </div>
                    <asp:RequiredFieldValidator ID="rfvIdentifier" runat="server" ControlToValidate="txtIdentifier"
                        ErrorMessage="Username or email is required." CssClass="text-danger val-error" 
                        Display="Dynamic" ValidationGroup="vgForgot"></asp:RequiredFieldValidator>
                </div>

                <!-- Submit Button -->
                <div class="d-grid mb-3">
                    <asp:Button ID="btnSendReset" runat="server" Text="Request Password Reset" 
                        CssClass="btn btn-primary py-2 fw-semibold" ValidationGroup="vgForgot" OnClick="BtnSendReset_Click" />
                </div>

                <!-- Demo Reset Action Box -->
                <asp:Panel ID="pnlResetAction" runat="server" Visible="false" CssClass="p-3 bg-light rounded-3 border small text-center mt-3">
                    <div class="fw-bold text-success mb-1"><i class="bi bi-check-circle-fill me-1"></i> Reset Request Authorized</div>
                    <p class="text-muted mb-2">A reset token has been issued for your account.</p>
                    <asp:HyperLink ID="lnkResetDirect" runat="server" CssClass="btn btn-sm btn-outline-success fw-semibold">
                        Proceed to Reset Password &rarr;
                    </asp:HyperLink>
                </asp:Panel>

                <!-- Back to Login -->
                <div class="text-center mt-3 pt-2 border-top small">
                    <a href="Login.aspx" class="text-primary fw-semibold text-decoration-none">
                        <i class="bi bi-arrow-left"></i> Return to Sign In
                    </a>
                </div>
            </div>
        </div>
    </form>

    <!-- Bootstrap 5 Bundle JS -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>

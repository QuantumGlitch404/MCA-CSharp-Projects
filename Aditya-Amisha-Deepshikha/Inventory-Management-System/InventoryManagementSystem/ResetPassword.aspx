<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ResetPassword.aspx.cs" Inherits="InventoryManagementSystem.ResetPassword" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Set New Password - Inventory &amp; Stock Management System</title>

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
                        <i class="bi bi-shield-lock"></i>
                    </div>
                    <h3>Set New Password</h3>
                    <p class="mb-0 text-muted small">Choose a secure new password for your account.</p>
                </div>

                <!-- Alert Messages -->
                <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
                    <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
                    <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
                </asp:Panel>

                <!-- Target Account Info -->
                <div class="mb-3 p-2 bg-light rounded text-center small text-muted">
                    Resetting password for: <strong class="text-dark"><asp:Literal ID="litUsername" runat="server"></asp:Literal></strong>
                </div>

                <!-- New Password Field -->
                <div class="mb-3">
                    <label class="form-label" for="txtNewPassword">New Password</label>
                    <div class="input-group">
                        <span class="input-group-text bg-light text-muted border-end-0">
                            <i class="bi bi-lock"></i>
                        </span>
                        <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control border-start-0" 
                            TextMode="Password" placeholder="Minimum 6 characters"></asp:TextBox>
                    </div>
                    <asp:RequiredFieldValidator ID="rfvNewPassword" runat="server" ControlToValidate="txtNewPassword"
                        ErrorMessage="New password is required." CssClass="text-danger val-error" 
                        Display="Dynamic" ValidationGroup="vgReset"></asp:RequiredFieldValidator>
                </div>

                <!-- Confirm New Password Field -->
                <div class="mb-4">
                    <label class="form-label" for="txtConfirmPassword">Confirm New Password</label>
                    <div class="input-group">
                        <span class="input-group-text bg-light text-muted border-end-0">
                            <i class="bi bi-shield-check"></i>
                        </span>
                        <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control border-start-0" 
                            TextMode="Password" placeholder="Repeat new password"></asp:TextBox>
                    </div>
                    <asp:RequiredFieldValidator ID="rfvConfirmPassword" runat="server" ControlToValidate="txtConfirmPassword"
                        ErrorMessage="Please confirm new password." CssClass="text-danger val-error" 
                        Display="Dynamic" ValidationGroup="vgReset"></asp:RequiredFieldValidator>
                    <asp:CompareValidator ID="cvPasswords" runat="server" ControlToValidate="txtConfirmPassword" ControlToCompare="txtNewPassword"
                        ErrorMessage="Passwords do not match." CssClass="text-danger val-error" 
                        Display="Dynamic" ValidationGroup="vgReset"></asp:CompareValidator>
                </div>

                <!-- Submit Button -->
                <div class="d-grid mb-3">
                    <asp:Button ID="btnSavePassword" runat="server" Text="Update Password" 
                        CssClass="btn btn-primary py-2 fw-semibold" ValidationGroup="vgReset" OnClick="BtnSavePassword_Click" />
                </div>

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

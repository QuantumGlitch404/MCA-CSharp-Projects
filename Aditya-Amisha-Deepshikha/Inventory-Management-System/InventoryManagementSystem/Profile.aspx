<%@ Page Title="My Profile" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="InventoryManagementSystem.Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .profile-img-preview {
            width: 110px;
            height: 110px;
            border-radius: 50%;
            object-fit: cover;
            border: 3px solid #e2e8f0;
            box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1);
        }
        .profile-avatar-placeholder {
            width: 110px;
            height: 110px;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            background-color: #e0f2fe;
            color: #0284c7;
            font-size: 3rem;
            border: 3px solid #e2e8f0;
            margin: 0 auto;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Header -->
    <div class="d-flex justify-content-between align-items-center mb-4">
        <div>
            <h3 class="fw-bold mb-1 text-dark">User Profile Management</h3>
            <p class="text-muted mb-0 small">Manage your account information, security credentials, and Two-Factor Authentication.</p>
        </div>
    </div>

    <!-- Alert Notifications -->
    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
        <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
    </asp:Panel>

    <div class="row g-4">
        <!-- Left Column: User Summary Card -->
        <div class="col-lg-4">
            <div class="card-custom text-center p-4">
                <div class="mb-3 position-relative d-inline-block">
                    <asp:Image ID="imgProfile" runat="server" CssClass="profile-img-preview" Visible="false" />
                    <asp:Panel ID="pnlAvatarPlaceholder" runat="server" CssClass="profile-avatar-placeholder">
                        <i class="bi bi-person-fill"></i>
                    </asp:Panel>
                </div>

                <h5 class="fw-bold mb-1 text-dark"><asp:Literal ID="litProfileFullName" runat="server">Administrator</asp:Literal></h5>
                <p class="text-muted small mb-2">@<asp:Literal ID="litProfileUsername" runat="server">admin</asp:Literal></p>
                <div class="mb-3">
                    <span class="badge bg-primary px-3 py-1 rounded-pill"><asp:Literal ID="litProfileRole" runat="server">Admin</asp:Literal></span>
                    <span class="badge bg-light text-dark border px-2 py-1 rounded-pill"><asp:Literal ID="litAuthProvider" runat="server">Local</asp:Literal></span>
                </div>

                <hr class="my-3 text-muted" />

                <div class="text-start small">
                    <div class="d-flex justify-content-between py-1 border-bottom">
                        <span class="text-muted"><i class="bi bi-calendar3 me-1"></i> Member Since:</span>
                        <strong class="text-dark"><asp:Literal ID="litCreatedDate" runat="server">-</asp:Literal></strong>
                    </div>
                    <div class="d-flex justify-content-between py-1 border-bottom">
                        <span class="text-muted"><i class="bi bi-clock-history me-1"></i> Last Sign In:</span>
                        <strong class="text-dark"><asp:Literal ID="litLastLogin" runat="server">-</asp:Literal></strong>
                    </div>
                    <div class="d-flex justify-content-between py-1 border-bottom">
                        <span class="text-muted"><i class="bi bi-geo-alt me-1"></i> Last Known IP:</span>
                        <strong class="text-dark"><asp:Literal ID="litLastIP" runat="server">-</asp:Literal></strong>
                    </div>
                    <div class="d-flex justify-content-between py-1">
                        <span class="text-muted"><i class="bi bi-shield-check me-1"></i> 2FA Protection:</span>
                        <strong class="text-dark"><asp:Literal ID="lit2FAStatusText" runat="server">Disabled</asp:Literal></strong>
                    </div>
                </div>

                <!-- Profile Photo Upload -->
                <div class="mt-4 pt-3 border-top text-start">
                    <label class="form-label small fw-semibold" for="fuProfileImage">Change Profile Photo</label>
                    <div class="input-group mb-2">
                        <asp:FileUpload ID="fuProfileImage" runat="server" CssClass="form-control form-control-sm" />
                    </div>
                    <div class="small text-muted mb-2" style="font-size: 0.72rem;">JPG, PNG, or WEBP (Max 2MB). Validated on server.</div>
                    <asp:Button ID="btnUploadPhoto" runat="server" Text="Upload Photo" CssClass="btn btn-outline-primary btn-sm w-100" OnClick="BtnUploadPhoto_Click" CausesValidation="false" />
                </div>
            </div>
        </div>

        <!-- Right Column: Edit Profile & Security Details -->
        <div class="col-lg-8">
            <!-- Edit Profile Details Card -->
            <div class="card-custom mb-4">
                <div class="card-header">
                    <h5><i class="bi bi-person-lines-fill text-primary"></i> Personal Details</h5>
                </div>
                <div class="card-body p-4">
                    <div class="row g-3">
                        <div class="col-md-6">
                            <label class="form-label" for="txtFullName">Full Name <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvFullName" runat="server" ControlToValidate="txtFullName"
                                ErrorMessage="Full name is required." CssClass="text-danger val-error" Display="Dynamic" ValidationGroup="vgProfile"></asp:RequiredFieldValidator>
                        </div>

                        <div class="col-md-6">
                            <label class="form-label" for="txtMobileNumber">Mobile Contact</label>
                            <asp:TextBox ID="txtMobileNumber" runat="server" CssClass="form-control" placeholder="10-digit mobile number"></asp:TextBox>
                        </div>

                        <div class="col-12">
                            <label class="form-label" for="txtEmail">Email Address <span class="text-danger">*</span></label>
                            <div class="input-group">
                                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email"></asp:TextBox>
                                <span class="input-group-text bg-light">
                                    <asp:Literal ID="litEmailVerifiedBadge" runat="server"><i class="bi bi-patch-check-fill text-success"></i></asp:Literal>
                                </span>
                            </div>
                            <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                                ErrorMessage="Email is required." CssClass="text-danger val-error" Display="Dynamic" ValidationGroup="vgProfile"></asp:RequiredFieldValidator>
                        </div>
                    </div>

                    <div class="mt-4 pt-2">
                        <asp:Button ID="btnSaveProfile" runat="server" Text="Save Profile Details" CssClass="btn btn-primary fw-semibold"
                            ValidationGroup="vgProfile" OnClick="BtnSaveProfile_Click" />
                    </div>
                </div>
            </div>

            <!-- Two-Factor Authentication (2FA) Card -->
            <div class="card-custom mb-4">
                <div class="card-header d-flex justify-content-between align-items-center">
                    <h5><i class="bi bi-shield-lock-fill text-warning"></i> Two-Factor Authentication (2FA)</h5>
                    <asp:Label ID="lbl2FABadge" runat="server" CssClass="badge bg-secondary">Disabled</asp:Label>
                </div>
                <div class="card-body p-4">
                    <p class="text-muted small">
                        Two-Factor Authentication adds an extra layer of security to your account. When enabled, signing in requires both your password and a cryptographically generated 6-digit one-time password (OTP) sent to your registered email address.
                    </p>
                    <div class="d-flex align-items-center gap-3 mt-3">
                        <asp:Button ID="btnToggle2FA" runat="server" Text="Enable 2FA" CssClass="btn btn-warning fw-semibold text-dark" OnClick="BtnToggle2FA_Click" CausesValidation="false" />
                        <span class="text-muted small">
                            Status: <strong class="text-dark"><asp:Literal ID="lit2FAExpl" runat="server">Currently not active.</asp:Literal></strong>
                        </span>
                    </div>
                </div>
            </div>

            <!-- Change Password Card -->
            <div class="card-custom">
                <div class="card-header">
                    <h5><i class="bi bi-key-fill text-danger"></i> Change Password</h5>
                </div>
                <div class="card-body p-4">
                    <div class="row g-3">
                        <div class="col-md-4">
                            <label class="form-label" for="txtCurrentPassword">Current Password <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtCurrentPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvCurrentPassword" runat="server" ControlToValidate="txtCurrentPassword"
                                ErrorMessage="Required." CssClass="text-danger val-error" Display="Dynamic" ValidationGroup="vgPassword"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-4">
                            <label class="form-label" for="txtNewPassword">New Password <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Min 6 chars"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvNewPassword" runat="server" ControlToValidate="txtNewPassword"
                                ErrorMessage="Required." CssClass="text-danger val-error" Display="Dynamic" ValidationGroup="vgPassword"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-4">
                            <label class="form-label" for="txtConfirmNewPassword">Confirm Password <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtConfirmNewPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvConfirmNewPassword" runat="server" ControlToValidate="txtConfirmNewPassword"
                                ErrorMessage="Required." CssClass="text-danger val-error" Display="Dynamic" ValidationGroup="vgPassword"></asp:RequiredFieldValidator>
                            <asp:CompareValidator ID="cvPasswords" runat="server" ControlToValidate="txtConfirmNewPassword" ControlToCompare="txtNewPassword"
                                ErrorMessage="Passwords do not match." CssClass="text-danger val-error" Display="Dynamic" ValidationGroup="vgPassword"></asp:CompareValidator>
                        </div>
                    </div>

                    <div class="mt-4 pt-2">
                        <asp:Button ID="btnUpdatePassword" runat="server" Text="Update Password" CssClass="btn btn-outline-danger fw-semibold"
                            ValidationGroup="vgPassword" OnClick="BtnUpdatePassword_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

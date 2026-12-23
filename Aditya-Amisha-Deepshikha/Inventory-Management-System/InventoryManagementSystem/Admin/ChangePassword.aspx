<%@ Page Title="Change Password" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ChangePassword.aspx.cs" Inherits="InventoryManagementSystem.Admin.ChangePassword" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row justify-content-center">
        <div class="col-lg-6 col-md-8">
            <div class="card-custom">
                <div class="card-header">
                    <h5><i class="bi bi-shield-lock-fill text-primary"></i> Change Admin Password</h5>
                </div>
                <div class="card-body">
                    <!-- Status Alert -->
                    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
                        <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
                        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
                    </asp:Panel>

                    <div class="mb-3">
                        <label class="form-label" for="txtCurrentPassword">Current Password</label>
                        <asp:TextBox ID="txtCurrentPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Enter current password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvCurrentPassword" runat="server" ControlToValidate="txtCurrentPassword"
                            ErrorMessage="Current password is required." CssClass="text-danger val-error" Display="Dynamic" ValidationGroup="vgPass"></asp:RequiredFieldValidator>
                    </div>

                    <div class="mb-3">
                        <label class="form-label" for="txtNewPassword">New Password</label>
                        <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Enter new password (min 6 characters)"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvNewPassword" runat="server" ControlToValidate="txtNewPassword"
                            ErrorMessage="New password is required." CssClass="text-danger val-error" Display="Dynamic" ValidationGroup="vgPass"></asp:RequiredFieldValidator>
                    </div>

                    <div class="mb-4">
                        <label class="form-label" for="txtConfirmPassword">Confirm New Password</label>
                        <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Re-enter new password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvConfirmPassword" runat="server" ControlToValidate="txtConfirmPassword"
                            ErrorMessage="Please confirm new password." CssClass="text-danger val-error" Display="Dynamic" ValidationGroup="vgPass"></asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="cvPasswordMatch" runat="server" ControlToValidate="txtConfirmPassword"
                            ControlToCompare="txtNewPassword" ErrorMessage="New password and confirm password do not match."
                            CssClass="text-danger val-error" Display="Dynamic" ValidationGroup="vgPass"></asp:CompareValidator>
                    </div>

                    <div class="d-flex gap-2">
                        <asp:Button ID="btnUpdatePassword" runat="server" Text="Update Password" 
                            CssClass="btn btn-primary" ValidationGroup="vgPass" OnClick="BtnUpdatePassword_Click" />
                        <a href='<%= ResolveUrl("~/Dashboard.aspx") %>' class="btn btn-outline-secondary">Cancel</a>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="FooterScripts" runat="server">
</asp:Content>

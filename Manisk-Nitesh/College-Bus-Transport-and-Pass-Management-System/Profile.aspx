<%@ Page Title="My Profile" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Profile.aspx.cs" Inherits="UserProfilePage" %>
<asp:Content ID="c" ContentPlaceHolderID="MainContent" runat="server">
<div class="page-lead"><div><div class="eyebrow">Account Settings</div><h1>My Profile</h1><p class="muted">Manage your account, authenticator, and optional API access.</p></div></div>
<div class="card"><div class="card-header"><h2>Account Details</h2></div><div class="form-grid">
<div><label>Username</label><asp:TextBox ID="txtUser" runat="server" CssClass="field" Enabled="false"/></div>
<div><label>Display Name</label><asp:TextBox ID="txtDisplay" runat="server" CssClass="field" MaxLength="100"/></div>
<div><label>Email</label><asp:TextBox ID="txtEmail" runat="server" CssClass="field" MaxLength="254" TextMode="Email"/></div>
</div><asp:Label ID="lblProfile" runat="server" EnableViewState="false"/><div class="form-actions"><asp:Button ID="btnProfile" runat="server" Text="Save Profile" CssClass="btn btn-primary" OnClick="btnProfile_Click"/></div></div>
<div class="card"><div class="card-header"><h2>Change Password</h2></div><div class="form-grid">
<div><label>Current Password</label><asp:TextBox ID="txtOld" runat="server" CssClass="field" TextMode="Password"/></div>
<div><label>New Password</label><asp:TextBox ID="txtNew" runat="server" CssClass="field" TextMode="Password"/></div>
</div><asp:Label ID="lblPassword" runat="server" EnableViewState="false"/><div class="form-actions"><asp:Button ID="btnPassword" runat="server" Text="Change Password" CssClass="btn" OnClick="btnPassword_Click"/></div></div>
<div class="card"><div class="card-header"><h2>Authenticator Two-Factor Authentication</h2></div><asp:Literal ID="lit2FA" runat="server"/>
<p class="page-note">To enable, enter the secret below in any TOTP authenticator app, then verify the current six-digit code. Keep your authenticator backed up.</p>
<div><asp:TextBox ID="txtTotpKey" runat="server" CssClass="field" ReadOnly="true" style="max-width:380px"/></div>
<div class="form-actions"><asp:Button ID="btnBegin2FA" runat="server" Text="Generate Setup Key" CssClass="btn" OnClick="btnBegin2FA_Click"/>
<asp:TextBox ID="txtTotpCode" runat="server" CssClass="field" MaxLength="6" style="max-width:160px" placeholder="6-digit code"/>
<asp:Button ID="btnEnable2FA" runat="server" Text="Enable 2FA" CssClass="btn btn-primary" OnClick="btnEnable2FA_Click"/>
<asp:Button ID="btnDisable2FA" runat="server" Text="Disable 2FA with Code" CssClass="btn" OnClick="btnDisable2FA_Click"/>
</div><asp:Label ID="lblTotp" runat="server" EnableViewState="false"/></div>
<div class="card"><div class="card-header"><h2>Read-Only API Token (JWT)</h2></div><p class="page-note">A 15-minute bearer token for <code>ApiStatus.ashx</code>. Configure CAMPUS_JWT_SECRET to enable it. Keep tokens private.</p>
<asp:Button ID="btnJwt" runat="server" Text="Generate Token" CssClass="btn" OnClick="btnJwt_Click"/>
<asp:TextBox ID="txtJwt" runat="server" TextMode="MultiLine" Rows="3" CssClass="field" ReadOnly="true" style="height:auto;margin-top:10px"/>
<asp:Label ID="lblJwt" runat="server" EnableViewState="false"/></div>
</asp:Content>

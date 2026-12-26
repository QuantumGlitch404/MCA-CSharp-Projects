<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Signup.aspx.cs" Inherits="Signup" %>
<!DOCTYPE html><html lang="en"><head runat="server"><meta charset="utf-8"/><meta name="viewport" content="width=device-width,initial-scale=1"/><title>Create Member Account | Campus Transit</title><link href="Content/site.css" rel="stylesheet"/></head>
<body class="login-body"><form id="form1" runat="server"><div class="login-card card" style="max-width:500px"><h1>Create Member Account</h1><p class="muted">Member accounts can manage their profile, support tickets and notifications. Administrative management requires an administrator account.</p>
<label>Username</label><asp:TextBox ID="txtUser" runat="server" CssClass="field" MaxLength="50" autocomplete="username"/>
<label>Full Name</label><asp:TextBox ID="txtName" runat="server" CssClass="field" MaxLength="100"/>
<label>Email</label><asp:TextBox ID="txtEmail" runat="server" CssClass="field" MaxLength="254" TextMode="Email"/>
<label>Password (10+ characters, letters and numbers)</label><asp:TextBox ID="txtPassword" runat="server" CssClass="field" TextMode="Password" autocomplete="new-password"/>
<asp:Label ID="lblMessage" runat="server" EnableViewState="false" />
<asp:Button ID="btnCreate" runat="server" Text="Create Account" CssClass="btn btn-primary full" OnClick="btnCreate_Click"/>
<p class="login-footnote"><a href="Login.aspx">Back to Sign In</a></p></div></form></body></html>

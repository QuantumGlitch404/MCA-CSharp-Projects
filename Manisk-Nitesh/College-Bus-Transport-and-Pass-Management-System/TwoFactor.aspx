<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TwoFactor.aspx.cs" Inherits="TwoFactor" %>
<!DOCTYPE html><html lang="en"><head runat="server"><meta charset="utf-8"/><meta name="viewport" content="width=device-width,initial-scale=1"/><title>Two-Factor Verification | Campus Transit</title><link href="Content/site.css" rel="stylesheet"/></head>
<body class="login-body"><form id="form1" runat="server"><div class="login-card card" style="max-width:480px"><h1>Two-Factor Verification</h1><p class="muted">Enter the six-digit code from your authenticator application to complete sign-in.</p>
<label>Authenticator Code</label><asp:TextBox ID="txtCode" runat="server" CssClass="field" MaxLength="6" autocomplete="one-time-code"/>
<asp:Label ID="lblMessage" runat="server" EnableViewState="false"/>
<asp:Button ID="btnVerify" runat="server" Text="Verify and Sign In" CssClass="btn btn-primary full" OnClick="btnVerify_Click"/>
<p class="login-footnote"><a href="Login.aspx">Return to Sign In</a></p></div></form></body></html>

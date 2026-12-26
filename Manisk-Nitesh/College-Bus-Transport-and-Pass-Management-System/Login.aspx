<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" %>
<!DOCTYPE html><html lang="en"><head runat="server"><meta charset="utf-8" /><meta name="viewport" content="width=device-width,initial-scale=1" /><title>Sign In | Campus Transit</title><link href="Content/site.css" rel="stylesheet" /></head>
<body class="login-body"><form id="form1" runat="server"><div class="login-wrap">
<div class="login-hero"><div class="brand-pill">CAMPUS TRANSIT / SECURE PORTAL</div><h1>Safer rides.<br /><span>Smarter campus.</span></h1><p>Manage college buses, routes, stops, student registrations, and transport passes from one dashboard.</p><div class="login-illustration"><img src="Content/bus-illustration.svg" alt="College transport bus" /><div class="illustration-caption">COLLEGE TRANSPORT MANAGEMENT</div></div></div>
<div class="login-card"><div class="logo-square">CT</div><h2>Welcome Back</h2><p class="muted">Sign in to your transport administration account.</p>
<label for="txtUsername">Username</label><asp:TextBox ID="txtUsername" runat="server" MaxLength="50" CssClass="field" autocomplete="username" />
<label for="txtPassword">Password</label><asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="field" autocomplete="current-password" />
<asp:Label ID="lblMessage" runat="server" EnableViewState="false" CssClass="feedback feedback-error" />
<asp:Button ID="btnLogin" runat="server" CssClass="btn btn-primary full" Text="Sign In" OnClick="btnLogin_Click" />
<p class="login-footnote"><a href="Signup.aspx">Create Member Account</a> &nbsp; | &nbsp; <a href="GoogleAuth.aspx">Sign In with Google (optional)</a></p><p class="login-footnote">Secure access to the campus transport administration portal.</p></div></div></form></body></html>
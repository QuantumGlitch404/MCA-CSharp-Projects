<%@ Page Title="AI Help Assistant" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="AiAssistant.aspx.cs" Inherits="AiAssistant" %>
<asp:Content ID="c" ContentPlaceHolderID="MainContent" runat="server">
<div class="page-lead"><div><div class="eyebrow">Help Center</div><h1>AI Help Assistant</h1><p class="muted">Ask about the campus transport system and its workflows.</p></div></div>
<div class="card"><div class="card-header"><h2>Ask a Question</h2><asp:Literal ID="litMode" runat="server"/></div>
<p class="page-note">Do not enter passwords, private student information, or payment details. The assistant cannot access or modify the database.</p>
<asp:TextBox ID="txtQuestion" runat="server" CssClass="field" MaxLength="600" TextMode="MultiLine" Rows="4" style="height:auto"/>
<div class="form-actions"><asp:Button ID="btnAsk" runat="server" CssClass="btn btn-primary" Text="Ask Assistant" OnClick="btnAsk_Click"/></div>
<asp:Label ID="lblAnswer" runat="server" EnableViewState="false"/></div></asp:Content>

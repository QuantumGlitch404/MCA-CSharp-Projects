<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ManageCategories.aspx.cs" Inherits="ManageCategories" %>
<!DOCTYPE html><html><head runat="server"><title>Manage Categories</title><link href="../Styles/Site.css" rel="stylesheet" /></head><body><form id="form1" runat="server">
<div class="nav"><a class="brand" href="AdminDashboard.aspx">Helpdesk Admin</a><a href="ManageAppointments.aspx">Appointments</a><a href="ManageCategories.aspx">Categories</a><a href="ManageSlots.aspx">Slots</a><a href="../Logout.aspx">Logout</a></div>
<div class="container"><div class="card"><h1>Manage Service Categories</h1>
<div class="field"><label>Category name</label><asp:TextBox ID="txtCategory" runat="server" /></div>
<div class="field"><label>Description</label><asp:TextBox ID="txtDescription" runat="server" /></div>
<asp:Button ID="btnAdd" runat="server" Text="Add Category" CssClass="btn" OnClick="btnAdd_Click" />
<asp:GridView ID="gvCategories" runat="server" CssClass="grid" AutoGenerateColumns="True" EmptyDataText="No categories found." />
<asp:Label ID="lblMessage" runat="server" CssClass="message" />
</div></div></form></body></html>

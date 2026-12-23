<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AdminDashboard.aspx.cs" Inherits="AdminDashboard" %>
<!DOCTYPE html><html><head runat="server"><title>Admin Dashboard</title><link href="../Styles/Site.css" rel="stylesheet" /></head><body><form id="form1" runat="server">
<div class="nav"><a class="brand" href="AdminDashboard.aspx">Helpdesk Admin</a><a href="ManageAppointments.aspx">Appointments</a><a href="ManageCategories.aspx">Categories</a><a href="ManageSlots.aspx">Slots</a><a href="../Logout.aspx">Logout</a></div>
<div class="container"><div class="card"><h1>Admin Dashboard</h1><div class="cards">
<div class="stat"><strong><asp:Literal ID="litTotal" runat="server" /></strong>Total requests</div>
<div class="stat"><strong><asp:Literal ID="litPending" runat="server" /></strong>Pending</div>
<div class="stat"><strong><asp:Literal ID="litApproved" runat="server" /></strong>Approved</div>
<div class="stat"><strong><asp:Literal ID="litRejected" runat="server" /></strong>Rejected</div>
</div><p>Use the menu to manage requests, service categories and appointment slots.</p></div></div></form></body></html>

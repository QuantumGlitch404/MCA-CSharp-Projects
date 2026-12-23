<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ManageSlots.aspx.cs" Inherits="ManageSlots" %>
<!DOCTYPE html><html><head runat="server"><title>Manage Slots</title><link href="../Styles/Site.css" rel="stylesheet" /></head><body><form id="form1" runat="server">
<div class="nav"><a class="brand" href="AdminDashboard.aspx">Helpdesk Admin</a><a href="ManageAppointments.aspx">Appointments</a><a href="ManageCategories.aspx">Categories</a><a href="ManageSlots.aspx">Slots</a><a href="../Logout.aspx">Logout</a></div>
<div class="container"><div class="card"><h1>Manage Appointment Slots</h1>
<div class="field"><label>Date</label><asp:TextBox ID="txtDate" runat="server" TextMode="Date" /></div>
<div class="field"><label>Start time</label><asp:TextBox ID="txtStart" runat="server" TextMode="Time" /></div>
<div class="field"><label>End time</label><asp:TextBox ID="txtEnd" runat="server" TextMode="Time" /></div>
<asp:Button ID="btnAdd" runat="server" Text="Add Slot" CssClass="btn" OnClick="btnAdd_Click" />
<asp:GridView ID="gvSlots" runat="server" CssClass="grid" AutoGenerateColumns="True" EmptyDataText="No slots found." />
<asp:Label ID="lblMessage" runat="server" CssClass="message" />
</div></div></form></body></html>

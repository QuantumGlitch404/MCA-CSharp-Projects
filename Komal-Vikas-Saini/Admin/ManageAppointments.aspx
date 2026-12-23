<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ManageAppointments.aspx.cs" Inherits="ManageAppointments" %>
<!DOCTYPE html><html><head runat="server"><title>Manage Appointments</title><link href="../Styles/Site.css" rel="stylesheet" /></head><body><form id="form1" runat="server">
<div class="nav"><a class="brand" href="AdminDashboard.aspx">Helpdesk Admin</a><a href="ManageAppointments.aspx">Appointments</a><a href="ManageCategories.aspx">Categories</a><a href="ManageSlots.aspx">Slots</a><a href="../Logout.aspx">Logout</a></div>
<div class="container"><div class="card"><h1>Manage Appointment Requests</h1>
<div class="field"><label>Filter by date</label><asp:TextBox ID="txtDate" runat="server" TextMode="Date" /></div>
<div class="field"><label>Filter by status</label><asp:DropDownList ID="ddlStatus" runat="server"><asp:ListItem Value="">All statuses</asp:ListItem><asp:ListItem>Pending</asp:ListItem><asp:ListItem>Approved</asp:ListItem><asp:ListItem>Rejected</asp:ListItem><asp:ListItem>Cancelled</asp:ListItem></asp:DropDownList></div>
<asp:Button ID="btnFilter" runat="server" Text="Apply Filter" CssClass="btn" OnClick="btnFilter_Click" />
<asp:GridView ID="gvRequests" runat="server" CssClass="grid" AutoGenerateColumns="False" DataKeyNames="AppointmentID" OnRowCommand="gvRequests_RowCommand" EmptyDataText="No requests found.">
<Columns>
<asp:BoundField DataField="AppointmentID" HeaderText="ID" /><asp:BoundField DataField="FullName" HeaderText="User" />
<asp:BoundField DataField="CategoryName" HeaderText="Service" /><asp:BoundField DataField="SlotDate" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
<asp:BoundField DataField="TimeRange" HeaderText="Time" /><asp:BoundField DataField="Description" HeaderText="Description" /><asp:BoundField DataField="Status" HeaderText="Status" />
<asp:ButtonField Text="Approve" CommandName="ApproveRequest" ButtonType="Button" /><asp:ButtonField Text="Reject" CommandName="RejectRequest" ButtonType="Button" />
</Columns></asp:GridView><asp:Label ID="lblMessage" runat="server" CssClass="message" />
</div></div></form></body></html>

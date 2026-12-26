<%@ Page Title="Transport Requests" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Requests.aspx.cs" Inherits="Requests" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<div class="page-lead"><div><div class="eyebrow">Module 05 / Requests</div><h1>Transport Requests</h1><p class="muted">Register requests, edit pending assignments, approve or reject, and remove records.</p></div></div>
<div class="card"><div class="card-header"><h2>Transport Request Details</h2><span class="chip">Student / Route / Stop</span></div>
<asp:HiddenField ID="hidId" runat="server" />
<div class="form-grid">
<div><label>Student</label><asp:DropDownList ID="ddlStudent" runat="server" CssClass="select" /></div>
<div><label>Route</label><asp:DropDownList ID="ddlRoute" runat="server" CssClass="select" AutoPostBack="true" OnSelectedIndexChanged="ddlRoute_SelectedIndexChanged" /></div>
<div><label>Pickup Stop</label><asp:DropDownList ID="ddlStop" runat="server" CssClass="select" /></div>
<div class="span3"><label>Notes (optional)</label><asp:TextBox ID="txtNotes" runat="server" CssClass="field" MaxLength="200" /></div>
</div>
<asp:Label ID="lblMessage" runat="server" EnableViewState="false" />
<div class="form-actions"><asp:Button ID="btnRequest" runat="server" Text="Add Request" CssClass="btn btn-primary" OnClick="btnRequest_Click" />
<asp:Button ID="btnUpdate" runat="server" Text="Update Request" CssClass="btn" OnClick="btnUpdate_Click" />
<asp:Button ID="btnClear" runat="server" Text="Clear Form" CssClass="btn" CausesValidation="false" OnClick="btnClear_Click" /></div>
<p class="page-note">Edit changes pending requests only. Approval/rejection is handled in the table. Deleting a request also removes its issued passes.</p></div>
<div class="card"><div class="card-header"><h2>Request Queue</h2></div>
<div class="toolbar"><asp:TextBox ID="txtSearch" runat="server" CssClass="field" placeholder="Search student, enrollment or route" />
<asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" OnClick="btnSearch_Click" /></div>
<div class="grid-wrap"><asp:GridView ID="gvRequests" runat="server" CssClass="data-grid" AutoGenerateColumns="false" GridLines="None" DataKeyNames="RequestId" OnSelectedIndexChanged="gvRequests_SelectedIndexChanged" OnRowCommand="gvRequests_RowCommand" EmptyDataText="No transport requests found."><Columns>
<asp:TemplateField HeaderText="Actions"><ItemTemplate>
<asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandName="Select" CausesValidation="false" CssClass="grid-action-edit" Visible='<%# Eval("Status").ToString() == "Pending" %>' />
<asp:LinkButton ID="lnkDelete" runat="server" Text="Delete" CommandName="DeleteRequest" CommandArgument='<%# Eval("RequestId") %>' CausesValidation="false" CssClass="grid-action-delete" OnClientClick="return confirm('Delete this request and all bus passes linked to it? This cannot be undone.');" />
<asp:LinkButton ID="lnkApprove" runat="server" Text="Approve" CommandName="ApproveRequest" CommandArgument='<%# Eval("RequestId") %>' CausesValidation="false" CssClass="grid-action-edit" Visible='<%# Eval("Status").ToString() == "Pending" %>' />
<asp:LinkButton ID="lnkReject" runat="server" Text="Reject" CommandName="RejectRequest" CommandArgument='<%# Eval("RequestId") %>' CausesValidation="false" CssClass="grid-action-edit" Visible='<%# Eval("Status").ToString() == "Pending" %>' />
</ItemTemplate></asp:TemplateField>
<asp:BoundField DataField="EnrollmentNo" HeaderText="Enrollment" />
<asp:BoundField DataField="FullName" HeaderText="Student" />
<asp:BoundField DataField="RouteName" HeaderText="Route" />
<asp:BoundField DataField="StopName" HeaderText="Stop" />
<asp:TemplateField HeaderText="Status"><ItemTemplate><span class='status-tag status-<%# Eval("Status").ToString().ToLowerInvariant() %>'><%#: Eval("Status") %></span></ItemTemplate></asp:TemplateField>
<asp:BoundField DataField="RequestDate" HeaderText="Date" DataFormatString="{0:dd MMM yyyy}" />
</Columns></asp:GridView></div></div>
</asp:Content>

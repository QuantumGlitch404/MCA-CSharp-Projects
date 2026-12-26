<%@ Page Title="Help Tickets" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Tickets.aspx.cs" Inherits="Tickets" %>
<asp:Content ID="c" ContentPlaceHolderID="MainContent" runat="server">
<div class="page-lead"><div><div class="eyebrow">Support</div><h1>Help Tickets</h1><p class="muted">Submit and track transport-support requests.</p></div></div>
<div class="card"><div class="card-header"><h2>Create Ticket</h2></div>
<label>Subject</label><asp:TextBox ID="txtSubject" runat="server" CssClass="field" MaxLength="160"/>
<label>Describe the issue</label><asp:TextBox ID="txtDescription" runat="server" CssClass="field" TextMode="MultiLine" Rows="4" style="height:auto" MaxLength="1500"/>
<asp:Label ID="lblMessage" runat="server" EnableViewState="false"/><div class="form-actions"><asp:Button ID="btnCreate" runat="server" Text="Submit Ticket" CssClass="btn btn-primary" OnClick="btnCreate_Click"/></div></div>
<div class="card"><div class="card-header"><h2>Tickets</h2></div><div class="grid-wrap"><asp:GridView ID="gvTickets" runat="server" CssClass="data-grid" AutoGenerateColumns="false" GridLines="None" EmptyDataText="No tickets." OnRowCommand="gvTickets_RowCommand"><Columns>
<asp:TemplateField HeaderText="Ticket"><ItemTemplate><asp:LinkButton runat="server" Text='<%# "#"+Eval("TicketId") %>' CommandName="ViewTicket" CommandArgument='<%# Eval("TicketId") %>'/></ItemTemplate></asp:TemplateField>
<asp:BoundField DataField="Subject" HeaderText="Subject"/><asp:BoundField DataField="Username" HeaderText="Created By"/><asp:BoundField DataField="Status" HeaderText="Status"/><asp:BoundField DataField="CreatedAt" HeaderText="Created (UTC)" DataFormatString="{0:dd MMM yyyy}"/>
</Columns></asp:GridView></div></div>
<asp:Panel ID="pnlReply" runat="server" Visible="false" CssClass="card"><div class="card-header"><h2><asp:Literal ID="litTicketTitle" runat="server"/></h2></div>
<asp:HiddenField ID="hidTicket" runat="server"/>
<asp:GridView ID="gvReplies" runat="server" CssClass="data-grid" GridLines="None" AutoGenerateColumns="false" EmptyDataText="No replies yet."><Columns><asp:BoundField DataField="Username" HeaderText="Author"/><asp:BoundField DataField="Message" HeaderText="Reply"/><asp:BoundField DataField="CreatedAt" HeaderText="Time (UTC)" DataFormatString="{0:dd MMM HH:mm}"/></Columns></asp:GridView>
<label>Reply</label><asp:TextBox ID="txtReply" runat="server" CssClass="field" TextMode="MultiLine" Rows="3" MaxLength="1200" style="height:auto"/>
<asp:PlaceHolder ID="pnlAdminState" runat="server"><label>Status</label><asp:DropDownList ID="ddlStatus" runat="server" CssClass="select" style="max-width:220px"><asp:ListItem>Open</asp:ListItem><asp:ListItem>In Progress</asp:ListItem><asp:ListItem>Resolved</asp:ListItem><asp:ListItem>Closed</asp:ListItem></asp:DropDownList></asp:PlaceHolder>
<asp:Label ID="lblReply" runat="server" EnableViewState="false"/><div class="form-actions"><asp:Button ID="btnReply" runat="server" CssClass="btn btn-primary" Text="Save Reply / Status" OnClick="btnReply_Click"/></div></asp:Panel>
</asp:Content>

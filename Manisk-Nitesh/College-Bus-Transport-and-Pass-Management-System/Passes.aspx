<%@ Page Title="Bus Pass Issuance" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Passes.aspx.cs" Inherits="Passes" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<div class="page-lead"><div><div class="eyebrow">Module 06 / Passes</div><h1>Bus Pass Management</h1><p class="muted">Issue, update, print, and delete time-bound transport passes.</p></div></div>
<div class="notice">A pass requires an approved request and available bus seats. Updating dates checks overlapping passes and seat capacity again.</div>
<div class="card"><div class="card-header"><h2>Bus Pass Details</h2><span class="chip">Validity and Payment</span></div>
<asp:HiddenField ID="hidId" runat="server" />
<div class="form-grid">
<div class="span3"><label>Approved transport request (cannot change after issuing a pass)</label><asp:DropDownList ID="ddlRequest" runat="server" CssClass="select" /></div>
<div><label>Valid from</label><asp:TextBox ID="txtFrom" runat="server" CssClass="field" TextMode="Date" /></div>
<div><label>Valid until</label><asp:TextBox ID="txtTo" runat="server" CssClass="field" TextMode="Date" /></div>
<div><label>Fare / Amount (INR)</label><asp:TextBox ID="txtAmount" runat="server" CssClass="field" TextMode="Number" step="0.01" /></div>
<div><label>Payment status</label><asp:DropDownList ID="ddlPayment" runat="server" CssClass="select"><asp:ListItem Value="Pending">Pending</asp:ListItem><asp:ListItem Value="Paid">Paid</asp:ListItem></asp:DropDownList></div>
</div>
<asp:Label ID="lblMessage" runat="server" EnableViewState="false" />
<div class="form-actions"><asp:Button ID="btnIssue" runat="server" Text="Add Bus Pass" CssClass="btn btn-primary" OnClick="btnIssue_Click" />
<asp:Button ID="btnUpdate" runat="server" Text="Update Bus Pass" CssClass="btn" OnClick="btnUpdate_Click" />
<asp:Button ID="btnClear" runat="server" Text="Clear Form" CssClass="btn" CausesValidation="false" OnClick="btnClear_Click" /></div>
<p class="page-note">Use Edit to load a pass, then Update to save changes. Deleting a pass does not delete its transport request.</p></div>
<div class="card"><div class="card-header"><h2>Generated Passes</h2><span class="page-note">View, Edit, Delete, Print, or Mark Paid</span></div>
<div class="toolbar"><asp:TextBox ID="txtSearch" runat="server" CssClass="field" placeholder="Search pass, student or route" />
<asp:Button ID="btnSearch" runat="server" CssClass="btn" Text="Search" OnClick="btnSearch_Click" /></div>
<div class="grid-wrap"><asp:GridView ID="gvPasses" runat="server" CssClass="data-grid" GridLines="None" AutoGenerateColumns="false" DataKeyNames="PassId" OnSelectedIndexChanged="gvPasses_SelectedIndexChanged" OnRowCommand="gvPasses_RowCommand" EmptyDataText="No passes found."><Columns>
<asp:TemplateField HeaderText="Actions"><ItemTemplate>
<asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandName="Select" CausesValidation="false" CssClass="grid-action-edit" />
<asp:LinkButton ID="lnkDelete" runat="server" Text="Delete" CommandName="DeletePass" CommandArgument='<%# Eval("PassId") %>' CausesValidation="false" CssClass="grid-action-delete" OnClientClick="return confirm('Permanently delete this bus pass? This cannot be undone.');" />
<asp:HyperLink ID="lnkReceipt" runat="server" NavigateUrl='<%# "PaymentReceipt.aspx?id=" + Eval("PassId") %>' Text="Receipt" Target="_blank" Visible='<%# Eval("PaymentStatus").ToString() == "Paid" %>' />
<asp:HyperLink ID="lnkPrint" runat="server" NavigateUrl='<%# "PassPrint.aspx?id=" + Eval("PassId") %>' Text="Print" Target="_blank" />
<asp:LinkButton ID="lnkPaid" runat="server" CommandName="MarkPaid" CommandArgument='<%# Eval("PassId") %>' Visible='<%# Eval("PaymentStatus").ToString() == "Pending" %>' Text="Mark Paid" CausesValidation="false" CssClass="grid-action-edit" />
</ItemTemplate></asp:TemplateField>
<asp:BoundField DataField="PassNumber" HeaderText="Pass Number" />
<asp:BoundField DataField="FullName" HeaderText="Student" />
<asp:BoundField DataField="RouteName" HeaderText="Route" />
<asp:BoundField DataField="ValidFrom" HeaderText="From" DataFormatString="{0:dd MMM yyyy}" />
<asp:BoundField DataField="ValidTo" HeaderText="Until" DataFormatString="{0:dd MMM yyyy}" />
<asp:BoundField DataField="Amount" HeaderText="INR" DataFormatString="{0:N2}" />
<asp:TemplateField HeaderText="Payment"><ItemTemplate><span class='status-tag status-<%# Eval("PaymentStatus").ToString().ToLowerInvariant() %>'><%#: Eval("PaymentStatus") %></span></ItemTemplate></asp:TemplateField>
</Columns></asp:GridView></div></div>
</asp:Content>

<%@ Page Title="Fleet Management" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Buses.aspx.cs" Inherits="Buses" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<div class="page-lead"><div><div class="eyebrow">Module 01 / Buses</div><h1>Fleet Management</h1><p class="muted">Add, update, search, and view the college bus fleet.</p></div></div>

<div class="card"><div class="card-header"><h2>Bus Details</h2><span class="chip">Fleet registry</span></div><asp:HiddenField ID="hidId" runat="server" />
<div class="form-grid"><div><label>Bus number</label><asp:TextBox ID="txtNumber" runat="server" CssClass="field" MaxLength="20" /></div>
<div><label>Seating capacity (1-100)</label><asp:TextBox ID="txtCapacity" runat="server" CssClass="field" TextMode="Number" /></div>
<div><label>Driver name</label><asp:TextBox ID="txtDriver" runat="server" CssClass="field" MaxLength="100" /></div>
<div><label>Contact phone</label><asp:TextBox ID="txtPhone" runat="server" CssClass="field" MaxLength="20" /></div>
<div><label>Bus status</label><asp:DropDownList ID="ddlActive" runat="server" CssClass="select"><asp:ListItem Value="1">Active</asp:ListItem><asp:ListItem Value="0">Inactive</asp:ListItem></asp:DropDownList></div></div>
<asp:Label ID="lblMessage" runat="server" EnableViewState="false"/><div class="form-actions"><asp:Button ID="btnSave" runat="server" Text="Add Bus" CssClass="btn btn-primary" OnClick="btnSave_Click"/><asp:Button ID="btnUpdate" runat="server" Text="Update Bus" CssClass="btn" OnClick="btnUpdate_Click" /><asp:Button ID="btnClear" runat="server" Text="Clear Form" CssClass="btn btn-ghost" OnClick="btnClear_Click" CausesValidation="false"/></div></div>
<div class="card"><div class="card-header"><h2>Bus Directory</h2></div><div class="toolbar"><asp:TextBox ID="txtSearch" runat="server" CssClass="field" placeholder="Search bus or driver"/><asp:Button ID="btnSearch" runat="server" CssClass="btn" Text="Search" OnClick="btnSearch_Click"/></div><div class="grid-wrap">
<asp:GridView ID="gvBuses" runat="server" CssClass="data-grid" GridLines="None" AutoGenerateColumns="false" DataKeyNames="BusId" OnSelectedIndexChanged="gvBuses_SelectedIndexChanged" OnRowCommand="gvBuses_RowCommand" EmptyDataText="No bus records found."><Columns><asp:TemplateField HeaderText="Actions"><ItemTemplate>
<asp:LinkButton ID="lnkEdit" runat="server" CommandName="Select" Text="Edit" CausesValidation="false" CssClass="grid-action-edit" />
<asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRecord" CommandArgument='<%# Eval("BusId") %>' Text="Delete" CausesValidation="false" CssClass="grid-action-delete"
OnClientClick="return confirm('Permanently delete this bus? This cannot be undone.');" />
</ItemTemplate></asp:TemplateField><asp:BoundField DataField="BusNumber" HeaderText="Bus number"/><asp:BoundField DataField="Capacity" HeaderText="Capacity"/><asp:BoundField DataField="DriverName" HeaderText="Driver"/><asp:BoundField DataField="ContactPhone" HeaderText="Contact"/><asp:TemplateField HeaderText="Status"><ItemTemplate><span class='status-tag status-<%# Eval("Status").ToString().ToLowerInvariant() %>'><%#: Eval("Status") %></span></ItemTemplate></asp:TemplateField></Columns></asp:GridView>
</div></div>
</asp:Content>
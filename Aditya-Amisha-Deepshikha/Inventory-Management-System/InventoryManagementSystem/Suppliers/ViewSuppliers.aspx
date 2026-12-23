<%@ Page Title="Suppliers Directory" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ViewSuppliers.aspx.cs" Inherits="InventoryManagementSystem.Suppliers.ViewSuppliers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Page Header & Action -->
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-3 gap-2">
        <div>
            <h3 class="fw-bold mb-1 text-dark">Supplier Management</h3>
            <p class="text-muted mb-0 small">Registered vendors, contact details, and procurement purchase histories.</p>
        </div>
        <div>
            <a href='<%= ResolveUrl("~/Suppliers/AddSupplier.aspx") %>' class="btn btn-primary d-inline-flex align-items-center gap-2">
                <i class="bi bi-person-plus-fill"></i> Add New Supplier
            </a>
        </div>
    </div>

    <!-- Notification Alert -->
    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
        <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
    </asp:Panel>

    <!-- Search Toolbar -->
    <div class="card-custom mb-4">
        <div class="card-body p-3">
            <div class="row g-2 align-items-center">
                <div class="col-md-8">
                    <div class="input-group">
                        <span class="input-group-text bg-white text-muted border-end-0">
                            <i class="bi bi-search"></i>
                        </span>
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control border-start-0" 
                            placeholder="Search by supplier name, contact number, or email..."></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-4 d-flex gap-2">
                    <asp:Button ID="btnFilter" runat="server" Text="Search" CssClass="btn btn-primary w-100 fw-semibold" OnClick="BtnFilter_Click" />
                    <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-outline-secondary" OnClick="BtnReset_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- Purchase History Drawer / Section (Visible when supplier history is selected) -->
    <asp:Panel ID="pnlHistory" runat="server" Visible="false" CssClass="card-custom border-primary border-opacity-50 mb-4">
        <div class="card-header bg-primary bg-opacity-10 d-flex justify-content-between align-items-center">
            <h5 class="text-primary">
                <i class="bi bi-clock-history me-1"></i> Purchase Order History: 
                <asp:Literal ID="litHistorySupplierName" runat="server"></asp:Literal>
            </h5>
            <asp:LinkButton ID="btnCloseHistory" runat="server" CssClass="btn btn-sm btn-outline-primary" OnClick="BtnCloseHistory_Click">
                <i class="bi bi-x-lg"></i> Close History
            </asp:LinkButton>
        </div>
        <div class="card-body p-0">
            <div class="table-custom-wrapper">
                <asp:GridView ID="gvSupplierHistory" runat="server" AutoGenerateColumns="False" 
                    CssClass="table table-custom mb-0" EmptyDataText="No purchase transactions found for this supplier."
                    GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="PurchaseID" HeaderText="PO Number" />
                        <asp:BoundField DataField="PurchaseDate" HeaderText="Order Date" DataFormatString="{0:dd MMM yyyy hh:mm tt}" />
                        <asp:BoundField DataField="TotalItems" HeaderText="Line Items" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" />
                        <asp:BoundField DataField="TotalUnitsPurchased" HeaderText="Total Units" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" />
                        <asp:BoundField DataField="TotalAmount" HeaderText="Total Invoice Amount" DataFormatString="&#8377;{0:N2}" ItemStyle-CssClass="fw-bold text-end" HeaderStyle-CssClass="text-end" />
                        <asp:BoundField DataField="Remarks" HeaderText="Remarks / Notes" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </asp:Panel>

    <!-- Suppliers GridView Card -->
    <div class="card-custom">
        <div class="card-header d-flex justify-content-between align-items-center">
            <h5><i class="bi bi-people-fill text-primary"></i> Suppliers List</h5>
            <span class="badge bg-light text-muted border">
                Total Suppliers: <asp:Label ID="lblSupplierCount" runat="server" CssClass="fw-bold text-dark">0</asp:Label>
            </span>
        </div>
        <div class="card-body p-0">
            <div class="table-custom-wrapper">
                <asp:GridView ID="gvSuppliers" runat="server" AutoGenerateColumns="False" 
                    DataKeyNames="SupplierID" CssClass="table table-custom mb-0" 
                    EmptyDataText="No suppliers found matching your query."
                    GridLines="None" AllowPaging="True" PageSize="10" 
                    OnPageIndexChanging="gvSuppliers_PageIndexChanging" 
                    OnRowCommand="gvSuppliers_RowCommand"
                    OnRowDeleting="gvSuppliers_RowDeleting">
                    <Columns>
                        <asp:BoundField DataField="SupplierID" HeaderText="ID" ItemStyle-Width="60px" />
                        
                        <asp:TemplateField HeaderText="Supplier Name">
                            <ItemTemplate>
                                <div class="fw-semibold text-dark"><%# Eval("SupplierName") %></div>
                                <div class="small text-muted"><%# Eval("Address") %></div>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Contact Info">
                            <ItemTemplate>
                                <div><i class="bi bi-telephone text-muted me-1"></i> <%# Eval("ContactNumber") %></div>
                                <div class="small text-muted"><i class="bi bi-envelope text-muted me-1"></i> <%# Eval("Email") %></div>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="TotalOrders" HeaderText="Total Orders" 
                            ItemStyle-CssClass="text-center fw-semibold" HeaderStyle-CssClass="text-center" />

                        <asp:BoundField DataField="TotalPurchasesAmount" HeaderText="Total Purchases" DataFormatString="&#8377;{0:N2}" 
                            ItemStyle-CssClass="text-end fw-bold text-dark" HeaderStyle-CssClass="text-end" />

                        <asp:BoundField DataField="CreatedDate" HeaderText="Registered" DataFormatString="{0:dd MMM yyyy}" />

                        <asp:TemplateField HeaderText="Actions" ItemStyle-Width="150px" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                            <ItemTemplate>
                                <div class="btn-group btn-group-sm">
                                    <asp:LinkButton ID="btnViewHistory" runat="server" CommandName="ViewHistory" 
                                        CommandArgument='<%# Eval("SupplierID") %>' CssClass="btn btn-outline-info" title="View Purchase History">
                                        <i class="bi bi-clock-history"></i>
                                    </asp:LinkButton>
                                    <a href='<%# ResolveUrl("~/Suppliers/AddSupplier.aspx?id=" + Eval("SupplierID")) %>' 
                                       class="btn btn-outline-primary" title="Edit Supplier">
                                        <i class="bi bi-pencil-square"></i>
                                    </a>
                                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete" 
                                        CssClass="btn btn-outline-danger" title="Delete Supplier"
                                        OnClientClick="return confirmAction('Are you sure you want to delete this supplier? Suppliers linked to products or purchases cannot be deleted.');">
                                        <i class="bi bi-trash"></i>
                                    </asp:LinkButton>
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <PagerStyle CssClass="gridview-pager" />
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="FooterScripts" runat="server">
</asp:Content>

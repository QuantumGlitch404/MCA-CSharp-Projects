<%@ Page Title="Product Catalog" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ViewProducts.aspx.cs" Inherits="InventoryManagementSystem.Products.ViewProducts" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Page Header & Action Button -->
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-3 gap-2">
        <div>
            <h3 class="fw-bold mb-1 text-dark">Product Management</h3>
            <p class="text-muted mb-0 small">Catalog, pricing, stock levels, and threshold configurations.</p>
        </div>
        <div>
            <a href='<%= ResolveUrl("~/Products/AddProduct.aspx") %>' class="btn btn-primary d-inline-flex align-items-center gap-2">
                <i class="bi bi-plus-lg"></i> Add New Product
            </a>
        </div>
    </div>

    <!-- Notification Alert -->
    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
        <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
    </asp:Panel>

    <!-- Filter & Search Toolbar -->
    <div class="card-custom mb-4">
        <div class="card-body p-3">
            <div class="row g-2 align-items-center">
                <!-- Search Box -->
                <div class="col-md-4">
                    <div class="input-group">
                        <span class="input-group-text bg-white text-muted border-end-0">
                            <i class="bi bi-search"></i>
                        </span>
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control border-start-0" 
                            placeholder="Search by product name..."></asp:TextBox>
                    </div>
                </div>

                <!-- Category Filter -->
                <div class="col-md-3">
                    <asp:DropDownList ID="ddlCategoryFilter" runat="server" CssClass="form-select">
                        <asp:ListItem Text="All Categories" Value="" />
                    </asp:DropDownList>
                </div>

                <!-- Stock Level Filter -->
                <div class="col-md-3">
                    <asp:DropDownList ID="ddlStockFilter" runat="server" CssClass="form-select">
                        <asp:ListItem Text="All Stock Statuses" Value="" />
                        <asp:ListItem Text="In Stock" Value="InStock" />
                        <asp:ListItem Text="Low Stock" Value="LowStock" />
                        <asp:ListItem Text="Out of Stock" Value="OutOfStock" />
                    </asp:DropDownList>
                </div>

                <!-- Action Buttons -->
                <div class="col-md-2 d-flex gap-2">
                    <asp:Button ID="btnFilter" runat="server" Text="Filter" CssClass="btn btn-primary w-100 fw-semibold" OnClick="BtnFilter_Click" />
                    <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-outline-secondary" OnClick="BtnReset_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- Products GridView Card -->
    <div class="card-custom">
        <div class="card-header d-flex justify-content-between align-items-center">
            <h5><i class="bi bi-grid-3x3-gap-fill text-primary"></i> Product Catalog</h5>
            <span class="badge bg-light text-muted border">
                Total Products: <asp:Label ID="lblProductCount" runat="server" CssClass="fw-bold text-dark">0</asp:Label>
            </span>
        </div>
        <div class="card-body p-0">
            <div class="table-custom-wrapper">
                <asp:GridView ID="gvProducts" runat="server" AutoGenerateColumns="False" 
                    DataKeyNames="ProductID" CssClass="table table-custom mb-0" 
                    EmptyDataText="No products found matching your search criteria."
                    GridLines="None" AllowPaging="True" PageSize="10" 
                    OnPageIndexChanging="gvProducts_PageIndexChanging" 
                    OnRowDeleting="gvProducts_RowDeleting">
                    <Columns>
                        <asp:BoundField DataField="ProductID" HeaderText="ID" ItemStyle-Width="60px" />
                        
                        <asp:TemplateField HeaderText="Product Name">
                            <ItemTemplate>
                                <div class="fw-semibold text-dark"><%# Eval("ProductName") %></div>
                                <div class="small text-muted">Category: <span class="badge bg-light text-secondary border"><%# Eval("Category") %></span></div>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="SupplierName" HeaderText="Supplier" />

                        <asp:BoundField DataField="PurchasePrice" HeaderText="Cost" DataFormatString="&#8377;{0:N2}" 
                            ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />

                        <asp:BoundField DataField="SellingPrice" HeaderText="Selling Price" DataFormatString="&#8377;{0:N2}" 
                            ItemStyle-CssClass="text-end fw-semibold text-dark" HeaderStyle-CssClass="text-end" />

                        <asp:BoundField DataField="Quantity" HeaderText="Available" 
                            ItemStyle-CssClass="text-end fw-bold" HeaderStyle-CssClass="text-end" />

                        <asp:BoundField DataField="MinimumStock" HeaderText="Min Threshold" 
                            ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />

                        <asp:TemplateField HeaderText="Stock Status" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                            <ItemTemplate>
                                <span class='<%# Convert.ToInt32(Eval("Quantity")) == 0 ? "badge-stock badge-out-stock" : (Convert.ToInt32(Eval("Quantity")) <= Convert.ToInt32(Eval("MinimumStock")) ? "badge-stock badge-low-stock" : "badge-stock badge-in-stock") %>'>
                                    <i class='<%# Convert.ToInt32(Eval("Quantity")) == 0 ? "bi bi-x-circle-fill" : (Convert.ToInt32(Eval("Quantity")) <= Convert.ToInt32(Eval("MinimumStock")) ? "bi bi-exclamation-triangle-fill" : "bi bi-check-circle-fill") %>'></i>
                                    <%# Convert.ToInt32(Eval("Quantity")) == 0 ? "Out of Stock" : (Convert.ToInt32(Eval("Quantity")) <= Convert.ToInt32(Eval("MinimumStock")) ? "Low Stock" : "In Stock") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Actions" ItemStyle-Width="120px" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                            <ItemTemplate>
                                <div class="btn-group btn-group-sm">
                                    <a href='<%# ResolveUrl("~/Products/AddProduct.aspx?id=" + Eval("ProductID")) %>' 
                                       class="btn btn-outline-primary" title="Edit Product">
                                        <i class="bi bi-pencil-square"></i>
                                    </a>
                                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete" 
                                        CssClass="btn btn-outline-danger" title="Delete Product"
                                        OnClientClick="return confirmAction('Are you sure you want to delete this product? Products with transaction history cannot be deleted.');">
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

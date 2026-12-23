<%@ Page Title="Critical Low Stock Alerts" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="LowStock.aspx.cs" Inherits="InventoryManagementSystem.Reports.LowStock" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .out-of-stock-row {
            background-color: #fff1f2 !important;
        }
        .low-stock-row {
            background-color: #fffbeb !important;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Breadcrumb Navigation -->
    <nav aria-label="breadcrumb" class="mb-3">
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href='<%= ResolveUrl("~/Dashboard.aspx") %>'>Dashboard</a></li>
            <li class="breadcrumb-item"><a href='<%= ResolveUrl("~/Products/ViewProducts.aspx") %>'>Products</a></li>
            <li class="breadcrumb-item active" aria-current="page">Low Stock Alerts</li>
        </ol>
    </nav>

    <!-- Page Header & Action -->
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-4 gap-2">
        <div>
            <h3 class="fw-bold mb-1 text-danger">
                <i class="bi bi-exclamation-triangle-fill"></i> Low Stock &amp; Out of Stock Alerts
            </h3>
            <p class="text-muted mb-0 small">Products that have reached or fallen below configured minimum inventory thresholds.</p>
        </div>
        <div class="d-flex gap-2">
            <button type="button" class="btn btn-outline-secondary d-inline-flex align-items-center gap-2" onclick="printReportOrInvoice();">
                <i class="bi bi-printer"></i> Print Alert List
            </button>
            <a href='<%= ResolveUrl("~/Purchases/AddPurchase.aspx") %>' class="btn btn-primary d-inline-flex align-items-center gap-2">
                <i class="bi bi-bag-plus-fill"></i> Create Bulk Purchase Order
            </a>
        </div>
    </div>

    <!-- Notification Alert -->
    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
        <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
    </asp:Panel>

    <!-- Summary KPI Stat Cards for Low Stock -->
    <div class="row g-3 mb-4">
        <!-- Card 1: Total Alerts -->
        <div class="col-md-3 col-sm-6">
            <div class="stat-card border-danger border-opacity-50">
                <div>
                    <div class="stat-title text-danger">Total Alerts</div>
                    <div class="stat-value text-danger"><asp:Label ID="lblTotalAlerts" runat="server">0</asp:Label></div>
                </div>
                <div class="stat-icon icon-red">
                    <i class="bi bi-bell-fill"></i>
                </div>
            </div>
        </div>

        <!-- Card 2: Out of Stock Count -->
        <div class="col-md-3 col-sm-6">
            <div class="stat-card">
                <div>
                    <div class="stat-title text-danger">Out of Stock (Zero)</div>
                    <div class="stat-value text-danger"><asp:Label ID="lblOutOfStockCount" runat="server">0</asp:Label></div>
                </div>
                <div class="stat-icon icon-red">
                    <i class="bi bi-x-octagon-fill"></i>
                </div>
            </div>
        </div>

        <!-- Card 3: Low Stock Count -->
        <div class="col-md-3 col-sm-6">
            <div class="stat-card">
                <div>
                    <div class="stat-title text-warning">Low Stock (&le; Min)</div>
                    <div class="stat-value text-warning"><asp:Label ID="lblLowStockCount" runat="server">0</asp:Label></div>
                </div>
                <div class="stat-icon icon-amber">
                    <i class="bi bi-exclamation-triangle"></i>
                </div>
            </div>
        </div>

        <!-- Card 4: Est. Replenishment Cost -->
        <div class="col-md-3 col-sm-6">
            <div class="stat-card">
                <div>
                    <div class="stat-title">Est. Restock Cost</div>
                    <div class="stat-value text-primary" style="font-size: 1.35rem;"><asp:Label ID="lblEstRestockCost" runat="server">&#8377;0.00</asp:Label></div>
                </div>
                <div class="stat-icon icon-cyan">
                    <i class="bi bi-calculator"></i>
                </div>
            </div>
        </div>
    </div>

    <!-- Search & Filter Bar -->
    <div class="card-custom mb-4 no-print">
        <div class="card-body p-3">
            <div class="row g-2 align-items-center">
                <!-- Search Box -->
                <div class="col-md-5">
                    <div class="input-group">
                        <span class="input-group-text bg-white text-muted border-end-0">
                            <i class="bi bi-search"></i>
                        </span>
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control border-start-0" 
                            placeholder="Filter by product name or category..."></asp:TextBox>
                    </div>
                </div>

                <!-- Severity Filter -->
                <div class="col-md-4">
                    <asp:DropDownList ID="ddlSeverityFilter" runat="server" CssClass="form-select">
                        <asp:ListItem Text="All Alert Levels (Low + Out of Stock)" Value="" />
                        <asp:ListItem Text="Out of Stock Only (Zero Units)" Value="OutOfStock" />
                        <asp:ListItem Text="Low Stock Only (&le; Min Threshold)" Value="LowStock" />
                    </asp:DropDownList>
                </div>

                <!-- Buttons -->
                <div class="col-md-3 d-flex gap-2">
                    <asp:Button ID="btnFilter" runat="server" Text="Apply Filter" CssClass="btn btn-primary w-100 fw-semibold" OnClick="BtnFilter_Click" />
                    <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-outline-secondary" OnClick="BtnReset_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- Critical Low Stock GridView Card -->
    <div class="card-custom border-danger border-opacity-25">
        <div class="card-header bg-danger bg-opacity-10 d-flex justify-content-between align-items-center">
            <h5 class="text-danger">
                <i class="bi bi-shield-exclamation"></i> Reorder Priority Roster
            </h5>
            <span class="badge bg-danger text-white">
                <asp:Label ID="lblItemCountBadge" runat="server">0</asp:Label> items require replenishment
            </span>
        </div>
        <div class="card-body p-0">
            <div class="table-custom-wrapper">
                <asp:GridView ID="gvLowStock" runat="server" AutoGenerateColumns="False" 
                    DataKeyNames="ProductID" CssClass="table table-custom mb-0" 
                    EmptyDataText="Excellent! All warehouse products currently meet healthy stock levels."
                    GridLines="None" AllowPaging="True" PageSize="10" 
                    OnPageIndexChanging="gvLowStock_PageIndexChanging">
                    <Columns>
                        <asp:BoundField DataField="ProductID" HeaderText="ID" ItemStyle-Width="60px" />

                        <asp:TemplateField HeaderText="Product Name">
                            <ItemTemplate>
                                <div class="fw-bold text-dark"><%# Eval("ProductName") %></div>
                                <div class="small text-muted">Category: <span class="badge bg-light text-secondary border"><%# Eval("Category") %></span></div>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Supplier Contact">
                            <ItemTemplate>
                                <div class="fw-semibold text-dark"><%# Eval("SupplierName") %></div>
                                <div class="small text-muted"><i class="bi bi-telephone me-1"></i><%# Eval("ContactNumber") %></div>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="PurchasePrice" HeaderText="Unit Cost" DataFormatString="&#8377;{0:N2}" 
                            ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />

                        <asp:TemplateField HeaderText="Available Stock" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                            <ItemTemplate>
                                <span class='<%# Convert.ToInt32(Eval("Quantity")) == 0 ? "fs-6 fw-bold text-danger" : "fs-6 fw-bold text-warning" %>'>
                                    <%# Eval("Quantity") %> units
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="MinimumStock" HeaderText="Min Threshold" 
                            ItemStyle-CssClass="text-center fw-semibold" HeaderStyle-CssClass="text-center" />

                        <asp:TemplateField HeaderText="Units Needed" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                            <ItemTemplate>
                                <span class="badge bg-light text-danger border border-danger fw-bold">
                                    +<%# Convert.ToInt32(Eval("Shortage")) %> units
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Condition" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                            <ItemTemplate>
                                <span class='<%# Convert.ToInt32(Eval("Quantity")) == 0 ? "badge-stock badge-out-stock" : "badge-stock badge-low-stock" %>'>
                                    <i class='<%# Convert.ToInt32(Eval("Quantity")) == 0 ? "bi bi-x-circle-fill" : "bi bi-exclamation-triangle-fill" %>'></i>
                                    <%# Convert.ToInt32(Eval("Quantity")) == 0 ? "OUT OF STOCK" : "LOW STOCK" %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Replenish Action" ItemStyle-Width="140px" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                            <ItemTemplate>
                                <a href='<%# ResolveUrl("~/Purchases/AddPurchase.aspx?prodId=" + Eval("ProductID")) %>' 
                                   class="btn btn-sm btn-primary d-inline-flex align-items-center gap-1 shadow-sm" title="Create Purchase Order for this product">
                                    <i class="bi bi-cart-plus"></i> Reorder Now
                                </a>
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

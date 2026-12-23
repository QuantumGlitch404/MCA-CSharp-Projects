<%@ Page Title="Product Stock Report" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="StockReport.aspx.cs" Inherits="InventoryManagementSystem.Reports.StockReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Page Header & Action -->
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-3 gap-2">
        <div>
            <h3 class="fw-bold mb-1 text-dark">Comprehensive Product Stock Report</h3>
            <p class="text-muted mb-0 small">Real-time inventory valuation, stock holdings, cost vs selling prices, and potential margins.</p>
        </div>
        <div class="d-flex gap-2">
            <button type="button" class="btn btn-outline-secondary d-inline-flex align-items-center gap-2" onclick="printReportOrInvoice();">
                <i class="bi bi-printer"></i> Print Stock Report
            </button>
            <a href='<%= ResolveUrl("~/Products/AddProduct.aspx") %>' class="btn btn-primary d-inline-flex align-items-center gap-2 no-print">
                <i class="bi bi-plus-lg"></i> Add New Product
            </a>
        </div>
    </div>

    <!-- Notification Alert -->
    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
        <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
    </asp:Panel>

    <!-- Financial Inventory Valuation KPI Cards -->
    <div class="row g-3 mb-4">
        <!-- Card 1: Total SKUs -->
        <div class="col-xl-3 col-sm-6">
            <div class="stat-card">
                <div>
                    <div class="stat-title">Total Products (SKUs)</div>
                    <div class="stat-value"><asp:Label ID="lblTotalSkus" runat="server">0</asp:Label></div>
                </div>
                <div class="stat-icon icon-blue">
                    <i class="bi bi-box-seam"></i>
                </div>
            </div>
        </div>

        <!-- Card 2: Total Physical Stock Units -->
        <div class="col-xl-3 col-sm-6">
            <div class="stat-card">
                <div>
                    <div class="stat-title">Physical Units In Stock</div>
                    <div class="stat-value"><asp:Label ID="lblTotalUnits" runat="server">0</asp:Label></div>
                </div>
                <div class="stat-icon icon-purple">
                    <i class="bi bi-boxes"></i>
                </div>
            </div>
        </div>

        <!-- Card 3: Total Inventory Cost Value -->
        <div class="col-xl-3 col-sm-6">
            <div class="stat-card">
                <div>
                    <div class="stat-title">Total Stock Cost Value</div>
                    <div class="stat-value text-dark" style="font-size: 1.35rem;"><asp:Label ID="lblTotalCostValuation" runat="server">&#8377;0.00</asp:Label></div>
                </div>
                <div class="stat-icon icon-amber">
                    <i class="bi bi-tag-fill"></i>
                </div>
            </div>
        </div>

        <!-- Card 4: Potential Retail Valuation -->
        <div class="col-xl-3 col-sm-6">
            <div class="stat-card">
                <div>
                    <div class="stat-title">Retail Market Value</div>
                    <div class="stat-value text-success" style="font-size: 1.35rem;"><asp:Label ID="lblTotalRetailValuation" runat="server">&#8377;0.00</asp:Label></div>
                </div>
                <div class="stat-icon icon-green">
                    <i class="bi bi-cash-stack"></i>
                </div>
            </div>
        </div>
    </div>

    <!-- Filter & Search Toolbar (Hidden when printing) -->
    <div class="card-custom mb-4 no-print">
        <div class="card-body p-3">
            <div class="row g-2 align-items-center">
                <!-- Search Box -->
                <div class="col-md-4">
                    <label class="form-label small text-muted mb-1">Search Keywords</label>
                    <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Product name or category..."></asp:TextBox>
                </div>

                <!-- Category Filter -->
                <div class="col-md-3">
                    <label class="form-label small text-muted mb-1">Category</label>
                    <asp:DropDownList ID="ddlCategoryFilter" runat="server" CssClass="form-select">
                        <asp:ListItem Text="All Categories" Value="" />
                    </asp:DropDownList>
                </div>

                <!-- Stock Level Filter -->
                <div class="col-md-3">
                    <label class="form-label small text-muted mb-1">Stock Health</label>
                    <asp:DropDownList ID="ddlStockFilter" runat="server" CssClass="form-select">
                        <asp:ListItem Text="All Levels" Value="" />
                        <asp:ListItem Text="In Stock" Value="InStock" />
                        <asp:ListItem Text="Low Stock" Value="LowStock" />
                        <asp:ListItem Text="Out of Stock" Value="OutOfStock" />
                    </asp:DropDownList>
                </div>

                <!-- Buttons -->
                <div class="col-md-2 d-flex gap-2 align-self-end">
                    <asp:Button ID="btnFilter" runat="server" Text="Apply" CssClass="btn btn-primary w-100 fw-semibold" OnClick="BtnFilter_Click" />
                    <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-outline-secondary" OnClick="BtnReset_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- Stock Valuation GridView Card -->
    <div class="card-custom">
        <div class="card-header d-flex justify-content-between align-items-center">
            <h5><i class="bi bi-clipboard-data-fill text-primary"></i> Inventory Stock Audit Register</h5>
            <span class="badge bg-light text-muted border">
                Showing <asp:Label ID="lblRowCount" runat="server" CssClass="fw-bold text-dark">0</asp:Label> items
            </span>
        </div>
        <div class="card-body p-0">
            <div class="table-custom-wrapper">
                <asp:GridView ID="gvStockReport" runat="server" AutoGenerateColumns="False" 
                    CssClass="table table-custom mb-0" 
                    EmptyDataText="No inventory items match the specified search parameters."
                    GridLines="None" AllowPaging="True" PageSize="12" 
                    OnPageIndexChanging="gvStockReport_PageIndexChanging">
                    <Columns>
                        <asp:BoundField DataField="ProductID" HeaderText="ID" ItemStyle-Width="50px" />

                        <asp:TemplateField HeaderText="Product Description">
                            <ItemTemplate>
                                <div class="fw-bold text-dark"><%# Eval("ProductName") %></div>
                                <div class="small text-muted">Category: <span class="badge bg-light text-secondary border"><%# Eval("Category") %></span></div>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="SupplierName" HeaderText="Primary Supplier" />

                        <asp:BoundField DataField="PurchasePrice" HeaderText="Unit Cost" DataFormatString="&#8377;{0:N2}" 
                            ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />

                        <asp:BoundField DataField="SellingPrice" HeaderText="Selling Price" DataFormatString="&#8377;{0:N2}" 
                            ItemStyle-CssClass="text-end fw-semibold text-dark" HeaderStyle-CssClass="text-end" />

                        <asp:BoundField DataField="Quantity" HeaderText="Units In Stock" 
                            ItemStyle-CssClass="text-center fw-bold fs-6" HeaderStyle-CssClass="text-center" />

                        <asp:BoundField DataField="MinimumStock" HeaderText="Min Level" 
                            ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" />

                        <asp:BoundField DataField="TotalCostValue" HeaderText="Total Cost Value" DataFormatString="&#8377;{0:N2}" 
                            ItemStyle-CssClass="text-end fw-bold text-dark" HeaderStyle-CssClass="text-end" />

                        <asp:BoundField DataField="TotalRetailValue" HeaderText="Total Retail Value" DataFormatString="&#8377;{0:N2}" 
                            ItemStyle-CssClass="text-end fw-bold text-success" HeaderStyle-CssClass="text-end" />

                        <asp:TemplateField HeaderText="Status" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                            <ItemTemplate>
                                <span class='<%# Convert.ToInt32(Eval("Quantity")) == 0 ? "badge-stock badge-out-stock" : (Convert.ToInt32(Eval("Quantity")) <= Convert.ToInt32(Eval("MinimumStock")) ? "badge-stock badge-low-stock" : "badge-stock badge-in-stock") %>'>
                                    <%# Convert.ToInt32(Eval("Quantity")) == 0 ? "Out of Stock" : (Convert.ToInt32(Eval("Quantity")) <= Convert.ToInt32(Eval("MinimumStock")) ? "Low Stock" : "In Stock") %>
                                </span>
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

<%@ Page Title="Stock Management" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="StockManagement.aspx.cs" Inherits="InventoryManagementSystem.Stock.StockManagement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .stock-kpi-card {
            background: #ffffff;
            border-radius: 12px;
            border: 1px solid var(--border-color);
            padding: 1.25rem;
            box-shadow: var(--card-shadow);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Header -->
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-4 gap-3">
        <div>
            <h3 class="fw-bold mb-1 text-dark">Physical Stock &amp; Inventory Management</h3>
            <p class="text-muted mb-0 small">Audit available stock units, safety reorder thresholds, inventory valuation, and make stock adjustments.</p>
        </div>
        <div class="d-flex flex-wrap gap-2">
            <button type="button" class="btn btn-primary fw-semibold" data-bs-toggle="modal" data-bs-target="#stockAdjustModal">
                <i class="bi bi-sliders me-1"></i> Quick Stock Adjustment
            </button>
            <a href='<%= ResolveUrl("~/Reports/StockReport.aspx") %>' class="btn btn-outline-secondary">
                <i class="bi bi-file-earmark-spreadsheet me-1"></i> Stock Valuation Report
            </a>
        </div>
    </div>

    <!-- Alert Panel -->
    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
        <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
    </asp:Panel>

    <!-- 4 Quick Stats -->
    <div class="row g-3 mb-4">
        <div class="col-md-3 col-sm-6">
            <div class="stock-kpi-card">
                <div class="small text-muted text-uppercase fw-semibold mb-1">Total Available Units</div>
                <div class="fs-4 fw-bold text-primary"><asp:Label ID="lblTotalUnits" runat="server">0</asp:Label></div>
                <div class="small text-muted mt-1">Across all SKUs</div>
            </div>
        </div>
        <div class="col-md-3 col-sm-6">
            <div class="stock-kpi-card">
                <div class="small text-muted text-uppercase fw-semibold mb-1">Total Asset Value</div>
                <div class="fs-4 fw-bold text-success"><asp:Label ID="lblTotalValuation" runat="server">&#8377;0.00</asp:Label></div>
                <div class="small text-muted mt-1">At purchase cost</div>
            </div>
        </div>
        <div class="col-md-3 col-sm-6">
            <div class="stock-kpi-card border-warning border-opacity-50">
                <div class="small text-warning text-uppercase fw-semibold mb-1">Low Stock Alerts</div>
                <div class="fs-4 fw-bold text-warning"><asp:Label ID="lblLowStockCount" runat="server">0</asp:Label></div>
                <div class="small text-muted mt-1">Below minimum threshold</div>
            </div>
        </div>
        <div class="col-md-3 col-sm-6">
            <div class="stock-kpi-card border-danger border-opacity-50">
                <div class="small text-danger text-uppercase fw-semibold mb-1">Out of Stock SKUs</div>
                <div class="fs-4 fw-bold text-danger"><asp:Label ID="lblOutOfStockCount" runat="server">0</asp:Label></div>
                <div class="small text-muted mt-1">0 units remaining</div>
            </div>
        </div>
    </div>

    <!-- Filter & Search Bar -->
    <div class="card-custom mb-4">
        <div class="card-body p-3">
            <div class="row g-2 align-items-center">
                <div class="col-md-4">
                    <div class="input-group input-group-sm">
                        <span class="input-group-text bg-light"><i class="bi bi-search"></i></span>
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search product name or SKU..."></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3">
                    <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select form-select-sm" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged">
                    </asp:DropDownList>
                </div>
                <div class="col-md-3">
                    <asp:DropDownList ID="ddlStockStatus" runat="server" CssClass="form-select form-select-sm" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged">
                        <asp:ListItem Value="All">All Stock Levels</asp:ListItem>
                        <asp:ListItem Value="In Stock">In Stock Only</asp:ListItem>
                        <asp:ListItem Value="Low Stock">Low Stock</asp:ListItem>
                        <asp:ListItem Value="Out of Stock">Out of Stock</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-md-2 d-grid">
                    <asp:Button ID="btnFilter" runat="server" Text="Filter Stock" CssClass="btn btn-sm btn-outline-secondary" OnClick="BtnFilter_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- Inventory Stock Table -->
    <div class="card-custom">
        <div class="card-header">
            <h5><i class="bi bi-boxes text-primary"></i> Current Stock Inventory</h5>
        </div>
        <div class="card-body p-0">
            <div class="table-custom-wrapper">
                <asp:GridView ID="gvStock" runat="server" AutoGenerateColumns="False" 
                    CssClass="table table-custom mb-0" EmptyDataText="No products found matching your filter."
                    GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="ProductID" HeaderText="ID" ItemStyle-Width="60px" />
                        <asp:BoundField DataField="ProductName" HeaderText="Product Name" ItemStyle-CssClass="fw-semibold" />
                        <asp:BoundField DataField="Category" HeaderText="Category" />
                        <asp:BoundField DataField="SupplierName" HeaderText="Primary Supplier" />
                        <asp:BoundField DataField="PurchasePrice" HeaderText="Unit Cost" DataFormatString="&#8377;{0:N2}" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />
                        <asp:BoundField DataField="SellingPrice" HeaderText="Retail Price" DataFormatString="&#8377;{0:N2}" ItemStyle-CssClass="text-end text-muted" HeaderStyle-CssClass="text-end" />
                        <asp:BoundField DataField="Quantity" HeaderText="Available Qty" ItemStyle-CssClass="fw-bold text-center" HeaderStyle-CssClass="text-center" />
                        <asp:BoundField DataField="MinimumStock" HeaderText="Min Threshold" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" />
                        <asp:BoundField DataField="TotalStockValue" HeaderText="Asset Value" DataFormatString="&#8377;{0:N2}" ItemStyle-CssClass="fw-bold text-success text-end" HeaderStyle-CssClass="text-end" />
                        <asp:TemplateField HeaderText="Status" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
                            <ItemTemplate>
                                <span class='<%# Convert.ToInt32(Eval("Quantity")) == 0 ? "badge-stock badge-out-stock" : (Convert.ToInt32(Eval("Quantity")) <= Convert.ToInt32(Eval("MinimumStock")) ? "badge-stock badge-low-stock" : "badge-stock badge-in-stock") %>'>
                                    <i class='<%# Convert.ToInt32(Eval("Quantity")) == 0 ? "bi bi-x-circle-fill" : (Convert.ToInt32(Eval("Quantity")) <= Convert.ToInt32(Eval("MinimumStock")) ? "bi bi-exclamation-triangle-fill" : "bi bi-check-circle-fill") %>'></i>
                                    <%# Eval("StockStatus") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>

    <!-- Modal: Quick Stock Adjustment -->
    <div class="modal fade" id="stockAdjustModal" tabindex="-1" aria-labelledby="stockAdjustModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title fw-bold" id="stockAdjustModalLabel">
                        <i class="bi bi-sliders text-primary me-2"></i>Quick Stock Adjustment
                    </h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body p-4">
                    <div class="mb-3">
                        <label class="form-label" for="ddlAdjustProduct">Select Product <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddlAdjustProduct" runat="server" CssClass="form-select"></asp:DropDownList>
                    </div>

                    <div class="row g-2 mb-3">
                        <div class="col-6">
                            <label class="form-label" for="ddlAdjustType">Adjustment Action</label>
                            <asp:DropDownList ID="ddlAdjustType" runat="server" CssClass="form-select">
                                <asp:ListItem Value="ADD">+ Add Physical Stock</asp:ListItem>
                                <asp:ListItem Value="DEDUCT">- Deduct Stock (Damage/Loss)</asp:ListItem>
                                <asp:ListItem Value="THRESHOLD">Update Min Safety Threshold</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-6">
                            <label class="form-label" for="txtAdjustQuantity">Quantity / Units <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtAdjustQuantity" runat="server" CssClass="form-control" TextMode="Number" placeholder="e.g. 5"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvAdjustQty" runat="server" ControlToValidate="txtAdjustQuantity"
                                ErrorMessage="Required." CssClass="text-danger val-error" Display="Dynamic" ValidationGroup="vgAdjust"></asp:RequiredFieldValidator>
                        </div>
                    </div>

                    <div class="mb-3">
                        <label class="form-label" for="txtAdjustReason">Reason / Remarks</label>
                        <asp:TextBox ID="txtAdjustReason" runat="server" CssClass="form-control" placeholder="e.g. Physical inventory count correction, damaged unit"></asp:TextBox>
                    </div>

                    <div class="p-3 bg-light rounded small text-muted">
                        <i class="bi bi-info-circle-fill text-primary me-1"></i> Stock adjustments update physical inventory counts directly and are audited in real time.
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnApplyAdjustment" runat="server" Text="Apply Adjustment" CssClass="btn btn-primary fw-semibold"
                        ValidationGroup="vgAdjust" OnClick="BtnApplyAdjustment_Click" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<%@ Page Title="Purchase Report & History" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PurchaseReport.aspx.cs" Inherits="InventoryManagementSystem.Purchases.PurchaseReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Page Header & Action -->
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-3 gap-2">
        <div>
            <h3 class="fw-bold mb-1 text-dark">Purchase Report &amp; History</h3>
            <p class="text-muted mb-0 small">Audit historical procurement invoices, supplier shipments, and costs.</p>
        </div>
        <div class="d-flex gap-2">
            <button type="button" class="btn btn-outline-secondary d-inline-flex align-items-center gap-2" onclick="printReportOrInvoice();">
                <i class="bi bi-printer"></i> Print Report
            </button>
            <a href='<%= ResolveUrl("~/Purchases/AddPurchase.aspx") %>' class="btn btn-primary d-inline-flex align-items-center gap-2">
                <i class="bi bi-cart-plus-fill"></i> New Purchase Entry
            </a>
        </div>
    </div>

    <!-- Notification Alert -->
    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
        <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
    </asp:Panel>

    <!-- Summary KPI Metric Cards for Filtered Report -->
    <div class="row g-3 mb-4">
        <div class="col-md-4">
            <div class="stat-card">
                <div>
                    <div class="stat-title">Purchase Orders</div>
                    <div class="stat-value"><asp:Label ID="lblKpiTotalOrders" runat="server">0</asp:Label></div>
                </div>
                <div class="stat-icon icon-blue">
                    <i class="bi bi-receipt"></i>
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="stat-card">
                <div>
                    <div class="stat-title">Total Units Procured</div>
                    <div class="stat-value"><asp:Label ID="lblKpiTotalUnits" runat="server">0</asp:Label></div>
                </div>
                <div class="stat-icon icon-purple">
                    <i class="bi bi-box-seam"></i>
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="stat-card">
                <div>
                    <div class="stat-title">Total Procurement Cost</div>
                    <div class="stat-value" style="font-size: 1.45rem;"><asp:Label ID="lblKpiTotalExpense" runat="server">&#8377;0.00</asp:Label></div>
                </div>
                <div class="stat-icon icon-cyan">
                    <i class="bi bi-cash-coin"></i>
                </div>
            </div>
        </div>
    </div>

    <!-- Search & Date Filter Card -->
    <div class="card-custom mb-4 no-print">
        <div class="card-body p-3">
            <div class="row g-2 align-items-center">
                <!-- Supplier Filter -->
                <div class="col-md-4">
                    <label class="form-label small text-muted mb-1">Filter by Supplier</label>
                    <asp:DropDownList ID="ddlSupplierFilter" runat="server" CssClass="form-select">
                        <asp:ListItem Text="All Suppliers" Value="" />
                    </asp:DropDownList>
                </div>

                <!-- From Date -->
                <div class="col-md-3">
                    <label class="form-label small text-muted mb-1">From Date</label>
                    <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                </div>

                <!-- To Date -->
                <div class="col-md-3">
                    <label class="form-label small text-muted mb-1">To Date</label>
                    <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                </div>

                <!-- Actions -->
                <div class="col-md-2 d-flex gap-2 align-self-end">
                    <asp:Button ID="btnFilter" runat="server" Text="Apply Filter" CssClass="btn btn-primary w-100 fw-semibold" OnClick="BtnFilter_Click" />
                    <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-outline-secondary" OnClick="BtnReset_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- Order Detail Drawer / Panel -->
    <asp:Panel ID="pnlPurchaseDetail" runat="server" Visible="false" CssClass="card-custom border-primary border-opacity-50 mb-4">
        <div class="card-header bg-primary bg-opacity-10 d-flex justify-content-between align-items-center">
            <h5 class="text-primary">
                <i class="bi bi-file-earmark-text-fill me-1"></i> Purchase Order Details: 
                <asp:Literal ID="litDetailPONumber" runat="server"></asp:Literal>
            </h5>
            <div class="d-flex gap-2">
                <button type="button" class="btn btn-sm btn-outline-primary" onclick="printReportOrInvoice();">
                    <i class="bi bi-printer"></i> Print PO Invoice
                </button>
                <asp:LinkButton ID="btnCloseDetail" runat="server" CssClass="btn btn-sm btn-outline-secondary" OnClick="BtnCloseDetail_Click">
                    <i class="bi bi-x-lg"></i> Close
                </asp:LinkButton>
            </div>
        </div>
        <div class="card-body">
            <div class="row g-3 mb-3">
                <div class="col-md-4">
                    <div class="text-muted small">Supplier Name</div>
                    <div class="fw-bold"><asp:Literal ID="litDetailSupplier" runat="server"></asp:Literal></div>
                </div>
                <div class="col-md-4">
                    <div class="text-muted small">Order Date</div>
                    <div class="fw-bold"><asp:Literal ID="litDetailDate" runat="server"></asp:Literal></div>
                </div>
                <div class="col-md-4">
                    <div class="text-muted small">Invoice Total Amount</div>
                    <div class="fw-bold text-primary fs-5"><asp:Literal ID="litDetailTotal" runat="server"></asp:Literal></div>
                </div>
            </div>

            <div class="table-custom-wrapper">
                <asp:GridView ID="gvDetailItems" runat="server" AutoGenerateColumns="False" 
                    CssClass="table table-custom mb-0" EmptyDataText="No line items found for this PO."
                    GridLines="None">
                    <Columns>
                        <asp:TemplateField HeaderText="#" ItemStyle-Width="40px">
                            <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="ProductName" HeaderText="Product" ItemStyle-CssClass="fw-semibold" />
                        <asp:BoundField DataField="Category" HeaderText="Category" />
                        <asp:BoundField DataField="Quantity" HeaderText="Quantity" ItemStyle-CssClass="text-center fw-bold" HeaderStyle-CssClass="text-center" />
                        <asp:BoundField DataField="PurchasePrice" HeaderText="Unit Cost" DataFormatString="&#8377;{0:N2}" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />
                        <asp:BoundField DataField="Subtotal" HeaderText="Subtotal" DataFormatString="&#8377;{0:N2}" ItemStyle-CssClass="fw-bold text-end text-dark" HeaderStyle-CssClass="text-end" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </asp:Panel>

    <!-- Purchases History GridView Card -->
    <div class="card-custom">
        <div class="card-header d-flex justify-content-between align-items-center">
            <h5><i class="bi bi-journal-check text-primary"></i> Purchase Transactions</h5>
            <span class="badge bg-light text-muted border">
                Showing: <asp:Label ID="lblRecordCount" runat="server" CssClass="fw-bold text-dark">0</asp:Label> orders
            </span>
        </div>
        <div class="card-body p-0">
            <div class="table-custom-wrapper">
                <asp:GridView ID="gvPurchases" runat="server" AutoGenerateColumns="False" 
                    DataKeyNames="PurchaseID" CssClass="table table-custom mb-0" 
                    EmptyDataText="No purchase transactions found matching the selected dates and filters."
                    GridLines="None" AllowPaging="True" PageSize="10" 
                    OnPageIndexChanging="gvPurchases_PageIndexChanging" 
                    OnRowCommand="gvPurchases_RowCommand">
                    <Columns>
                        <asp:TemplateField HeaderText="PO Number" ItemStyle-Width="110px">
                            <ItemTemplate>
                                <span class="badge bg-light text-primary border fw-bold">
                                    PO-<%# Convert.ToInt32(Eval("PurchaseID")).ToString("D4") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="PurchaseDate" HeaderText="Order Date" DataFormatString="{0:dd MMM yyyy hh:mm tt}" />

                        <asp:BoundField DataField="SupplierName" HeaderText="Supplier" ItemStyle-CssClass="fw-semibold text-dark" />

                        <asp:BoundField DataField="TotalItems" HeaderText="Items" 
                            ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" />

                        <asp:BoundField DataField="TotalUnitsPurchased" HeaderText="Units" 
                            ItemStyle-CssClass="text-center fw-semibold" HeaderStyle-CssClass="text-center" />

                        <asp:BoundField DataField="TotalAmount" HeaderText="Total Amount" DataFormatString="&#8377;{0:N2}" 
                            ItemStyle-CssClass="fw-bold text-dark text-end" HeaderStyle-CssClass="text-end" />

                        <asp:BoundField DataField="Remarks" HeaderText="Remarks" />

                        <asp:TemplateField HeaderText="Invoice" ItemStyle-Width="80px" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnView" runat="server" CommandName="ViewDetails" 
                                    CommandArgument='<%# Eval("PurchaseID") %>' CssClass="btn btn-sm btn-outline-primary" title="View Line Items & Invoice">
                                    <i class="bi bi-eye"></i> View
                                </asp:LinkButton>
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

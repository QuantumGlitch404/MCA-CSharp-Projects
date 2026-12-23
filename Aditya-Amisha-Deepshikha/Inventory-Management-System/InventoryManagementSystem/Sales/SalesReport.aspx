<%@ Page Title="Sales Report & Invoices" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SalesReport.aspx.cs" Inherits="InventoryManagementSystem.Sales.SalesReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .invoice-box {
            background: #ffffff;
            border: 2px solid #e2e8f0;
            border-radius: 12px;
            padding: 2rem;
            margin-bottom: 2rem;
        }
        .invoice-title {
            font-size: 1.6rem;
            font-weight: 800;
            color: #0f172a;
            letter-spacing: -0.5px;
        }
        @media print {
            @page {
                size: A4 portrait;
                margin: 12mm;
            }

            html, body, #wrapper, #content, .page-content, .table-custom-wrapper {
                display: block !important;
                overflow: visible !important;
                height: auto !important;
                min-height: 0 !important;
                width: 100% !important;
                max-width: 100% !important;
                margin: 0 !important;
                padding: 0 !important;
                background: #ffffff !important;
            }

            .invoice-box {
                border: none !important;
                box-shadow: none !important;
                padding: 0 !important;
                margin: 0 !important;
                width: 100% !important;
                max-width: 100% !important;
            }

            .invoice-box table {
                width: 100% !important;
                table-layout: auto !important;
            }

            .invoice-box th,
            .invoice-box td {
                white-space: normal !important;
                padding: 8px 6px !important;
                font-size: 12px !important;
            }

            /* When printing a single invoice (or Ctrl+P while an invoice is visible), hide everything except that invoice */
            body.printing-invoice-only .sales-page-header,
            body.printing-invoice-only .sales-alert-wrap,
            body.printing-invoice-only .sales-kpi-row,
            body.printing-invoice-only .sales-log-card,
            body:not(.printing-sales-log-only):has(.invoice-box) .sales-page-header,
            body:not(.printing-sales-log-only):has(.invoice-box) .sales-alert-wrap,
            body:not(.printing-sales-log-only):has(.invoice-box) .sales-kpi-row,
            body:not(.printing-sales-log-only):has(.invoice-box) .sales-log-card {
                display: none !important;
            }

            /* When explicitly printing the full Sales Log, hide single invoice & action column */
            body.printing-sales-log-only .invoice-box,
            body.printing-sales-log-only .sales-alert-wrap {
                display: none !important;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Page Header & Action -->
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-3 gap-2 sales-page-header">
        <div>
            <h3 class="fw-bold mb-1 text-dark">Sales Transactions &amp; Invoices</h3>
            <p class="text-muted mb-0 small">Audit customer sales invoices, track revenues, and print invoices.</p>
        </div>
        <div class="d-flex gap-2">
            <button type="button" class="btn btn-outline-secondary d-inline-flex align-items-center gap-2" onclick="printSalesLog();">
                <i class="bi bi-printer"></i> Print Sales Log
            </button>
            <a href='<%= ResolveUrl("~/Sales/AddSale.aspx") %>' class="btn btn-success d-inline-flex align-items-center gap-2">
                <i class="bi bi-cart-plus-fill"></i> New Sale (POS)
            </a>
        </div>
    </div>

    <!-- Notification Alert -->
    <div class="sales-alert-wrap">
        <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
            <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
            <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
        </asp:Panel>
    </div>

    <!-- Summary KPI Metric Cards -->
    <div class="row g-3 mb-4 sales-kpi-row">
        <div class="col-md-4">
            <div class="stat-card">
                <div>
                    <div class="stat-title">Invoices Generated</div>
                    <div class="stat-value"><asp:Label ID="lblKpiTotalSalesCount" runat="server">0</asp:Label></div>
                </div>
                <div class="stat-icon icon-green">
                    <i class="bi bi-receipt-cutoff"></i>
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="stat-card">
                <div>
                    <div class="stat-title">Units Dispatched</div>
                    <div class="stat-value"><asp:Label ID="lblKpiTotalUnitsSold" runat="server">0</asp:Label></div>
                </div>
                <div class="stat-icon icon-blue">
                    <i class="bi bi-box-arrow-up-right"></i>
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="stat-card">
                <div>
                    <div class="stat-title">Sales Revenue</div>
                    <div class="stat-value" style="font-size: 1.45rem;"><asp:Label ID="lblKpiTotalRevenue" runat="server">&#8377;0.00</asp:Label></div>
                </div>
                <div class="stat-icon icon-purple">
                    <i class="bi bi-cash-stack"></i>
                </div>
            </div>
        </div>
    </div>

    <!-- Search & Filter Card -->
    <div class="card-custom mb-4 no-print">
        <div class="card-body p-3">
            <div class="row g-2 align-items-center">
                <!-- Customer Search -->
                <div class="col-md-4">
                    <label class="form-label small text-muted mb-1">Customer Name / Mobile</label>
                    <asp:TextBox ID="txtCustomerSearch" runat="server" CssClass="form-control" placeholder="Search customer..."></asp:TextBox>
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

    <!-- Official Printable Sales Invoice Panel -->
    <asp:Panel ID="pnlInvoice" runat="server" Visible="false" CssClass="invoice-box shadow-sm mb-4">
        <div class="d-flex justify-content-between align-items-start border-bottom pb-3 mb-4">
            <div>
                <div class="invoice-title">INVENTORY &amp; STOCK MANAGEMENT</div>
                <div class="text-muted small">Small Business Inventory Solutions &bull; Retail &amp; Wholesale</div>
                <div class="text-muted small">GST / Tax Invoice &bull; Original for Recipient</div>
            </div>
            <div class="text-end">
                <span class="badge bg-success fs-6 px-3 py-2">
                    <asp:Literal ID="litInvoiceNumber" runat="server">INV-0001</asp:Literal>
                </span>
                <div class="text-muted small mt-1">Date: <asp:Literal ID="litInvoiceDate" runat="server"></asp:Literal></div>
            </div>
        </div>

        <div class="row mb-4">
            <div class="col-sm-6">
                <h6 class="text-muted text-uppercase fw-bold small">Billed To (Customer):</h6>
                <div class="fs-5 fw-bold text-dark"><asp:Literal ID="litCustomerName" runat="server"></asp:Literal></div>
                <div class="text-muted">Contact: <asp:Literal ID="litCustomerContact" runat="server"></asp:Literal></div>
            </div>
            <div class="col-sm-6 text-sm-end mt-3 mt-sm-0 no-print">
                <button type="button" class="btn btn-primary me-2" onclick="printSingleInvoice();">
                    <i class="bi bi-printer-fill me-1"></i> Print Tax Invoice
                </button>
                <asp:LinkButton ID="btnCloseInvoice" runat="server" CssClass="btn btn-outline-secondary" OnClick="BtnCloseInvoice_Click">
                    <i class="bi bi-x-lg"></i> Close
                </asp:LinkButton>
            </div>
        </div>

        <!-- Invoice Line Items Grid -->
        <div class="table-custom-wrapper mb-4">
            <asp:GridView ID="gvInvoiceItems" runat="server" AutoGenerateColumns="False" 
                CssClass="table table-custom mb-0" GridLines="None">
                <Columns>
                    <asp:TemplateField HeaderText="#" ItemStyle-Width="40px">
                        <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="ProductName" HeaderText="Item Description" ItemStyle-CssClass="fw-semibold" />
                    <asp:BoundField DataField="Category" HeaderText="Category" />
                    <asp:BoundField DataField="Quantity" HeaderText="Qty" ItemStyle-CssClass="text-center fw-bold" HeaderStyle-CssClass="text-center" />
                    <asp:BoundField DataField="SellingPrice" HeaderText="Unit Rate" DataFormatString="&#8377;{0:N2}" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />
                    <asp:BoundField DataField="Subtotal" HeaderText="Amount" DataFormatString="&#8377;{0:N2}" ItemStyle-CssClass="fw-bold text-end text-dark" HeaderStyle-CssClass="text-end" />
                </Columns>
            </asp:GridView>
        </div>

        <!-- Invoice Summary & Grand Total -->
        <div class="row justify-content-end">
            <div class="col-md-5">
                <table class="table table-sm table-borderless">
                    <tr>
                        <td class="text-muted">Subtotal:</td>
                        <td class="text-end fw-semibold"><asp:Literal ID="litInvoiceSubtotal" runat="server"></asp:Literal></td>
                    </tr>
                    <tr>
                        <td class="text-muted">Taxes / Fees:</td>
                        <td class="text-end fw-semibold">&#8377;0.00</td>
                    </tr>
                    <tr class="border-top">
                        <td class="fs-5 fw-bold text-dark">Grand Total:</td>
                        <td class="fs-5 fw-bold text-success text-end"><asp:Literal ID="litInvoiceTotal" runat="server"></asp:Literal></td>
                    </tr>
                </table>
            </div>
        </div>

        <div class="border-top pt-3 mt-3 text-muted small text-center">
            Thank you for your business! This is a computer-generated tax invoice created by Inventory Pro.
        </div>
    </asp:Panel>

    <!-- Sales History GridView Card -->
    <div class="card-custom sales-log-card">
        <div class="card-header d-flex justify-content-between align-items-center">
            <h5><i class="bi bi-receipt-cutoff text-success"></i> Sales Orders &amp; Invoices Log</h5>
            <span class="badge bg-light text-muted border">
                Showing: <asp:Label ID="lblRecordCount" runat="server" CssClass="fw-bold text-dark">0</asp:Label> invoices
            </span>
        </div>
        <div class="card-body p-0">
            <div class="table-custom-wrapper">
                <asp:GridView ID="gvSales" runat="server" AutoGenerateColumns="False" 
                    DataKeyNames="SaleID" CssClass="table table-custom mb-0" 
                    EmptyDataText="No sales transactions found matching your criteria."
                    GridLines="None" AllowPaging="True" PageSize="10" 
                    OnPageIndexChanging="gvSales_PageIndexChanging" 
                    OnRowCommand="gvSales_RowCommand">
                    <Columns>
                        <asp:TemplateField HeaderText="Invoice #" ItemStyle-Width="110px">
                            <ItemTemplate>
                                <span class="badge bg-light text-success border fw-bold">
                                    INV-<%# Convert.ToInt32(Eval("SaleID")).ToString("D4") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="SaleDate" HeaderText="Date &amp; Time" DataFormatString="{0:dd MMM yyyy hh:mm tt}" />

                        <asp:BoundField DataField="CustomerName" HeaderText="Customer" ItemStyle-CssClass="fw-semibold text-dark" />

                        <asp:BoundField DataField="CustomerContact" HeaderText="Contact" />

                        <asp:BoundField DataField="TotalItems" HeaderText="Items" 
                            ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" />

                        <asp:BoundField DataField="TotalUnitsSold" HeaderText="Units" 
                            ItemStyle-CssClass="text-center fw-semibold" HeaderStyle-CssClass="text-center" />

                        <asp:BoundField DataField="TotalAmount" HeaderText="Total Bill" DataFormatString="&#8377;{0:N2}" 
                            ItemStyle-CssClass="fw-bold text-success text-end" HeaderStyle-CssClass="text-end" />

                        <asp:TemplateField HeaderText="Invoice" ItemStyle-Width="90px" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnInvoice" runat="server" CommandName="ViewInvoice" 
                                    CommandArgument='<%# Eval("SaleID") %>' CssClass="btn btn-sm btn-outline-success" title="View & Print Tax Invoice">
                                    <i class="bi bi-printer"></i> Invoice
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
    <script>
        function clearPrintModes() {
            document.body.classList.remove('printing-invoice-only', 'printing-sales-log-only');
        }

        function printSingleInvoice() {
            clearPrintModes();
            document.body.classList.add('printing-invoice-only');
            window.print();
        }

        function printSalesLog() {
            clearPrintModes();
            document.body.classList.add('printing-sales-log-only');
            window.print();
        }

        window.addEventListener('afterprint', clearPrintModes);
    </script>
</asp:Content>

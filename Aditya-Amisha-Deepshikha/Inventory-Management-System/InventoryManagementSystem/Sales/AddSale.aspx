<%@ Page Title="New Sale Billing" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AddSale.aspx.cs" Inherits="InventoryManagementSystem.Sales.AddSale" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .pos-summary-card {
            background: linear-gradient(135deg, #f0fdf4 0%, #dcfce7 100%);
            border: 2px solid #86efac;
            border-radius: 12px;
            padding: 1.5rem;
        }
        .grand-bill-amount {
            font-size: 2.2rem;
            font-weight: 800;
            color: #15803d;
            line-height: 1;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Breadcrumb Navigation -->
    <nav aria-label="breadcrumb" class="mb-3">
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href='<%= ResolveUrl("~/Dashboard.aspx") %>'>Dashboard</a></li>
            <li class="breadcrumb-item"><a href='<%= ResolveUrl("~/Sales/SalesReport.aspx") %>'>Sales</a></li>
            <li class="breadcrumb-item active" aria-current="page">New Sale (POS Billing)</li>
        </ol>
    </nav>

    <!-- Page Header -->
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-4 gap-2">
        <div>
            <h3 class="fw-bold mb-1 text-dark">Point of Sale (POS) Billing</h3>
            <p class="text-muted mb-0 small">Create sales orders, validate stock availability, and automatically deduct warehouse inventory.</p>
        </div>
        <div>
            <a href='<%= ResolveUrl("~/Sales/SalesReport.aspx") %>' class="btn btn-outline-secondary">
                <i class="bi bi-journal-text me-1"></i> View Sales History
            </a>
        </div>
    </div>

    <!-- Notification Alert -->
    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
        <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
    </asp:Panel>

    <div class="row g-4">
        <!-- Left Column: Customer Details & Product Selection -->
        <div class="col-lg-5">
            <!-- Step 1: Customer Details -->
            <div class="card-custom mb-4">
                <div class="card-header">
                    <h5><i class="bi bi-person-badge text-success"></i> 1. Customer Information</h5>
                </div>
                <div class="card-body">
                    <div class="mb-3">
                        <label class="form-label" for="txtCustomerName">Customer Name <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtCustomerName" runat="server" CssClass="form-control" placeholder="Customer Name"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvCustomerName" runat="server" ControlToValidate="txtCustomerName"
                            ErrorMessage="Customer name is required." CssClass="text-danger val-error" 
                            Display="Dynamic" ValidationGroup="vgSaveSale"></asp:RequiredFieldValidator>
                    </div>

                    <div class="row g-2">
                        <div class="col-md-6 mb-3">
                            <label class="form-label" for="txtCustomerContact">Contact Number</label>
                            <asp:TextBox ID="txtCustomerContact" runat="server" CssClass="form-control" placeholder="Mobile number"></asp:TextBox>
                        </div>
                        <div class="col-md-6 mb-3">
                            <label class="form-label" for="txtSaleDate">Billing Date <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtSaleDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvSaleDate" runat="server" ControlToValidate="txtSaleDate"
                                ErrorMessage="Date is required." CssClass="text-danger val-error" 
                                Display="Dynamic" ValidationGroup="vgSaveSale"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Step 2: Line Item Selection & Live Stock Verification -->
            <div class="card-custom">
                <div class="card-header">
                    <h5><i class="bi bi-bag-plus text-success"></i> 2. Add Product to Bill</h5>
                </div>
                <div class="card-body">
                    <div class="mb-3">
                        <label class="form-label" for="ddlProduct">Select Product <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddlProduct" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="DdlProduct_SelectedIndexChanged">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvProduct" runat="server" ControlToValidate="ddlProduct"
                            InitialValue="" ErrorMessage="Please select a product." CssClass="text-danger val-error" 
                            Display="Dynamic" ValidationGroup="vgAddSaleItem"></asp:RequiredFieldValidator>
                        <div class="mt-2">
                            <asp:Label ID="lblStockStatusBadge" runat="server" CssClass="badge-stock badge-in-stock" Visible="false">
                                <i class="bi bi-box-seam me-1"></i> Stock: -
                            </asp:Label>
                        </div>
                    </div>

                    <div class="row g-2 mb-3">
                        <div class="col-6">
                            <label class="form-label" for="txtQuantity">Quantity to Sell <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtQuantity" runat="server" CssClass="form-control" Text="1" TextMode="Number"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvQuantity" runat="server" ControlToValidate="txtQuantity"
                                ErrorMessage="Quantity required." CssClass="text-danger val-error" 
                                Display="Dynamic" ValidationGroup="vgAddSaleItem"></asp:RequiredFieldValidator>
                            <asp:RangeValidator ID="rvQuantity" runat="server" ControlToValidate="txtQuantity"
                                MinimumValue="1" MaximumValue="100000" Type="Integer"
                                ErrorMessage="Must be &ge; 1" CssClass="text-danger val-error" 
                                Display="Dynamic" ValidationGroup="vgAddSaleItem"></asp:RangeValidator>
                        </div>

                        <div class="col-6">
                            <label class="form-label" for="txtSellingPrice">Unit Selling Price (&#8377;) <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtSellingPrice" runat="server" CssClass="form-control" placeholder="0.00"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvSellingPrice" runat="server" ControlToValidate="txtSellingPrice"
                                ErrorMessage="Price required." CssClass="text-danger val-error" 
                                Display="Dynamic" ValidationGroup="vgAddSaleItem"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revSellingPrice" runat="server" ControlToValidate="txtSellingPrice"
                                ValidationExpression="^\d+(\.\d{1,2})?$" ErrorMessage="Invalid decimal"
                                CssClass="text-danger val-error" Display="Dynamic" ValidationGroup="vgAddSaleItem"></asp:RegularExpressionValidator>
                        </div>
                    </div>

                    <div class="d-grid">
                        <asp:Button ID="btnAddSaleItem" runat="server" Text="Add to Sales Invoice" 
                            CssClass="btn btn-outline-success fw-semibold" ValidationGroup="vgAddSaleItem" OnClick="BtnAddSaleItem_Click" />
                    </div>
                </div>
            </div>
        </div>

        <!-- Right Column: Sales Invoice Items Cart & Bill Total -->
        <div class="col-lg-7">
            <div class="card-custom">
                <div class="card-header d-flex justify-content-between align-items-center">
                    <h5><i class="bi bi-cart-check text-success"></i> 3. Current Sales Invoice Items</h5>
                    <asp:LinkButton ID="btnClearAllSaleItems" runat="server" CssClass="btn btn-sm btn-outline-danger" 
                        OnClick="BtnClearAllSaleItems_Click" CausesValidation="false" OnClientClick="return confirmAction('Clear all items from this bill?');">
                        <i class="bi bi-trash"></i> Clear Invoice
                    </asp:LinkButton>
                </div>
                <div class="card-body p-0">
                    <div class="table-custom-wrapper">
                        <asp:GridView ID="gvSaleItems" runat="server" AutoGenerateColumns="False" 
                            CssClass="table table-custom mb-0" EmptyDataText="No products added to this invoice yet. Select a product on the left and click 'Add to Sales Invoice'."
                            GridLines="None" OnRowCommand="gvSaleItems_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="#" ItemStyle-Width="40px">
                                    <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField DataField="ProductName" HeaderText="Product Name" ItemStyle-CssClass="fw-semibold text-dark" />

                                <asp:BoundField DataField="Quantity" HeaderText="Qty" ItemStyle-CssClass="text-center fw-bold" HeaderStyle-CssClass="text-center" />

                                <asp:BoundField DataField="SellingPrice" HeaderText="Unit Price" DataFormatString="&#8377;{0:N2}" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />

                                <asp:BoundField DataField="Subtotal" HeaderText="Subtotal" DataFormatString="&#8377;{0:N2}" ItemStyle-CssClass="text-end fw-bold text-success" HeaderStyle-CssClass="text-end" />

                                <asp:TemplateField HeaderText="Action" ItemStyle-Width="60px" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnRemove" runat="server" CommandName="RemoveItem" CommandArgument='<%# Container.DataItemIndex %>' 
                                            CssClass="btn btn-sm btn-outline-danger" title="Remove Item" CausesValidation="false">
                                            <i class="bi bi-x-lg"></i>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

                <!-- Footer Summary Box -->
                <div class="card-body border-top">
                    <div class="pos-summary-card mb-3">
                        <div class="d-flex justify-content-between align-items-center mb-1">
                            <span class="text-secondary fw-semibold">Distinct Items:</span>
                            <asp:Label ID="lblTotalSaleItems" runat="server" CssClass="fw-bold fs-6">0</asp:Label>
                        </div>
                        <div class="d-flex justify-content-between align-items-center mb-1">
                            <span class="text-secondary fw-semibold">Total Quantity Sold:</span>
                            <asp:Label ID="lblTotalUnitsSold" runat="server" CssClass="fw-bold fs-6">0</asp:Label>
                        </div>
                        <hr class="my-2" />
                        <div class="d-flex justify-content-between align-items-center">
                            <span class="fs-5 fw-bold text-dark">Total Net Payable:</span>
                            <asp:Label ID="lblGrandBillTotal" runat="server" CssClass="grand-bill-amount">&#8377;0.00</asp:Label>
                        </div>
                    </div>

                    <div class="d-grid">
                        <asp:Button ID="btnCompleteSale" runat="server" Text="Complete Sale &amp; Print Invoice" 
                            CssClass="btn btn-success py-3 fs-6 fw-bold shadow-sm" ValidationGroup="vgSaveSale" OnClick="BtnCompleteSale_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="FooterScripts" runat="server">
</asp:Content>

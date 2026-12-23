<%@ Page Title="New Purchase Entry" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AddPurchase.aspx.cs" Inherits="InventoryManagementSystem.Purchases.AddPurchase" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .cart-summary-box {
            background: #f8fafc;
            border: 2px dashed #cbd5e1;
            border-radius: 12px;
            padding: 1.25rem;
        }
        .grand-total-val {
            font-size: 1.85rem;
            font-weight: 800;
            color: #0284c7;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Breadcrumb Navigation -->
    <nav aria-label="breadcrumb" class="mb-3">
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href='<%= ResolveUrl("~/Dashboard.aspx") %>'>Dashboard</a></li>
            <li class="breadcrumb-item"><a href='<%= ResolveUrl("~/Purchases/PurchaseReport.aspx") %>'>Purchases</a></li>
            <li class="breadcrumb-item active" aria-current="page">New Purchase Entry</li>
        </ol>
    </nav>

    <!-- Page Header -->
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-4 gap-2">
        <div>
            <h3 class="fw-bold mb-1 text-dark">Procurement &amp; Purchase Entry</h3>
            <p class="text-muted mb-0 small">Create purchase orders and automatically increment available warehouse stock.</p>
        </div>
        <div>
            <a href='<%= ResolveUrl("~/Purchases/PurchaseReport.aspx") %>' class="btn btn-outline-secondary">
                <i class="bi bi-clock-history me-1"></i> View Purchase History
            </a>
        </div>
    </div>

    <!-- Notification Alert -->
    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
        <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
    </asp:Panel>

    <div class="row g-4">
        <!-- Left Column: Purchase Order Setup & Line Item Form -->
        <div class="col-lg-5">
            <!-- Step 1: Supplier & Header Details -->
            <div class="card-custom mb-4">
                <div class="card-header">
                    <h5><i class="bi bi-building text-primary"></i> 1. Purchase Order Information</h5>
                </div>
                <div class="card-body">
                    <div class="mb-3">
                        <label class="form-label" for="ddlSupplier">Supplier <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddlSupplier" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="DdlSupplier_SelectedIndexChanged">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvSupplier" runat="server" ControlToValidate="ddlSupplier"
                            InitialValue="" ErrorMessage="Supplier selection is required." CssClass="text-danger val-error" 
                            Display="Dynamic" ValidationGroup="vgSavePO"></asp:RequiredFieldValidator>
                    </div>

                    <div class="mb-3">
                        <label class="form-label" for="txtPurchaseDate">Purchase Date <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtPurchaseDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvPurchaseDate" runat="server" ControlToValidate="txtPurchaseDate"
                            ErrorMessage="Purchase date is required." CssClass="text-danger val-error" 
                            Display="Dynamic" ValidationGroup="vgSavePO"></asp:RequiredFieldValidator>
                    </div>

                    <div class="mb-0">
                        <label class="form-label" for="txtRemarks">Order Remarks / Invoice Note</label>
                        <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" placeholder="Optional notes, PO ref, or invoice number..."></asp:TextBox>
                    </div>
                </div>
            </div>

            <!-- Step 2: Add Line Item to Order -->
            <div class="card-custom">
                <div class="card-header">
                    <h5><i class="bi bi-cart-plus text-primary"></i> 2. Add Products to Order</h5>
                </div>
                <div class="card-body">
                    <div class="mb-3">
                        <label class="form-label" for="ddlProduct">Select Product <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddlProduct" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="DdlProduct_SelectedIndexChanged">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvProduct" runat="server" ControlToValidate="ddlProduct"
                            InitialValue="" ErrorMessage="Please select a product." CssClass="text-danger val-error" 
                            Display="Dynamic" ValidationGroup="vgAddItem"></asp:RequiredFieldValidator>
                        <div class="mt-1 small text-muted">
                            Current Stock: <asp:Label ID="lblCurrentStockHint" runat="server" CssClass="fw-bold text-dark">-</asp:Label>
                        </div>
                    </div>

                    <div class="row g-2 mb-3">
                        <div class="col-6">
                            <label class="form-label" for="txtItemQuantity">Quantity <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtItemQuantity" runat="server" CssClass="form-control" Text="1" TextMode="Number"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvItemQuantity" runat="server" ControlToValidate="txtItemQuantity"
                                ErrorMessage="Quantity required." CssClass="text-danger val-error" 
                                Display="Dynamic" ValidationGroup="vgAddItem"></asp:RequiredFieldValidator>
                            <asp:RangeValidator ID="rvItemQuantity" runat="server" ControlToValidate="txtItemQuantity"
                                MinimumValue="1" MaximumValue="100000" Type="Integer"
                                ErrorMessage="Must be &ge; 1" CssClass="text-danger val-error" 
                                Display="Dynamic" ValidationGroup="vgAddItem"></asp:RangeValidator>
                        </div>

                        <div class="col-6">
                            <label class="form-label" for="txtItemPrice">Cost Price (&#8377;) <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtItemPrice" runat="server" CssClass="form-control" placeholder="0.00"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvItemPrice" runat="server" ControlToValidate="txtItemPrice"
                                ErrorMessage="Price required." CssClass="text-danger val-error" 
                                Display="Dynamic" ValidationGroup="vgAddItem"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revItemPrice" runat="server" ControlToValidate="txtItemPrice"
                                ValidationExpression="^\d+(\.\d{1,2})?$" ErrorMessage="Invalid decimal"
                                CssClass="text-danger val-error" Display="Dynamic" ValidationGroup="vgAddItem"></asp:RegularExpressionValidator>
                        </div>
                    </div>

                    <div class="d-grid">
                        <asp:Button ID="btnAddItem" runat="server" Text="Add Item to Purchase Order" 
                            CssClass="btn btn-outline-primary fw-semibold" ValidationGroup="vgAddItem" OnClick="BtnAddItem_Click" />
                    </div>
                </div>
            </div>
        </div>

        <!-- Right Column: Line Items Table & Grand Total Summary -->
        <div class="col-lg-7">
            <div class="card-custom">
                <div class="card-header d-flex justify-content-between align-items-center">
                    <h5><i class="bi bi-receipt text-primary"></i> 3. Order Items Summary</h5>
                    <asp:LinkButton ID="btnClearAllItems" runat="server" CssClass="btn btn-sm btn-outline-danger" 
                        OnClick="BtnClearAllItems_Click" CausesValidation="false" OnClientClick="return confirmAction('Clear all items from this order?');">
                        <i class="bi bi-trash"></i> Clear All
                    </asp:LinkButton>
                </div>
                <div class="card-body p-0">
                    <div class="table-custom-wrapper">
                        <asp:GridView ID="gvPurchaseItems" runat="server" AutoGenerateColumns="False" 
                            CssClass="table table-custom mb-0" EmptyDataText="No products added to this purchase order yet. Select a product on the left and click 'Add Item'."
                            GridLines="None" OnRowCommand="gvPurchaseItems_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="#" ItemStyle-Width="40px">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField DataField="ProductName" HeaderText="Product Name" ItemStyle-CssClass="fw-semibold text-dark" />

                                <asp:BoundField DataField="Quantity" HeaderText="Qty" ItemStyle-CssClass="text-center fw-bold" HeaderStyle-CssClass="text-center" />

                                <asp:BoundField DataField="PurchasePrice" HeaderText="Unit Cost" DataFormatString="&#8377;{0:N2}" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />

                                <asp:BoundField DataField="Subtotal" HeaderText="Subtotal" DataFormatString="&#8377;{0:N2}" ItemStyle-CssClass="text-end fw-bold text-dark" HeaderStyle-CssClass="text-end" />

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
                    <div class="cart-summary-box mb-3">
                        <div class="d-flex justify-content-between align-items-center mb-1">
                            <span class="text-muted fw-semibold">Total Line Items:</span>
                            <asp:Label ID="lblTotalLineItems" runat="server" CssClass="fw-bold fs-6">0</asp:Label>
                        </div>
                        <div class="d-flex justify-content-between align-items-center mb-1">
                            <span class="text-muted fw-semibold">Total Physical Units:</span>
                            <asp:Label ID="lblTotalPhysicalUnits" runat="server" CssClass="fw-bold fs-6">0</asp:Label>
                        </div>
                        <hr class="my-2" />
                        <div class="d-flex justify-content-between align-items-center">
                            <span class="fs-5 fw-bold text-dark">Grand Total Amount:</span>
                            <asp:Label ID="lblGrandTotal" runat="server" CssClass="grand-total-val">&#8377;0.00</asp:Label>
                        </div>
                    </div>

                    <div class="d-grid">
                        <asp:Button ID="btnSavePurchase" runat="server" Text="Confirm &amp; Save Purchase Order" 
                            CssClass="btn btn-primary py-3 fs-6 fw-bold" ValidationGroup="vgSavePO" OnClick="BtnSavePurchase_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="FooterScripts" runat="server">
</asp:Content>

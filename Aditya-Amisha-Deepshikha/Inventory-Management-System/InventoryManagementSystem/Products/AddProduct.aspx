<%@ Page Title="Add / Edit Product" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AddProduct.aspx.cs" Inherits="InventoryManagementSystem.Products.AddProduct" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row justify-content-center">
        <div class="col-lg-8 col-md-10">
            <!-- Breadcrumb Navigation -->
            <nav aria-label="breadcrumb" class="mb-3">
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href='<%= ResolveUrl("~/Dashboard.aspx") %>'>Dashboard</a></li>
                    <li class="breadcrumb-item"><a href='<%= ResolveUrl("~/Products/ViewProducts.aspx") %>'>Products</a></li>
                    <li class="breadcrumb-item active" aria-current="page">
                        <asp:Literal ID="litBreadcrumbAction" runat="server">Add Product</asp:Literal>
                    </li>
                </ol>
            </nav>

            <div class="card-custom">
                <div class="card-header">
                    <h5>
                        <i class="bi bi-box-seam-fill text-primary"></i> 
                        <asp:Literal ID="litFormTitle" runat="server">Add New Product</asp:Literal>
                    </h5>
                    <a href='<%= ResolveUrl("~/Products/ViewProducts.aspx") %>' class="btn btn-sm btn-outline-secondary">
                        <i class="bi bi-arrow-left"></i> Back to Products
                    </a>
                </div>
                <div class="card-body">
                    <!-- Notification Alert -->
                    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
                        <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
                        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
                    </asp:Panel>

                    <div class="row g-3">
                        <!-- Product Name -->
                        <div class="col-md-8">
                            <label class="form-label" for="txtProductName">Product Name <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtProductName" runat="server" CssClass="form-control" placeholder="e.g. Dell OptiPlex 7090 Desktop"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvProductName" runat="server" ControlToValidate="txtProductName"
                                ErrorMessage="Product name is required." CssClass="text-danger val-error" 
                                Display="Dynamic" ValidationGroup="vgProduct"></asp:RequiredFieldValidator>
                        </div>

                        <!-- Category -->
                        <div class="col-md-4">
                            <label class="form-label" for="ddlCategory">Category <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select">
                                <asp:ListItem Text="-- Select Category --" Value="" />
                                <asp:ListItem Text="Computers" Value="Computers" />
                                <asp:ListItem Text="Components" Value="Components" />
                                <asp:ListItem Text="Accessories" Value="Accessories" />
                                <asp:ListItem Text="Printers" Value="Printers" />
                                <asp:ListItem Text="Monitors" Value="Monitors" />
                                <asp:ListItem Text="Networking" Value="Networking" />
                                <asp:ListItem Text="Storage" Value="Storage" />
                                <asp:ListItem Text="Power Supply" Value="Power Supply" />
                                <asp:ListItem Text="Office Supplies" Value="Office Supplies" />
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvCategory" runat="server" ControlToValidate="ddlCategory"
                                InitialValue="" ErrorMessage="Please select a category." CssClass="text-danger val-error" 
                                Display="Dynamic" ValidationGroup="vgProduct"></asp:RequiredFieldValidator>
                        </div>

                        <!-- Supplier -->
                        <div class="col-md-6">
                            <label class="form-label" for="ddlSupplier">Primary Supplier <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlSupplier" runat="server" CssClass="form-select">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvSupplier" runat="server" ControlToValidate="ddlSupplier"
                                InitialValue="" ErrorMessage="Please select a primary supplier." CssClass="text-danger val-error" 
                                Display="Dynamic" ValidationGroup="vgProduct"></asp:RequiredFieldValidator>
                        </div>

                        <!-- Initial Quantity -->
                        <div class="col-md-3">
                            <label class="form-label" for="txtQuantity">Available Stock <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtQuantity" runat="server" CssClass="form-control" Text="0" TextMode="Number"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvQuantity" runat="server" ControlToValidate="txtQuantity"
                                ErrorMessage="Quantity is required." CssClass="text-danger val-error" 
                                Display="Dynamic" ValidationGroup="vgProduct"></asp:RequiredFieldValidator>
                            <asp:RangeValidator ID="rvQuantity" runat="server" ControlToValidate="txtQuantity"
                                MinimumValue="0" MaximumValue="1000000" Type="Integer"
                                ErrorMessage="Quantity must be &ge; 0." CssClass="text-danger val-error" 
                                Display="Dynamic" ValidationGroup="vgProduct"></asp:RangeValidator>
                        </div>

                        <!-- Minimum Stock Threshold -->
                        <div class="col-md-3">
                            <label class="form-label" for="txtMinStock">Min Reorder Level <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtMinStock" runat="server" CssClass="form-control" Text="5" TextMode="Number"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvMinStock" runat="server" ControlToValidate="txtMinStock"
                                ErrorMessage="Min stock level is required." CssClass="text-danger val-error" 
                                Display="Dynamic" ValidationGroup="vgProduct"></asp:RequiredFieldValidator>
                            <asp:RangeValidator ID="rvMinStock" runat="server" ControlToValidate="txtMinStock"
                                MinimumValue="0" MaximumValue="100000" Type="Integer"
                                ErrorMessage="Min level must be &ge; 0." CssClass="text-danger val-error" 
                                Display="Dynamic" ValidationGroup="vgProduct"></asp:RangeValidator>
                        </div>

                        <!-- Purchase Price -->
                        <div class="col-md-6">
                            <label class="form-label" for="txtPurchasePrice">Cost / Purchase Price (&#8377;) <span class="text-danger">*</span></label>
                            <div class="input-group">
                                <span class="input-group-text">&#8377;</span>
                                <asp:TextBox ID="txtPurchasePrice" runat="server" CssClass="form-control" placeholder="0.00"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="rfvPurchasePrice" runat="server" ControlToValidate="txtPurchasePrice"
                                ErrorMessage="Purchase price is required." CssClass="text-danger val-error" 
                                Display="Dynamic" ValidationGroup="vgProduct"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revPurchasePrice" runat="server" ControlToValidate="txtPurchasePrice"
                                ValidationExpression="^\d+(\.\d{1,2})?$" ErrorMessage="Enter a valid decimal price (e.g. 1500.00)."
                                CssClass="text-danger val-error" Display="Dynamic" ValidationGroup="vgProduct"></asp:RegularExpressionValidator>
                        </div>

                        <!-- Selling Price -->
                        <div class="col-md-6">
                            <label class="form-label" for="txtSellingPrice">Unit Selling Price (&#8377;) <span class="text-danger">*</span></label>
                            <div class="input-group">
                                <span class="input-group-text">&#8377;</span>
                                <asp:TextBox ID="txtSellingPrice" runat="server" CssClass="form-control" placeholder="0.00"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="rfvSellingPrice" runat="server" ControlToValidate="txtSellingPrice"
                                ErrorMessage="Selling price is required." CssClass="text-danger val-error" 
                                Display="Dynamic" ValidationGroup="vgProduct"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revSellingPrice" runat="server" ControlToValidate="txtSellingPrice"
                                ValidationExpression="^\d+(\.\d{1,2})?$" ErrorMessage="Enter a valid decimal price (e.g. 1800.00)."
                                CssClass="text-danger val-error" Display="Dynamic" ValidationGroup="vgProduct"></asp:RegularExpressionValidator>
                        </div>
                    </div>

                    <hr class="my-4" />

                    <!-- Submit & Cancel Actions -->
                    <div class="d-flex justify-content-end gap-2">
                        <a href='<%= ResolveUrl("~/Products/ViewProducts.aspx") %>' class="btn btn-outline-secondary">
                            Cancel
                        </a>
                        <asp:Button ID="btnSaveProduct" runat="server" Text="Save Product" 
                            CssClass="btn btn-primary px-4 fw-semibold" ValidationGroup="vgProduct" OnClick="BtnSaveProduct_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="FooterScripts" runat="server">
</asp:Content>

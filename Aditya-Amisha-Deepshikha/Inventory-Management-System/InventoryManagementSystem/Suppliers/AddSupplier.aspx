<%@ Page Title="Add / Edit Supplier" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AddSupplier.aspx.cs" Inherits="InventoryManagementSystem.Suppliers.AddSupplier" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row justify-content-center">
        <div class="col-lg-7 col-md-9">
            <!-- Breadcrumb Navigation -->
            <nav aria-label="breadcrumb" class="mb-3">
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href='<%= ResolveUrl("~/Dashboard.aspx") %>'>Dashboard</a></li>
                    <li class="breadcrumb-item"><a href='<%= ResolveUrl("~/Suppliers/ViewSuppliers.aspx") %>'>Suppliers</a></li>
                    <li class="breadcrumb-item active" aria-current="page">
                        <asp:Literal ID="litBreadcrumbAction" runat="server">Add Supplier</asp:Literal>
                    </li>
                </ol>
            </nav>

            <div class="card-custom">
                <div class="card-header">
                    <h5>
                        <i class="bi bi-truck text-primary"></i> 
                        <asp:Literal ID="litFormTitle" runat="server">Register New Supplier</asp:Literal>
                    </h5>
                    <a href='<%= ResolveUrl("~/Suppliers/ViewSuppliers.aspx") %>' class="btn btn-sm btn-outline-secondary">
                        <i class="bi bi-arrow-left"></i> Back to Suppliers
                    </a>
                </div>
                <div class="card-body">
                    <!-- Notification Alert -->
                    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
                        <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
                        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
                    </asp:Panel>

                    <div class="row g-3">
                        <!-- Supplier Name -->
                        <div class="col-12">
                            <label class="form-label" for="txtSupplierName">Supplier / Company Name <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtSupplierName" runat="server" CssClass="form-control" placeholder="e.g. Apex Tech Solutions"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvSupplierName" runat="server" ControlToValidate="txtSupplierName"
                                ErrorMessage="Supplier name is required." CssClass="text-danger val-error" 
                                Display="Dynamic" ValidationGroup="vgSupplier"></asp:RequiredFieldValidator>
                        </div>

                        <!-- Contact Number -->
                        <div class="col-md-6">
                            <label class="form-label" for="txtContactNumber">Contact Number <span class="text-danger">*</span></label>
                            <div class="input-group">
                                <span class="input-group-text"><i class="bi bi-telephone"></i></span>
                                <asp:TextBox ID="txtContactNumber" runat="server" CssClass="form-control" placeholder="10-digit mobile number"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="rfvContactNumber" runat="server" ControlToValidate="txtContactNumber"
                                ErrorMessage="Contact number is required." CssClass="text-danger val-error" 
                                Display="Dynamic" ValidationGroup="vgSupplier"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revContactNumber" runat="server" ControlToValidate="txtContactNumber"
                                ValidationExpression="^[0-9]{10,15}$" ErrorMessage="Please enter a valid 10-15 digit phone number."
                                CssClass="text-danger val-error" Display="Dynamic" ValidationGroup="vgSupplier"></asp:RegularExpressionValidator>
                        </div>

                        <!-- Email Address -->
                        <div class="col-md-6">
                            <label class="form-label" for="txtEmail">Email Address <span class="text-danger">*</span></label>
                            <div class="input-group">
                                <span class="input-group-text"><i class="bi bi-envelope"></i></span>
                                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="supplier@example.com" TextMode="Email"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                                ErrorMessage="Email address is required." CssClass="text-danger val-error" 
                                Display="Dynamic" ValidationGroup="vgSupplier"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                                ValidationExpression="^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$" 
                                ErrorMessage="Please enter a valid email address."
                                CssClass="text-danger val-error" Display="Dynamic" ValidationGroup="vgSupplier"></asp:RegularExpressionValidator>
                        </div>

                        <!-- Physical Address -->
                        <div class="col-12">
                            <label class="form-label" for="txtAddress">Physical Address / Warehouse Location</label>
                            <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" 
                                placeholder="Enter office/warehouse address..."></asp:TextBox>
                        </div>
                    </div>

                    <hr class="my-4" />

                    <!-- Submit & Cancel Actions -->
                    <div class="d-flex justify-content-end gap-2">
                        <a href='<%= ResolveUrl("~/Suppliers/ViewSuppliers.aspx") %>' class="btn btn-outline-secondary">
                            Cancel
                        </a>
                        <asp:Button ID="btnSaveSupplier" runat="server" Text="Save Supplier" 
                            CssClass="btn btn-primary px-4 fw-semibold" ValidationGroup="vgSupplier" OnClick="BtnSaveSupplier_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="FooterScripts" runat="server">
</asp:Content>

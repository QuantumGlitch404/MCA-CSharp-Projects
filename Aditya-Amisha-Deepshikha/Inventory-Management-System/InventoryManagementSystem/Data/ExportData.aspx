<%@ Page Title="Export Data" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ExportData.aspx.cs" Inherits="InventoryManagementSystem.Data.ExportData" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .export-box {
            background: #ffffff;
            border-radius: 12px;
            border: 1px solid var(--border-color);
            padding: 1.5rem;
            box-shadow: var(--card-shadow);
            height: 100%;
            display: flex;
            flex-direction: column;
            justify-content: space-between;
        }
        .export-icon {
            width: 48px;
            height: 48px;
            border-radius: 10px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 1.5rem;
            margin-bottom: 1rem;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Header -->
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-4 gap-3">
        <div>
            <h3 class="fw-bold mb-1 text-dark">Data Export Center</h3>
            <p class="text-muted mb-0 small">Export live database tables to standard CSV format for external reporting, Excel audits, and backup archives.</p>
        </div>
        <div>
            <a href='<%= ResolveUrl("~/Data/ImportData.aspx") %>' class="btn btn-outline-secondary">
                <i class="bi bi-file-earmark-arrow-up me-1"></i> Data Import Utility
            </a>
        </div>
    </div>

    <!-- Alert Panel -->
    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-danger alert-dismissible fade show" role="alert">
        <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
    </asp:Panel>

    <!-- 5 Export Cards -->
    <div class="row g-4">
        <!-- 1. Products & Stock -->
        <div class="col-lg-4 col-md-6">
            <div class="export-box">
                <div>
                    <div class="export-icon bg-primary bg-opacity-10 text-primary">
                        <i class="bi bi-box-seam"></i>
                    </div>
                    <h5 class="fw-bold text-dark mb-1">Products &amp; Stock</h5>
                    <p class="text-muted small mb-3">
                        Export complete product catalog, categories, supplier IDs, unit costs, selling prices, physical quantities, and stock statuses.
                    </p>
                </div>
                <div>
                    <asp:Button ID="btnExportProducts" runat="server" Text="Download Products CSV" 
                        CssClass="btn btn-outline-primary w-100 fw-semibold" OnClick="BtnExportProducts_Click" />
                </div>
            </div>
        </div>

        <!-- 2. Sales History -->
        <div class="col-lg-4 col-md-6">
            <div class="export-box">
                <div>
                    <div class="export-icon bg-success bg-opacity-10 text-success">
                        <i class="bi bi-bag-check"></i>
                    </div>
                    <h5 class="fw-bold text-dark mb-1">Sales &amp; POS Records</h5>
                    <p class="text-muted small mb-3">
                        Export sales invoices, customer names, contact numbers, order dates, total amounts, and units sold.
                    </p>
                </div>
                <div>
                    <asp:Button ID="btnExportSales" runat="server" Text="Download Sales CSV" 
                        CssClass="btn btn-outline-success w-100 fw-semibold" OnClick="BtnExportSales_Click" />
                </div>
            </div>
        </div>

        <!-- 3. Purchases History -->
        <div class="col-lg-4 col-md-6">
            <div class="export-box">
                <div>
                    <div class="export-icon bg-info bg-opacity-10 text-info">
                        <i class="bi bi-cart-check"></i>
                    </div>
                    <h5 class="fw-bold text-dark mb-1">Purchases Procurement</h5>
                    <p class="text-muted small mb-3">
                        Export purchase orders, vendor supplier names, purchase dates, order totals, and line item remarks.
                    </p>
                </div>
                <div>
                    <asp:Button ID="btnExportPurchases" runat="server" Text="Download Purchases CSV" 
                        CssClass="btn btn-outline-info text-dark w-100 fw-semibold" OnClick="BtnExportPurchases_Click" />
                </div>
            </div>
        </div>

        <!-- 4. Suppliers Directory -->
        <div class="col-lg-4 col-md-6">
            <div class="export-box">
                <div>
                    <div class="export-icon bg-purple bg-opacity-10 text-purple">
                        <i class="bi bi-truck"></i>
                    </div>
                    <h5 class="fw-bold text-dark mb-1">Suppliers Directory</h5>
                    <p class="text-muted small mb-3">
                        Export vendor supplier directory, corporate contact numbers, business emails, and registered warehouse addresses.
                    </p>
                </div>
                <div>
                    <asp:Button ID="btnExportSuppliers" runat="server" Text="Download Suppliers CSV" 
                        CssClass="btn btn-outline-secondary w-100 fw-semibold" OnClick="BtnExportSuppliers_Click" />
                </div>
            </div>
        </div>

        <!-- 5. Payments & Receipts Ledger -->
        <div class="col-lg-4 col-md-6">
            <div class="export-box">
                <div>
                    <div class="export-icon bg-warning bg-opacity-10 text-warning">
                        <i class="bi bi-receipt"></i>
                    </div>
                    <h5 class="fw-bold text-dark mb-1">Payments &amp; Receipts</h5>
                    <p class="text-muted small mb-3">
                        Export payment gateway receipts, transaction IDs, payment methods, customer details, timestamps, and settlement status.
                    </p>
                </div>
                <div>
                    <asp:Button ID="btnExportPayments" runat="server" Text="Download Receipts CSV" 
                        CssClass="btn btn-outline-warning text-dark w-100 fw-semibold" OnClick="BtnExportPayments_Click" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>

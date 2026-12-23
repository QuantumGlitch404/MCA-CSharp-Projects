<%@ Page Title="Import Data" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ImportData.aspx.cs" Inherits="InventoryManagementSystem.Data.ImportData" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Header -->
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-4 gap-3">
        <div>
            <h3 class="fw-bold mb-1 text-dark">Data Import Utility</h3>
            <p class="text-muted mb-0 small">Bulk import Products and Suppliers using standard CSV files with transactional verification.</p>
        </div>
        <div class="d-flex gap-2">
            <asp:LinkButton ID="btnDownloadTemplate" runat="server" CssClass="btn btn-outline-secondary btn-sm" OnClick="BtnDownloadTemplate_Click">
                <i class="bi bi-filetype-csv me-1"></i> Download Sample CSV Template
            </asp:LinkButton>
            <a href='<%= ResolveUrl("~/Data/ExportData.aspx") %>' class="btn btn-outline-primary btn-sm">
                <i class="bi bi-file-earmark-arrow-down me-1"></i> Go to Export Data
            </a>
        </div>
    </div>

    <!-- Alert Notifications -->
    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
        <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
    </asp:Panel>

    <div class="row g-4">
        <!-- Import Upload Form -->
        <div class="col-lg-6">
            <div class="card-custom">
                <div class="card-header">
                    <h5><i class="bi bi-cloud-arrow-up-fill text-primary"></i> Upload CSV File</h5>
                </div>
                <div class="card-body p-4">
                    <div class="mb-3">
                        <label class="form-label" for="ddlImportTarget">Select Data Entity to Import <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddlImportTarget" runat="server" CssClass="form-select">
                            <asp:ListItem Value="Products">Products Catalog (Name, Category, SupplierID, PurchasePrice, SellingPrice, Quantity, MinimumStock)</asp:ListItem>
                            <asp:ListItem Value="Suppliers">Suppliers Directory (SupplierName, ContactNumber, Email, Address)</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="mb-4">
                        <label class="form-label" for="fuCsvFile">Choose CSV File (.csv) <span class="text-danger">*</span></label>
                        <asp:FileUpload ID="fuCsvFile" runat="server" CssClass="form-control" />
                        <div class="small text-muted mt-1">UTF-8 encoded comma-separated file (Max 5MB).</div>
                    </div>

                    <div class="p-3 bg-light rounded-3 mb-4 small">
                        <div class="fw-bold text-dark mb-1"><i class="bi bi-info-circle-fill text-primary me-1"></i> Import Rules:</div>
                        <ul class="mb-0 ps-3 text-muted">
                            <li>First row must contain the exact column headers.</li>
                            <li>Products require an existing numeric <code>SupplierID</code>.</li>
                            <li>Duplicate product or supplier names will be skipped automatically.</li>
                        </ul>
                    </div>

                    <asp:Button ID="btnStartImport" runat="server" Text="Validate &amp; Import Data" CssClass="btn btn-primary fw-semibold px-4" OnClick="BtnStartImport_Click" />
                </div>
            </div>
        </div>

        <!-- Import Summary / Log Results -->
        <div class="col-lg-6">
            <div class="card-custom">
                <div class="card-header">
                    <h5><i class="bi bi-clipboard-check text-success"></i> Import Results Summary</h5>
                </div>
                <div class="card-body p-4">
                    <asp:Panel ID="pnlResults" runat="server" Visible="false">
                        <div class="row g-2 mb-3 text-center">
                            <div class="col-4">
                                <div class="p-2 bg-light rounded">
                                    <div class="small text-muted">Total Rows</div>
                                    <h4 class="fw-bold mb-0 text-dark"><asp:Literal ID="litTotalRows" runat="server">0</asp:Literal></h4>
                                </div>
                            </div>
                            <div class="col-4">
                                <div class="p-2 bg-success bg-opacity-10 rounded">
                                    <div class="small text-success fw-semibold">Imported</div>
                                    <h4 class="fw-bold mb-0 text-success"><asp:Literal ID="litSuccessRows" runat="server">0</asp:Literal></h4>
                                </div>
                            </div>
                            <div class="col-4">
                                <div class="p-2 bg-warning bg-opacity-10 rounded">
                                    <div class="small text-warning fw-semibold">Skipped / Dups</div>
                                    <h4 class="fw-bold mb-0 text-warning"><asp:Literal ID="litSkippedRows" runat="server">0</asp:Literal></h4>
                                </div>
                            </div>
                        </div>

                        <h6 class="fw-bold text-dark mb-2">Import Audit Log:</h6>
                        <asp:TextBox ID="txtImportLog" runat="server" CssClass="form-control font-monospace small bg-light" TextMode="MultiLine" Rows="8" ReadOnly="true"></asp:TextBox>
                    </asp:Panel>

                    <asp:Panel ID="pnlNoImportYet" runat="server" CssClass="text-center py-5 text-muted">
                        <i class="bi bi-file-earmark-arrow-up fs-1 text-secondary opacity-50 d-block mb-2"></i>
                        <h6 class="fw-semibold">No active import job</h6>
                        <p class="small mb-0">Select your CSV file and click "Validate &amp; Import Data".</p>
                    </asp:Panel>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

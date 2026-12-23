<%@ Page Title="System Settings" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Settings.aspx.cs" Inherits="InventoryManagementSystem.Settings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .settings-card {
            background: #ffffff;
            border-radius: 12px;
            border: 1px solid var(--border-color);
            box-shadow: var(--card-shadow);
            margin-bottom: 1.5rem;
        }
        .status-pill {
            font-size: 0.75rem;
            font-weight: 700;
            padding: 0.25rem 0.65rem;
            border-radius: 20px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Header -->
    <div class="d-flex justify-content-between align-items-center mb-4">
        <div>
            <h3 class="fw-bold mb-1 text-dark">System Settings &amp; Integrations</h3>
            <p class="text-muted mb-0 small">Review runtime architecture, security policies, API integrations, and payment gateway configuration.</p>
        </div>
        <div>
            <span class="badge bg-success bg-opacity-10 text-success border border-success border-opacity-25 px-3 py-2 rounded-pill">
                <i class="bi bi-check-circle-fill me-1"></i> System Healthy &amp; Connected
            </span>
        </div>
    </div>

    <!-- Alert Panel -->
    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
        <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
    </asp:Panel>

    <div class="row g-4">
        <!-- Column 1: Core System & Database -->
        <div class="col-lg-6">
            <!-- App Stack Architecture -->
            <div class="settings-card">
                <div class="card-header bg-white py-3 px-4 border-bottom">
                    <h5 class="mb-0 fw-bold text-dark"><i class="bi bi-stack text-primary me-2"></i>Technology Stack &amp; Runtime</h5>
                </div>
                <div class="card-body p-4">
                    <div class="d-flex justify-content-between py-2 border-bottom">
                        <span class="text-muted">Application Framework:</span>
                        <strong class="text-dark">ASP.NET Web Forms (.NET Framework 4.8)</strong>
                    </div>
                    <div class="d-flex justify-content-between py-2 border-bottom">
                        <span class="text-muted">Programming Language:</span>
                        <strong class="text-dark">C# 7.3 / 8.0</strong>
                    </div>
                    <div class="d-flex justify-content-between py-2 border-bottom">
                        <span class="text-muted">Database Engine:</span>
                        <strong class="text-dark">Microsoft SQL Server (LocalDB / Express)</strong>
                    </div>
                    <div class="d-flex justify-content-between py-2 border-bottom">
                        <span class="text-muted">Data Access Layer:</span>
                        <strong class="text-dark">ADO.NET with Parameterized SQL &amp; Transactions</strong>
                    </div>
                    <div class="d-flex justify-content-between py-2">
                        <span class="text-muted">UI / Presentation:</span>
                        <strong class="text-dark">Bootstrap 5, Chart.js, Bootstrap Icons</strong>
                    </div>
                </div>
            </div>

            <!-- Database Connection Status -->
            <div class="settings-card">
                <div class="card-header bg-white py-3 px-4 border-bottom d-flex justify-content-between align-items-center">
                    <h5 class="mb-0 fw-bold text-dark"><i class="bi bi-database text-success me-2"></i>Database Connection</h5>
                    <asp:Label ID="lblDbStatusBadge" runat="server" CssClass="status-pill bg-success text-white">ONLINE</asp:Label>
                </div>
                <div class="card-body p-4">
                    <div class="mb-3">
                        <label class="form-label small text-muted mb-1">Active Target Database:</label>
                        <div class="font-monospace p-2 bg-light rounded text-dark small border">InventoryDB</div>
                    </div>
                    <div class="mb-3">
                        <label class="form-label small text-muted mb-1">Target Server Instance:</label>
                        <div class="font-monospace p-2 bg-light rounded text-dark small border">(localdb)\MSSQLLocalDB</div>
                    </div>
                    <asp:Button ID="btnTestDbConnection" runat="server" Text="Test Live Database Connection" CssClass="btn btn-outline-success btn-sm fw-semibold" OnClick="BtnTestDbConnection_Click" />
                </div>
            </div>

            <!-- In-App Notification Configuration -->
            <div class="settings-card">
                <div class="card-header bg-white py-3 px-4 border-bottom">
                    <h5 class="mb-0 fw-bold text-dark"><i class="bi bi-bell-fill text-warning me-2"></i>In-App Notification Engine</h5>
                </div>
                <div class="card-body p-4">
                    <p class="text-muted small">Notifications are recorded directly in SQL Server table <code>dbo.Notifications</code> upon critical inventory and financial actions.</p>
                    <div class="d-flex justify-content-between py-1 border-bottom small">
                        <span>Low Stock / Out of Stock Triggers:</span>
                        <span class="badge bg-success">ACTIVE</span>
                    </div>
                    <div class="d-flex justify-content-between py-1 border-bottom small">
                        <span>New Purchases &amp; Sales Alerts:</span>
                        <span class="badge bg-success">ACTIVE</span>
                    </div>
                    <div class="d-flex justify-content-between py-1 border-bottom small">
                        <span>Razorpay Payment Alerts:</span>
                        <span class="badge bg-success">ACTIVE</span>
                    </div>
                    <div class="d-flex justify-content-between py-1 small">
                        <span>Support Ticket Activity:</span>
                        <span class="badge bg-success">ACTIVE</span>
                    </div>
                </div>
            </div>
        </div>

        <!-- Column 2: Security & API Integrations -->
        <div class="col-lg-6">
            <!-- Security & Authentication Policies -->
            <div class="settings-card">
                <div class="card-header bg-white py-3 px-4 border-bottom">
                    <h5 class="mb-0 fw-bold text-dark"><i class="bi bi-shield-lock-fill text-danger me-2"></i>Security &amp; Authentication</h5>
                </div>
                <div class="card-body p-4">
                    <div class="d-flex justify-content-between py-2 border-bottom">
                        <span class="text-muted">Password Encryption:</span>
                        <strong class="text-dark">SHA-256 Cryptographic Hash</strong>
                    </div>
                    <div class="d-flex justify-content-between py-2 border-bottom">
                        <span class="text-muted">Session Management:</span>
                        <strong class="text-dark">In-Process, 60-Minute Sliding Timeout</strong>
                    </div>
                    <div class="d-flex justify-content-between py-2 border-bottom">
                        <span class="text-muted">Two-Factor Authentication:</span>
                        <strong class="text-dark">Email 6-digit OTP (5 Min Expiry, 5 Max Attempts)</strong>
                    </div>
                    <div class="d-flex justify-content-between py-2">
                        <span class="text-muted">Google OpenID Connect:</span>
                        <strong class="text-dark">Google Identity Services (Server Token Verified)</strong>
                    </div>
                </div>
            </div>

            <!-- JWT API Configuration -->
            <div class="settings-card">
                <div class="card-header bg-white py-3 px-4 border-bottom d-flex justify-content-between align-items-center">
                    <h5 class="mb-0 fw-bold text-dark"><i class="bi bi-key-fill text-primary me-2"></i>JWT REST API Authentication</h5>
                    <span class="status-pill bg-primary text-white">ENABLED</span>
                </div>
                <div class="card-body p-4">
                    <div class="d-flex justify-content-between py-1 border-bottom small">
                        <span class="text-muted">Algorithm:</span>
                        <strong class="text-dark">HMAC-SHA256 (HS256)</strong>
                    </div>
                    <div class="d-flex justify-content-between py-1 border-bottom small">
                        <span class="text-muted">Token Lifespan:</span>
                        <strong class="text-dark">60 Minutes</strong>
                    </div>
                    <div class="d-flex justify-content-between py-1 border-bottom small">
                        <span class="text-muted">Issuer (iss):</span>
                        <strong class="text-dark"><asp:Literal ID="litJwtIssuer" runat="server">InventoryProAuth</asp:Literal></strong>
                    </div>
                    <div class="d-flex justify-content-between py-1 small">
                        <span class="text-muted">Protected API Endpoint:</span>
                        <code class="text-primary">/Api/InventoryApi.ashx</code>
                    </div>
                </div>
            </div>

            <!-- Razorpay Payment Gateway Settings -->
            <div class="settings-card">
                <div class="card-header bg-white py-3 px-4 border-bottom d-flex justify-content-between align-items-center">
                    <h5 class="mb-0 fw-bold text-dark"><i class="bi bi-credit-card-2-front text-info me-2"></i>Razorpay Gateway Integration</h5>
                    <span class="status-pill bg-info text-dark">TEST MODE</span>
                </div>
                <div class="card-body p-4">
                    <div class="d-flex justify-content-between py-1 border-bottom small">
                        <span class="text-muted">Gateway Mode:</span>
                        <strong class="text-primary">TEST (Sandbox)</strong>
                    </div>
                    <div class="d-flex justify-content-between py-1 border-bottom small">
                        <span class="text-muted">Server Verification:</span>
                        <strong class="text-success"><i class="bi bi-shield-check"></i> HMAC-SHA256 Verified</strong>
                    </div>
                    <div class="d-flex justify-content-between py-1 border-bottom small">
                        <span class="text-muted">Key ID (Masked):</span>
                        <strong class="font-monospace text-dark"><asp:Literal ID="litRazorpayKeyMasked" runat="server">rzp_test_***</asp:Literal></strong>
                    </div>
                    <div class="d-flex justify-content-between py-1 small">
                        <span class="text-muted">Replay Attack Prevention:</span>
                        <strong class="text-success"><i class="bi bi-check-circle"></i> Duplicate Txn Check Active</strong>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

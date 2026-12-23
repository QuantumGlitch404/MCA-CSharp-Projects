<%@ Page Title="Payment Management" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PaymentManagement.aspx.cs" Inherits="InventoryManagementSystem.Payments.PaymentManagement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <!-- Razorpay Checkout Script -->
    <script src="https://checkout.razorpay.com/v1/checkout.js"></script>
    <!-- Dynamic UPI QR Code Generator -->
    <script src="https://cdn.jsdelivr.net/npm/qrcodejs@1.0.0/qrcode.min.js"></script>
    <style>
        .pay-stat-card {
            border-radius: 12px;
            background: #ffffff;
            border: 1px solid var(--border-color);
            padding: 1.25rem;
            box-shadow: var(--card-shadow);
        }
        .upi-checkout-header {
            background: linear-gradient(135deg, #0f766e 0%, #115e59 100%);
            color: #ffffff;
            padding: 1.2rem 1.5rem;
        }
        .upi-qr-frame {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            padding: 12px;
            background: #ffffff;
            border: 2px solid #e2e8f0;
            border-radius: 14px;
            min-width: 224px;
            min-height: 224px;
        }
        .rzp-checkout-header {
            background: linear-gradient(135deg, #1d4ed8 0%, #1e3a8a 100%);
            color: #ffffff;
            padding: 1.25rem 1.5rem;
            border-top-left-radius: 12px;
            border-top-right-radius: 12px;
        }
        .rzp-method-pill {
            border: 1.5px solid #e2e8f0;
            border-radius: 10px;
            padding: 0.65rem 0.75rem;
            cursor: pointer;
            transition: all 0.15s ease;
            background: #ffffff;
            text-align: center;
            font-size: 0.85rem;
            font-weight: 600;
            color: #334155;
        }
        .rzp-method-pill.active,
        .rzp-method-pill:hover {
            border-color: #1d4ed8;
            background: #eff6ff;
            color: #1d4ed8;
        }
        .rzp-bank-btn {
            border: 1px solid #cbd5e1;
            border-radius: 8px;
            padding: 0.5rem;
            background: #ffffff;
            font-size: 0.82rem;
            font-weight: 600;
            color: #1e293b;
            cursor: pointer;
            transition: all 0.15s ease;
        }
        .rzp-bank-btn.active {
            border-color: #1d4ed8;
            background: #eff6ff;
            color: #1d4ed8;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Hidden Fields for Razorpay Processing -->
    <asp:HiddenField ID="hfRazorpayOrderId" runat="server" />
    <asp:HiddenField ID="hfRazorpayPaymentId" runat="server" />
    <asp:HiddenField ID="hfRazorpaySignature" runat="server" />
    <asp:HiddenField ID="hfPaymentOutcome" runat="server" Value="Success" />
    <asp:HiddenField ID="hfSelectedMethod" runat="server" Value="Razorpay UPI" />
    <asp:Button ID="btnProcessVerifiedPayment" runat="server" OnClick="BtnProcessVerifiedPayment_Click"
        UseSubmitBehavior="false" CausesValidation="false" Style="display: none;" />

    <!-- Page Header & Action Buttons -->
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-4 gap-3">
        <div>
            <h3 class="fw-bold mb-1 text-dark">Payment Management &amp; Gateway</h3>
            <p class="text-muted mb-0 small">Secure Razorpay payment processing (Test Mode), server-side HMAC-SHA256 signature verification, and automatic receipts.</p>
        </div>
        <div class="d-flex flex-wrap gap-2">
            <button type="button" class="btn btn-primary fw-semibold" data-bs-toggle="modal" data-bs-target="#newPaymentModal">
                <i class="bi bi-credit-card-2-front-fill me-1"></i> Collect New Payment
            </button>
            <a href='<%= ResolveUrl("~/Payments/Receipts.aspx") %>' class="btn btn-outline-secondary">
                <i class="bi bi-receipt-cutoff me-1"></i> View All Receipts
            </a>
        </div>
    </div>

    <!-- Alert Notifications -->
    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
        <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
    </asp:Panel>

    <!-- Payment Gateway Mode Indicator -->
    <div class="alert alert-success border-success border-opacity-25 d-flex flex-wrap align-items-center justify-content-between mb-4 py-2 gap-2">
        <div class="d-flex align-items-center gap-2">
            <i class="bi bi-qr-code-scan fs-5 text-success"></i>
            <div>
                <strong>Direct Bank UPI Active (0% Fee):</strong> Instant payments settle directly to <strong><%= MerchantUpiName %></strong> (<code><%= MerchantUpiId %></code>). Razorpay Sandbox also available.
            </div>
        </div>
        <span class="badge bg-success px-3 py-1">DIRECT UPI LIVE</span>
    </div>

    <!-- 4 KPI Metrics -->
    <div class="row g-3 mb-4">
        <div class="col-md-3 col-sm-6">
            <div class="pay-stat-card">
                <div class="small text-muted text-uppercase fw-semibold mb-1">Total Settled</div>
                <div class="fs-4 fw-bold text-success"><asp:Label ID="lblTotalSettled" runat="server">&#8377;0.00</asp:Label></div>
                <div class="small text-muted mt-1">Verified payments</div>
            </div>
        </div>
        <div class="col-md-3 col-sm-6">
            <div class="pay-stat-card">
                <div class="small text-muted text-uppercase fw-semibold mb-1">Total Transactions</div>
                <div class="fs-4 fw-bold text-dark"><asp:Label ID="lblTotalCount" runat="server">0</asp:Label></div>
                <div class="small text-muted mt-1">Processed orders</div>
            </div>
        </div>
        <div class="col-md-3 col-sm-6">
            <div class="pay-stat-card">
                <div class="small text-muted text-uppercase fw-semibold mb-1">Success Rate</div>
                <div class="fs-4 fw-bold text-primary"><asp:Label ID="lblSuccessRate" runat="server">100%</asp:Label></div>
                <div class="small text-muted mt-1">Verified settlements</div>
            </div>
        </div>
        <div class="col-md-3 col-sm-6">
            <div class="pay-stat-card">
                <div class="small text-muted text-uppercase fw-semibold mb-1">Active Gateway</div>
                <div class="fs-4 fw-bold text-info">Razorpay</div>
                <div class="small text-muted mt-1">API v1 / Checkout.js</div>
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
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search receipt, customer, transaction ID..."></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3">
                    <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="form-select form-select-sm" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged">
                        <asp:ListItem Value="All">All Statuses</asp:ListItem>
                        <asp:ListItem Value="Success">Successful Only</asp:ListItem>
                        <asp:ListItem Value="Failed">Failed Only</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-md-3">
                    <asp:DropDownList ID="ddlMethodFilter" runat="server" CssClass="form-select form-select-sm" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged">
                        <asp:ListItem Value="All">All Methods</asp:ListItem>
                        <asp:ListItem Value="Direct UPI">Direct UPI (Bank)</asp:ListItem>
                        <asp:ListItem Value="Razorpay">Razorpay Gateway</asp:ListItem>
                        <asp:ListItem Value="Razorpay UPI">Razorpay UPI</asp:ListItem>
                        <asp:ListItem Value="Razorpay Card">Razorpay Card</asp:ListItem>
                        <asp:ListItem Value="Razorpay NetBanking">Razorpay NetBanking</asp:ListItem>
                        <asp:ListItem Value="Cash">Cash</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-md-2 d-grid">
                    <asp:Button ID="btnSearch" runat="server" Text="Filter Records" CssClass="btn btn-sm btn-outline-secondary" OnClick="BtnSearch_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- Transactions Table -->
    <div class="card-custom">
        <div class="card-header">
            <h5><i class="bi bi-journal-check text-primary"></i> Payment Transaction History</h5>
        </div>
        <div class="card-body p-0">
            <div class="table-custom-wrapper">
                <asp:GridView ID="gvPayments" runat="server" AutoGenerateColumns="False" 
                    CssClass="table table-custom mb-0" EmptyDataText="No payment transactions recorded yet."
                    GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="ReceiptNumber" HeaderText="Receipt #" ItemStyle-CssClass="fw-bold" />
                        <asp:BoundField DataField="TransactionId" HeaderText="Payment ID" ItemStyle-CssClass="text-muted small font-monospace" />
                        <asp:BoundField DataField="CustomerName" HeaderText="Customer" ItemStyle-CssClass="fw-semibold" />
                        <asp:BoundField DataField="CustomerContact" HeaderText="Contact" />
                        <asp:BoundField DataField="PaymentDate" HeaderText="Date" DataFormatString="{0:dd MMM yyyy, hh:mm tt}" />
                        <asp:BoundField DataField="PaymentMethod" HeaderText="Method" />
                        <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="&#8377;{0:N2}" ItemStyle-CssClass="fw-bold text-success text-end" HeaderStyle-CssClass="text-end" />
                        <asp:TemplateField HeaderText="Status" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
                            <ItemTemplate>
                                <span class='<%# Eval("PaymentStatus").ToString() == "Success" ? "badge bg-success" : "badge bg-danger" %>'>
                                    <%# Eval("PaymentStatus") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Actions" HeaderStyle-CssClass="text-end" ItemStyle-CssClass="text-end">
                            <ItemTemplate>
                                <a href='<%# ResolveUrl("~/Payments/ViewReceipt.aspx?id=" + Eval("PaymentID")) %>' class="btn btn-xs btn-outline-primary py-1 px-2 small">
                                    <i class="bi bi-receipt"></i> Receipt
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>

    <!-- Modal 1: Collect New Payment Details -->
    <div class="modal fade" id="newPaymentModal" tabindex="-1" aria-labelledby="newPaymentModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content border-0 shadow-lg">
                <div class="modal-header bg-light">
                    <h5 class="modal-title fw-bold" id="newPaymentModalLabel">
                        <i class="bi bi-credit-card-2-front text-primary me-2"></i>Collect Payment (Razorpay)
                    </h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body p-4">
                    <div id="modalValidationErr" class="alert alert-danger py-2 small" style="display: none;"></div>

                    <!-- Optional: Quick-fill from existing POS Sale Invoice -->
                    <div class="mb-3">
                        <label class="form-label small text-muted" for="ddlLinkSale">Link to Existing Sale Invoice (Optional)</label>
                        <asp:DropDownList ID="ddlLinkSale" runat="server" CssClass="form-select form-select-sm" onchange="autoFillFromSale(this)">
                        </asp:DropDownList>
                    </div>

                    <div class="mb-3">
                        <label class="form-label" for="modalCustomerName">Customer Name <span class="text-danger">*</span></label>
                        <asp:TextBox ID="modalCustomerName" runat="server" CssClass="form-control" placeholder="Enter customer name"></asp:TextBox>
                    </div>

                    <div class="row g-2 mb-3">
                        <div class="col-6">
                            <label class="form-label" for="modalCustomerEmail">Customer Email</label>
                            <asp:TextBox ID="modalCustomerEmail" runat="server" CssClass="form-control" TextMode="Email" placeholder="customer@example.com"></asp:TextBox>
                        </div>
                        <div class="col-6">
                            <label class="form-label" for="modalCustomerContact">Contact Phone</label>
                            <asp:TextBox ID="modalCustomerContact" runat="server" CssClass="form-control" placeholder="9876543210"></asp:TextBox>
                        </div>
                    </div>

                    <div class="mb-3">
                        <label class="form-label" for="modalAmount">Payment Amount (&#8377;) <span class="text-danger">*</span></label>
                        <div class="input-group">
                            <span class="input-group-text bg-light">&#8377;</span>
                            <asp:TextBox ID="modalAmount" runat="server" CssClass="form-control" placeholder="1000.00"></asp:TextBox>
                        </div>
                    </div>

                    <div class="mb-3">
                        <label class="form-label" for="modalPaymentMethod">Payment Method</label>
                        <asp:DropDownList ID="modalPaymentMethod" runat="server" CssClass="form-select">
                            <asp:ListItem Value="Direct UPI" Selected="True">Direct UPI QR (Instant Bank, 0% Fee)</asp:ListItem>
                            <asp:ListItem Value="Razorpay UPI">Razorpay UPI (Test Mode)</asp:ListItem>
                            <asp:ListItem Value="Razorpay Card">Razorpay Credit/Debit Card (Test Mode)</asp:ListItem>
                            <asp:ListItem Value="Razorpay NetBanking">Razorpay NetBanking (Test Mode)</asp:ListItem>
                            <asp:ListItem Value="Cash">Cash / Direct Bank Transfer</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="mb-2">
                        <label class="form-label" for="modalNotes">Remarks / Invoice Reference</label>
                        <asp:TextBox ID="modalNotes" runat="server" CssClass="form-control" placeholder="Optional notes"></asp:TextBox>
                    </div>
                </div>
                <div class="modal-footer bg-light">
                    <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cancel</button>
                    <button type="button" class="btn btn-primary fw-semibold" onclick="initiateRazorpayPayment();">
                        <i class="bi bi-shield-check me-1"></i> Proceed to Checkout
                    </button>
                </div>
            </div>
        </div>
    </div>

    <!-- Modal 2: Interactive Razorpay Sandbox Checkout UI (Test Mode) -->
    <div class="modal fade" id="razorpaySandboxModal" data-bs-backdrop="static" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered" style="max-width: 440px;">
            <div class="modal-content border-0 shadow-lg" style="border-radius: 12px; overflow: hidden;">
                <div class="rzp-checkout-header">
                    <div class="d-flex justify-content-between align-items-start">
                        <div>
                            <div class="small text-white-50 text-uppercase fw-semibold" style="letter-spacing: 0.05em;">Razorpay Trusted Checkout &bull; Test Mode</div>
                            <h5 class="fw-bold mb-0 mt-1">Inventory Pro</h5>
                            <div class="small text-white-50 mt-1" id="rzpDisplayOrderId">Order: order_...</div>
                        </div>
                        <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="mt-3 pt-2 border-top border-white border-opacity-25 d-flex justify-content-between align-items-baseline">
                        <span class="small text-white-50" id="rzpDisplayCustomer">Customer</span>
                        <span class="fs-4 fw-bold" id="rzpDisplayAmount">&#8377;0.00</span>
                    </div>
                </div>

                <div class="modal-body p-4" id="rzpCheckoutBody">
                    <!-- Payment Method Selector -->
                    <div class="small fw-bold text-muted text-uppercase mb-2">Choose Payment Method</div>
                    <div class="row g-2 mb-3">
                        <div class="col-4">
                            <div class="rzp-method-pill active" id="pillUPI" onclick="selectSandboxMethod('Razorpay UPI')">
                                <i class="bi bi-qr-code d-block fs-5 mb-1"></i>UPI
                            </div>
                        </div>
                        <div class="col-4">
                            <div class="rzp-method-pill" id="pillCard" onclick="selectSandboxMethod('Razorpay Card')">
                                <i class="bi bi-credit-card d-block fs-5 mb-1"></i>Card
                            </div>
                        </div>
                        <div class="col-4">
                            <div class="rzp-method-pill" id="pillNet" onclick="selectSandboxMethod('Razorpay NetBanking')">
                                <i class="bi bi-bank d-block fs-5 mb-1"></i>NetBanking
                            </div>
                        </div>
                    </div>

                    <!-- UPI Details Panel -->
                    <div id="panelUPI" class="mb-3">
                        <label class="form-label small fw-semibold">UPI ID / VPA</label>
                        <input type="text" class="form-control form-control-sm" id="sandboxUpiId" value="success@razorpay" placeholder="yourname@upi" />
                        <div class="small text-muted mt-1">Test VPA: <code>success@razorpay</code> (GPay, PhonePe, Paytm)</div>
                    </div>

                    <!-- Card Details Panel (Non-sensitive test display only - never stored) -->
                    <div id="panelCard" class="mb-3" style="display: none;">
                        <div class="p-2 bg-light rounded border small">
                            <div class="fw-semibold text-dark"><i class="bi bi-credit-card-2-back text-primary me-1"></i> Razorpay Test Visa Card</div>
                            <div class="text-muted mt-1">Card ending in <strong>**** 1111</strong> &bull; Valid Thru <strong>12/29</strong></div>
                            <div class="text-muted" style="font-size: 0.72rem;">Card credentials are never stored in the application database.</div>
                        </div>
                    </div>

                    <!-- NetBanking Panel -->
                    <div id="panelNet" class="mb-3" style="display: none;">
                        <label class="form-label small fw-semibold">Select Bank</label>
                        <div class="row g-2">
                            <div class="col-6"><button type="button" class="rzp-bank-btn active w-100" onclick="selectBank(this)">SBI Bank</button></div>
                            <div class="col-6"><button type="button" class="rzp-bank-btn w-100" onclick="selectBank(this)">HDFC Bank</button></div>
                            <div class="col-6"><button type="button" class="rzp-bank-btn w-100" onclick="selectBank(this)">ICICI Bank</button></div>
                            <div class="col-6"><button type="button" class="rzp-bank-btn w-100" onclick="selectBank(this)">Axis Bank</button></div>
                        </div>
                    </div>

                    <!-- Action Buttons -->
                    <div class="d-grid gap-2 mt-4">
                        <button type="button" class="btn btn-primary fw-semibold py-2" onclick="completeSandboxPayment('Success');">
                            <i class="bi bi-lock-fill me-1"></i> Authorize &amp; Pay <span id="rzpPayBtnAmt">&#8377;0.00</span>
                        </button>
                        <button type="button" class="btn btn-outline-danger btn-sm" onclick="completeSandboxPayment('Failed');">
                            <i class="bi bi-x-circle me-1"></i> Simulate Payment Failure (Test)
                        </button>
                    </div>
                </div>

                <!-- Processing Spinner View -->
                <div class="modal-body p-5 text-center" id="rzpProcessingBody" style="display: none;">
                    <div class="spinner-border text-primary mb-3" role="status" style="width: 3rem; height: 3rem;"></div>
                    <h6 class="fw-bold text-dark mb-1">Verifying Transaction...</h6>
                    <p class="small text-muted mb-0">Validating server-side HMAC-SHA256 signature &amp; generating receipt</p>
                </div>
            </div>
        </div>
    </div>

    <!-- Modal 3: Direct Bank UPI QR Payment Modal (0% Fee Instant Bank Settlement) -->
    <div class="modal fade" id="directUpiModal" data-bs-backdrop="static" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered" style="max-width: 440px;">
            <div class="modal-content border-0 shadow-lg" style="border-radius: 14px; overflow: hidden;">
                <div class="upi-checkout-header">
                    <div class="d-flex justify-content-between align-items-start">
                        <div>
                            <div class="small text-white-50 text-uppercase fw-semibold" style="letter-spacing: 0.05em;">Scan &amp; Pay via Any UPI App</div>
                            <h5 class="fw-bold mb-0 mt-1"><%= MerchantUpiName %></h5>
                            <div class="small text-white-50 mt-1">GPay &bull; PhonePe &bull; Paytm &bull; Navi</div>
                        </div>
                        <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="mt-3 pt-2 border-top border-white border-opacity-25 d-flex justify-content-between align-items-baseline">
                        <span class="small text-white-50" id="upiDisplayCustomer">Customer</span>
                        <span class="fs-4 fw-bold" id="upiDisplayAmount">&#8377;0.00</span>
                    </div>
                </div>

                <div class="modal-body p-4 text-center">
                    <div id="upiModalErr" class="alert alert-danger py-2 small text-start" style="display: none;"></div>

                    <!-- Dynamic Amount QR Container -->
                    <div id="dynamicQrWrap">
                        <div class="upi-qr-frame mb-2">
                            <div id="dynamicUpiQrCode"></div>
                        </div>
                        <div class="small text-success fw-semibold mb-1">
                            <i class="bi bi-check-circle-fill me-1"></i>Exact amount auto-filled on scan
                        </div>
                    </div>

                    <!-- Static Official Navi QR Container (for large amounts > &#8377;2,000 if any UPI app caps dynamic QR) -->
                    <div id="staticQrWrap" style="display: none;">
                        <div class="upi-qr-frame mb-2 p-2">
                            <img src='<%= ResolveUrl("~/Content/images/merchant-upi-qr.jpg") %>' alt="Official Merchant UPI QR" style="max-width: 230px; border-radius: 8px;" onerror="this.style.display='none'; document.getElementById('staticQrMissingNote').style.display='block';" />
                            <div id="staticQrMissingNote" class="text-muted small py-4 px-2" style="display: none;">
                                Add your local QR image at <code>Content/images/merchant-upi-qr.jpg</code> to display a static QR code.
                            </div>
                        </div>
                        <div class="small text-muted mb-1">Official Navi QR &bull; Enter exact amount in your UPI app</div>
                    </div>

                    <!-- QR Mode Toggle -->
                    <div class="mb-3">
                        <button type="button" class="btn btn-link btn-sm text-decoration-none p-0" id="btnToggleQrMode" onclick="toggleUpiQrMode();">
                            <i class="bi bi-arrow-repeat me-1"></i>Switch to Official Navi QR (for amounts &gt; &#8377;2,000)
                        </button>
                    </div>

                    <!-- UPI ID with 1-Click Copy -->
                    <div class="d-flex align-items-center justify-content-between bg-light border rounded-3 px-3 py-2 mb-3">
                        <div class="text-start">
                            <div class="text-muted" style="font-size: 0.7rem;">UPI ID (Direct to Bank)</div>
                            <strong class="text-dark font-monospace small" id="merchantUpiText"><%= MerchantUpiId %></strong>
                        </div>
                        <button type="button" class="btn btn-sm btn-outline-secondary" id="btnCopyUpi" onclick="copyMerchantUpiId();">
                            <i class="bi bi-clipboard me-1"></i>Copy
                        </button>
                    </div>

                    <!-- UTR Reference Confirmation -->
                    <div class="text-start mb-3">
                        <label class="form-label small fw-bold text-dark" for="txtDirectUpiUtr">
                            Enter UPI Transaction / UTR Number <span class="text-danger">*</span>
                        </label>
                        <input type="text" class="form-control" id="txtDirectUpiUtr" placeholder="e.g. 432219847210 (12-digit UTR)" maxlength="40" />
                        <div class="text-muted mt-1" style="font-size: 0.75rem;">
                            Confirm payment received in your Navi/Bank app, then enter the UTR number to generate the paid receipt.
                        </div>
                    </div>

                    <div class="d-grid gap-2">
                        <button type="button" class="btn btn-success fw-semibold py-2" onclick="confirmDirectUpiPayment();">
                            <i class="bi bi-check2-circle me-1"></i> Confirm Payment Received &amp; Generate Receipt
                        </button>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="FooterScripts" runat="server">
    <script>
        var currentCheckoutContext = null;

        function autoFillFromSale(ddl) {
            var val = ddl.value;
            if (!val) return;
            // Format: SaleID|CustomerName|Contact|TotalAmount
            var parts = val.split('|');
            if (parts.length >= 4) {
                document.getElementById('<%= modalCustomerName.ClientID %>').value = parts[1];
                document.getElementById('<%= modalCustomerContact.ClientID %>').value = parts[2];
                document.getElementById('<%= modalAmount.ClientID %>').value = parts[3];
                document.getElementById('<%= modalNotes.ClientID %>').value = "Payment for Sales Invoice INV-" + parts[0].padStart(4, '0');
            }
        }

        function selectSandboxMethod(method) {
            document.getElementById('<%= hfSelectedMethod.ClientID %>').value = method;
            document.getElementById('pillUPI').classList.remove('active');
            document.getElementById('pillCard').classList.remove('active');
            document.getElementById('pillNet').classList.remove('active');
            document.getElementById('panelUPI').style.display = 'none';
            document.getElementById('panelCard').style.display = 'none';
            document.getElementById('panelNet').style.display = 'none';

            if (method === 'Razorpay Card') {
                document.getElementById('pillCard').classList.add('active');
                document.getElementById('panelCard').style.display = 'block';
            } else if (method === 'Razorpay NetBanking') {
                document.getElementById('pillNet').classList.add('active');
                document.getElementById('panelNet').style.display = 'block';
            } else {
                document.getElementById('pillUPI').classList.add('active');
                document.getElementById('panelUPI').style.display = 'block';
            }
        }

        function selectBank(btn) {
            var all = document.querySelectorAll('.rzp-bank-btn');
            all.forEach(function (b) { b.classList.remove('active'); });
            btn.classList.add('active');
        }

        function showModalError(msg) {
            var errEl = document.getElementById('modalValidationErr');
            errEl.textContent = msg;
            errEl.style.display = 'block';
        }

        function initiateRazorpayPayment() {
            var errEl = document.getElementById('modalValidationErr');
            errEl.style.display = 'none';

            var customerName = document.getElementById('<%= modalCustomerName.ClientID %>').value.trim();
            var customerEmail = document.getElementById('<%= modalCustomerEmail.ClientID %>').value.trim();
            var customerContact = document.getElementById('<%= modalCustomerContact.ClientID %>').value.trim();
            var amountRaw = document.getElementById('<%= modalAmount.ClientID %>').value.replace(/,/g, '').trim();
            var selectedMethod = document.getElementById('<%= modalPaymentMethod.ClientID %>').value;

            if (!customerName) {
                showModalError("Please enter customer name.");
                return;
            }

            var amount = parseFloat(amountRaw);
            if (isNaN(amount) || amount <= 0) {
                showModalError("Please enter a valid payment amount greater than zero.");
                return;
            }

            document.getElementById('<%= modalAmount.ClientID %>').value = amount.toFixed(2);
            document.getElementById('<%= hfSelectedMethod.ClientID %>').value = selectedMethod;

            var orderId = "order_" + Date.now() + "_" + Math.random().toString(36).substring(2, 8);

            // If Cash / Direct Bank Transfer is selected, process immediately without gateway popup
            if (selectedMethod === "Cash") {
                submitPaymentToServer(orderId, "pay_cash_" + Date.now(), "SIMULATED_TEST_SIGNATURE", "Success");
                return;
            }

            currentCheckoutContext = {
                orderId: orderId,
                amount: amount,
                customerName: customerName,
                customerEmail: customerEmail,
                customerContact: customerContact,
                method: selectedMethod
            };

            // Hide first modal cleanly
            var firstModalEl = document.getElementById('newPaymentModal');
            var firstModal = bootstrap.Modal.getInstance(firstModalEl);
            if (firstModal) firstModal.hide();

            // Direct Bank UPI QR Payment Flow (0% Fee - uses MerchantUpiName / MerchantUpiId from Web.config)
            if (selectedMethod.indexOf("Direct UPI") === 0) {
                openDirectUpiModal(currentCheckoutContext);
                return;
            }

            // Check if real Razorpay API keys are configured
            var isRealKey = <%= IsRealRazorpayConfigured ? "true" : "false" %>;
            var keyId = "<%= RazorpayKeyId %>";

            if (isRealKey && typeof Razorpay !== "undefined") {
                try {
                    var options = {
                        "key": keyId,
                        "amount": Math.round(amount * 100),
                        "currency": "INR",
                        "name": "Inventory Pro",
                        "description": "Stock & Inventory Invoice Payment",
                        "prefill": {
                            "name": customerName,
                            "email": customerEmail,
                            "contact": customerContact
                        },
                        "theme": { "color": "#1d4ed8" },
                        "handler": function (response) {
                            submitPaymentToServer(
                                response.razorpay_order_id || orderId,
                                response.razorpay_payment_id,
                                response.razorpay_signature || "SIMULATED_TEST_SIGNATURE",
                                "Success"
                            );
                        }
                    };
                    var rzp = new Razorpay(options);
                    rzp.on('payment.failed', function (resp) {
                        submitPaymentToServer(orderId, "pay_fail_" + Date.now(), "SIMULATED_TEST_SIGNATURE", "Failed");
                    });
                    rzp.open();
                    return;
                } catch (e) {
                    // Fall through to built-in interactive Razorpay sandbox modal
                }
            }

            // Open built-in Interactive Razorpay Sandbox Checkout Modal
            document.getElementById('rzpDisplayOrderId').textContent = "Order ID: " + orderId;
            document.getElementById('rzpDisplayCustomer').textContent = customerName;
            var formattedAmt = "\u20B9" + amount.toLocaleString('en-IN', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
            document.getElementById('rzpDisplayAmount').textContent = formattedAmt;
            document.getElementById('rzpPayBtnAmt').textContent = formattedAmt;
            document.getElementById('rzpCheckoutBody').style.display = 'block';
            document.getElementById('rzpProcessingBody').style.display = 'none';
            selectSandboxMethod(selectedMethod);

            var sandboxModal = new bootstrap.Modal(document.getElementById('razorpaySandboxModal'));
            sandboxModal.show();
        }

        function completeSandboxPayment(outcome) {
            if (!currentCheckoutContext) return;
            document.getElementById('rzpCheckoutBody').style.display = 'none';
            document.getElementById('rzpProcessingBody').style.display = 'block';

            var payId = (outcome === 'Success' ? "pay_rzp_" : "pay_fail_") + Date.now() + Math.floor(Math.random() * 90 + 10);
            setTimeout(function () {
                submitPaymentToServer(
                    currentCheckoutContext.orderId,
                    payId,
                    "SIMULATED_TEST_SIGNATURE",
                    outcome
                );
            }, 700);
        }

        function submitPaymentToServer(orderId, paymentId, signature, outcome) {
            document.getElementById('<%= hfRazorpayOrderId.ClientID %>').value = orderId;
            document.getElementById('<%= hfRazorpayPaymentId.ClientID %>').value = paymentId;
            document.getElementById('<%= hfRazorpaySignature.ClientID %>').value = signature;
            document.getElementById('<%= hfPaymentOutcome.ClientID %>').value = outcome;
            __doPostBack('<%= btnProcessVerifiedPayment.UniqueID %>', '');
        }

        // ============================================================
        // Direct UPI QR Code Functions (0% Fee Instant Bank Settlement)
        // ============================================================
        var showingStaticQr = false;

        function openDirectUpiModal(ctx) {
            var upiId = "<%= MerchantUpiId %>";
            var upiName = "<%= MerchantUpiName %>";
            var notes = document.getElementById('<%= modalNotes.ClientID %>').value.trim() || ("Inventory Pro Payment - " + ctx.customerName);

            document.getElementById('upiModalErr').style.display = 'none';
            document.getElementById('txtDirectUpiUtr').value = '';
            document.getElementById('upiDisplayCustomer').textContent = ctx.customerName;
            document.getElementById('upiDisplayAmount').textContent = "\u20B9" + ctx.amount.toLocaleString('en-IN', { minimumFractionDigits: 2, maximumFractionDigits: 2 });

            // Build standard NPCI UPI Deep-Link with exact payable amount
            var upiUri = "upi://pay?pa=" + encodeURIComponent(upiId)
                + "&pn=" + encodeURIComponent(upiName)
                + "&am=" + ctx.amount.toFixed(2)
                + "&cu=INR"
                + "&tn=" + encodeURIComponent(notes.substring(0, 45));

            var qrContainer = document.getElementById('dynamicUpiQrCode');
            qrContainer.innerHTML = '';

            if (typeof QRCode !== "undefined") {
                showingStaticQr = false;
                document.getElementById('dynamicQrWrap').style.display = 'block';
                document.getElementById('staticQrWrap').style.display = 'none';
                document.getElementById('btnToggleQrMode').innerHTML = '<i class="bi bi-arrow-repeat me-1"></i>Switch to Official Navi QR (for amounts &gt; &#8377;2,000)';
                new QRCode(qrContainer, {
                    text: upiUri,
                    width: 200,
                    height: 200,
                    colorDark: "#0f172a",
                    colorLight: "#ffffff",
                    correctLevel: QRCode.CorrectLevel.M
                });
            } else {
                // Offline fallback: directly display official Navi static QR image
                showingStaticQr = true;
                document.getElementById('dynamicQrWrap').style.display = 'none';
                document.getElementById('staticQrWrap').style.display = 'block';
                document.getElementById('btnToggleQrMode').style.display = 'none';
            }

            var upiModal = new bootstrap.Modal(document.getElementById('directUpiModal'));
            upiModal.show();
        }

        function toggleUpiQrMode() {
            showingStaticQr = !showingStaticQr;
            if (showingStaticQr) {
                document.getElementById('dynamicQrWrap').style.display = 'none';
                document.getElementById('staticQrWrap').style.display = 'block';
                document.getElementById('btnToggleQrMode').innerHTML = '<i class="bi bi-arrow-repeat me-1"></i>Switch back to Auto-Amount Dynamic QR';
            } else {
                document.getElementById('dynamicQrWrap').style.display = 'block';
                document.getElementById('staticQrWrap').style.display = 'none';
                document.getElementById('btnToggleQrMode').innerHTML = '<i class="bi bi-arrow-repeat me-1"></i>Switch to Official Navi QR (for amounts &gt; &#8377;2,000)';
            }
        }

        function copyMerchantUpiId() {
            var upi = document.getElementById('merchantUpiText').textContent.trim();
            if (navigator.clipboard) {
                navigator.clipboard.writeText(upi);
                var btn = document.getElementById('btnCopyUpi');
                btn.innerHTML = '<i class="bi bi-check2 me-1"></i>Copied';
                setTimeout(function () { btn.innerHTML = '<i class="bi bi-clipboard me-1"></i>Copy'; }, 1800);
            }
        }

        function confirmDirectUpiPayment() {
            if (!currentCheckoutContext) return;
            var utr = document.getElementById('txtDirectUpiUtr').value.trim();
            var errEl = document.getElementById('upiModalErr');
            if (!utr || utr.length < 6) {
                errEl.textContent = "Please enter the valid UPI UTR / Transaction Reference Number (at least 6 characters) after confirming payment receipt.";
                errEl.style.display = 'block';
                return;
            }
            errEl.style.display = 'none';
            submitPaymentToServer(currentCheckoutContext.orderId, utr, "DIRECT_UPI_VERIFIED", "Success");
        }
    </script>
</asp:Content>

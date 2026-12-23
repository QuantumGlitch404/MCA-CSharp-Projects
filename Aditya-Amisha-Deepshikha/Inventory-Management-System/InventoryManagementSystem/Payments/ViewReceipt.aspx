<%@ Page Title="Payment Receipt" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ViewReceipt.aspx.cs" Inherits="InventoryManagementSystem.Payments.ViewReceipt" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <!-- html2pdf.js for client-side downloadable PDF receipt generation -->
    <script src="https://cdnjs.cloudflare.com/ajax/libs/html2pdf.js/0.10.1/html2pdf.bundle.min.js"></script>
    <style>
        .receipt-card {
            background: #ffffff;
            border-radius: 12px;
            box-shadow: var(--card-shadow);
            border: 1px solid var(--border-color);
            padding: 2.5rem;
            max-width: 800px;
            margin: 0 auto;
            position: relative;
        }
        .paid-stamp {
            position: absolute;
            top: 2.5rem;
            right: 2.5rem;
            border: 3px solid #16a34a;
            color: #16a34a;
            font-size: 1.5rem;
            font-weight: 900;
            padding: 0.25rem 1rem;
            text-transform: uppercase;
            letter-spacing: 3px;
            transform: rotate(-12deg);
            border-radius: 8px;
            opacity: 0.85;
        }
        .failed-stamp {
            position: absolute;
            top: 2.5rem;
            right: 2.5rem;
            border: 3px solid #dc2626;
            color: #dc2626;
            font-size: 1.5rem;
            font-weight: 900;
            padding: 0.25rem 1rem;
            text-transform: uppercase;
            letter-spacing: 3px;
            transform: rotate(-12deg);
            border-radius: 8px;
            opacity: 0.85;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Action Bar (hidden on print) -->
    <div class="d-flex justify-content-between align-items-center mb-4 no-print" style="max-width: 800px; margin: 0 auto;">
        <a href='<%= ResolveUrl("~/Payments/Receipts.aspx") %>' class="btn btn-outline-secondary">
            <i class="bi bi-arrow-left me-1"></i> Back to Receipts
        </a>
        <div class="d-flex gap-2">
            <button type="button" class="btn btn-outline-primary" onclick="window.print();">
                <i class="bi bi-printer-fill me-1"></i> Print Receipt
            </button>
            <button type="button" class="btn btn-success" onclick="downloadPdfReceipt();">
                <i class="bi bi-file-earmark-pdf-fill me-1"></i> Download PDF
            </button>
        </div>
    </div>

    <!-- Alert Panel -->
    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-danger" role="alert">
        <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
    </asp:Panel>

    <!-- Official Corporate Payment Receipt Document -->
    <div class="receipt-card" id="printableReceiptArea">
        <!-- Stamp Indicator -->
        <asp:Panel ID="pnlPaidStamp" runat="server" CssClass="paid-stamp">PAID</asp:Panel>
        <asp:Panel ID="pnlFailedStamp" runat="server" CssClass="failed-stamp" Visible="false">FAILED</asp:Panel>

        <!-- Company Header -->
        <div class="row align-items-center mb-4 pb-3 border-bottom">
            <div class="col-8">
                <div class="d-flex align-items-center gap-2 mb-2">
                    <i class="bi bi-boxes fs-2 text-primary"></i>
                    <h3 class="fw-bold mb-0 text-dark">INVENTORY PRO</h3>
                </div>
                <div class="text-muted small">
                    <div>Enterprise Stock &amp; Inventory Management Solutions</div>
                    <div>Sector 62, Electronic City, Bengaluru, Karnataka, India</div>
                    <div>Email: accounts@inventorypro.com | Tel: +91 80 4000 8899</div>
                    <div>GSTIN: 29AAAAA0000A1Z5</div>
                </div>
            </div>
            <div class="col-4 text-end">
                <h4 class="fw-bold text-uppercase text-secondary mb-1">PAYMENT RECEIPT</h4>
                <div class="fs-5 fw-bold text-primary font-monospace"><asp:Literal ID="litReceiptNumber" runat="server">REC-000000-0000</asp:Literal></div>
            </div>
        </div>

        <!-- Receipt Meta & Customer Information -->
        <div class="row g-3 mb-4">
            <div class="col-6">
                <div class="p-3 bg-light rounded-3 h-100">
                    <div class="text-uppercase small fw-bold text-muted mb-2">Billed To / Received From:</div>
                    <h5 class="fw-bold text-dark mb-1"><asp:Literal ID="litCustomerName" runat="server">Customer Name</asp:Literal></h5>
                    <div class="small text-muted mb-1"><i class="bi bi-envelope me-1"></i> <asp:Literal ID="litCustomerEmail" runat="server">-</asp:Literal></div>
                    <div class="small text-muted"><i class="bi bi-telephone me-1"></i> <asp:Literal ID="litCustomerContact" runat="server">-</asp:Literal></div>
                </div>
            </div>
            <div class="col-6">
                <div class="p-3 bg-light rounded-3 h-100">
                    <div class="text-uppercase small fw-bold text-muted mb-2">Transaction Details:</div>
                    <div class="small mb-1 d-flex justify-content-between">
                        <span class="text-muted">Payment Date:</span>
                        <strong class="text-dark"><asp:Literal ID="litPaymentDate" runat="server">-</asp:Literal></strong>
                    </div>
                    <div class="small mb-1 d-flex justify-content-between">
                        <span class="text-muted">Transaction ID:</span>
                        <strong class="font-monospace text-dark"><asp:Literal ID="litTransactionId" runat="server">-</asp:Literal></strong>
                    </div>
                    <div class="small mb-1 d-flex justify-content-between">
                        <span class="text-muted">Order ID:</span>
                        <strong class="font-monospace text-dark"><asp:Literal ID="litOrderId" runat="server">-</asp:Literal></strong>
                    </div>
                    <div class="small d-flex justify-content-between">
                        <span class="text-muted">Payment Method:</span>
                        <strong class="text-dark"><asp:Literal ID="litPaymentMethod" runat="server">Razorpay</asp:Literal></strong>
                    </div>
                </div>
            </div>
        </div>

        <!-- Payment Breakdown Table -->
        <div class="table-responsive mb-4">
            <table class="table table-bordered mb-0">
                <thead class="table-light">
                    <tr>
                        <th>Description / Line Item</th>
                        <th class="text-center" style="width: 120px;">Reference</th>
                        <th class="text-center" style="width: 120px;">Status</th>
                        <th class="text-end" style="width: 160px;">Amount Paid</th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>
                            <strong>Inventory Settlement / Invoice Payment</strong>
                            <div class="text-muted small mt-1"><asp:Literal ID="litNotes" runat="server">Full payment confirmation</asp:Literal></div>
                        </td>
                        <td class="text-center font-monospace small"><asp:Literal ID="litSaleRef" runat="server">General Invoice</asp:Literal></td>
                        <td class="text-center">
                            <asp:Label ID="lblStatusBadge" runat="server" CssClass="badge bg-success">Success</asp:Label>
                        </td>
                        <td class="text-end fw-bold fs-5 text-success">
                            <asp:Literal ID="litAmount" runat="server">&#8377;0.00</asp:Literal>
                        </td>
                    </tr>
                </tbody>
                <tfoot class="table-light">
                    <tr>
                        <td colspan="3" class="text-end fw-bold">Grand Total Amount Paid:</td>
                        <td class="text-end fw-bold text-success fs-5">
                            <asp:Literal ID="litGrandTotal" runat="server">&#8377;0.00</asp:Literal>
                        </td>
                    </tr>
                </tfoot>
            </table>
        </div>

        <!-- Amount in Words -->
        <div class="p-3 bg-light rounded-3 mb-4 small">
            <span class="text-muted fw-semibold">Amount In Words: </span>
            <strong class="text-dark"><asp:Literal ID="litAmountInWords" runat="server">Zero Rupees Only</asp:Literal></strong>
        </div>

        <!-- Footer / Signature & QR Code -->
        <div class="row align-items-end pt-3 border-top">
            <div class="col-8">
                <div class="small text-muted mb-1">
                    <i class="bi bi-shield-lock-fill text-success me-1"></i>
                    Cryptographically verified via Razorpay Payment Gateway.
                </div>
                <div class="small text-muted" style="font-size: 0.72rem;">
                    This is an electronically generated and authorized receipt. No physical signature is required.
                </div>
            </div>
            <div class="col-4 text-center">
                <div class="small text-muted mb-4">Authorized Signatory</div>
                <div class="border-top pt-1 small fw-bold text-dark">Accounts Department</div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="FooterScripts" runat="server">
    <script>
        // Check for direct print query parameter
        window.addEventListener("DOMContentLoaded", function () {
            const urlParams = new URLSearchParams(window.location.search);
            if (urlParams.get("print") === "1") {
                window.print();
            }
        });

        // Download as PDF using html2pdf
        function downloadPdfReceipt() {
            const element = document.getElementById('printableReceiptArea');
            const receiptNo = "<%= ReceiptNumberClean %>";
            const opt = {
                margin: 0.5,
                filename: 'Receipt_' + receiptNo + '.pdf',
                image: { type: 'jpeg', quality: 0.98 },
                html2canvas: { scale: 2, useCORS: true },
                jsPDF: { unit: 'in', format: 'letter', orientation: 'portrait' }
            };
            html2pdf().set(opt).from(element).save();
        }
    </script>
</asp:Content>

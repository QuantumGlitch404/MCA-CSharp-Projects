<%@ Page Title="Payment Receipts" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Receipts.aspx.cs" Inherits="InventoryManagementSystem.Payments.Receipts" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Header -->
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-4 gap-3">
        <div>
            <h3 class="fw-bold mb-1 text-dark">Payment Receipts Ledger</h3>
            <p class="text-muted mb-0 small">Official transaction payment receipts, printable tax invoices, and verification history.</p>
        </div>
        <div>
            <a href='<%= ResolveUrl("~/Payments/PaymentManagement.aspx") %>' class="btn btn-primary fw-semibold">
                <i class="bi bi-credit-card me-1"></i> Payment Gateway &amp; Collection
            </a>
        </div>
    </div>

    <!-- Alert Panel -->
    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
        <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
    </asp:Panel>

    <!-- Search & Filter Bar -->
    <div class="card-custom mb-4">
        <div class="card-body p-3">
            <div class="row g-2 align-items-center">
                <div class="col-md-5">
                    <div class="input-group input-group-sm">
                        <span class="input-group-text bg-light"><i class="bi bi-search"></i></span>
                        <asp:TextBox ID="txtReceiptSearch" runat="server" CssClass="form-control" placeholder="Search by receipt # (REC-...), customer name, or payment ID..."></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3">
                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select form-select-sm" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged">
                        <asp:ListItem Value="All">All Statuses</asp:ListItem>
                        <asp:ListItem Value="Success">Successful Payments</asp:ListItem>
                        <asp:ListItem Value="Failed">Failed Payments</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-md-2">
                    <asp:Button ID="btnSearchReceipts" runat="server" Text="Search" CssClass="btn btn-sm btn-outline-primary w-100" OnClick="BtnSearchReceipts_Click" />
                </div>
                <div class="col-md-2">
                    <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-sm btn-outline-secondary w-100" OnClick="BtnReset_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- Receipts Grid -->
    <div class="card-custom">
        <div class="card-header d-flex justify-content-between align-items-center">
            <h5><i class="bi bi-receipt-cutoff text-primary"></i> Issued Receipts</h5>
            <span class="badge bg-light text-muted border"><asp:Label ID="lblReceiptCount" runat="server">0</asp:Label> receipt(s)</span>
        </div>
        <div class="card-body p-0">
            <div class="table-custom-wrapper">
                <asp:GridView ID="gvReceipts" runat="server" AutoGenerateColumns="False" 
                    CssClass="table table-custom mb-0" EmptyDataText="No receipts found matching your search."
                    GridLines="None">
                    <Columns>
                        <asp:TemplateField HeaderText="Receipt Number">
                            <ItemTemplate>
                                <a href='<%# ResolveUrl("~/Payments/ViewReceipt.aspx?id=" + Eval("PaymentID")) %>' class="fw-bold text-primary text-decoration-none">
                                    <i class="bi bi-file-earmark-text me-1"></i><%# Eval("ReceiptNumber") %>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="TransactionId" HeaderText="Payment Gateway ID" ItemStyle-CssClass="font-monospace small text-muted" />
                        <asp:BoundField DataField="CustomerName" HeaderText="Customer" ItemStyle-CssClass="fw-semibold" />
                        <asp:BoundField DataField="CustomerContact" HeaderText="Contact" />
                        <asp:BoundField DataField="PaymentDate" HeaderText="Date Issued" DataFormatString="{0:dd MMM yyyy, hh:mm tt}" />
                        <asp:BoundField DataField="PaymentMethod" HeaderText="Payment Channel" />
                        <asp:BoundField DataField="Amount" HeaderText="Total Paid" DataFormatString="&#8377;{0:N2}" ItemStyle-CssClass="fw-bold text-success text-end" HeaderStyle-CssClass="text-end" />
                        <asp:TemplateField HeaderText="Status" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
                            <ItemTemplate>
                                <span class='<%# Eval("PaymentStatus").ToString() == "Success" ? "badge bg-success" : "badge bg-danger" %>'>
                                    <%# Eval("PaymentStatus") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Actions" HeaderStyle-CssClass="text-end" ItemStyle-CssClass="text-end">
                            <ItemTemplate>
                                <a href='<%# ResolveUrl("~/Payments/ViewReceipt.aspx?id=" + Eval("PaymentID")) %>' class="btn btn-xs btn-outline-primary py-1 px-2 small" title="View & Print">
                                    <i class="bi bi-eye"></i> View
                                </a>
                                <a href='<%# ResolveUrl("~/Payments/ViewReceipt.aspx?id=" + Eval("PaymentID") + "&print=1") %>' target="_blank" class="btn btn-xs btn-outline-secondary py-1 px-2 small ms-1" title="Direct Print">
                                    <i class="bi bi-printer"></i> Print
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>

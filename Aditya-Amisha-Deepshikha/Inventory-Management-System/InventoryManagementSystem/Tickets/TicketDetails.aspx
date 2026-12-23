<%@ Page Title="Ticket Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TicketDetails.aspx.cs" Inherits="InventoryManagementSystem.Tickets.TicketDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .thread-item {
            margin-bottom: 1.5rem;
            display: flex;
            gap: 1rem;
        }
        .thread-avatar {
            width: 42px;
            height: 42px;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            flex-shrink: 0;
            font-size: 1.2rem;
        }
        .thread-body {
            flex: 1;
            background: #ffffff;
            border: 1px solid var(--border-color);
            border-radius: 10px;
            padding: 1.25rem;
            box-shadow: 0 1px 3px rgba(0, 0, 0, 0.04);
        }
        .thread-item.admin .thread-body {
            border-left: 3px solid #1a73e8;
            background-color: #fcfdfe;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Action Bar -->
    <div class="d-flex justify-content-between align-items-center mb-4">
        <a href='<%= ResolveUrl("~/Tickets/SupportTickets.aspx") %>' class="btn btn-outline-secondary">
            <i class="bi bi-arrow-left me-1"></i> Back to Helpdesk
        </a>
        <div class="d-flex gap-2">
            <asp:Button ID="btnSetInProgress" runat="server" Text="Mark In Progress" CssClass="btn btn-sm btn-outline-warning text-dark fw-semibold" OnClick="BtnSetStatus_Click" CommandArgument="In Progress" />
            <asp:Button ID="btnResolveTicket" runat="server" Text="Resolve Ticket" CssClass="btn btn-sm btn-outline-success fw-semibold" OnClick="BtnSetStatus_Click" CommandArgument="Resolved" />
            <asp:Button ID="btnCloseTicket" runat="server" Text="Close Ticket" CssClass="btn btn-sm btn-outline-secondary" OnClick="BtnSetStatus_Click" CommandArgument="Closed" />
            <asp:Button ID="btnReopenTicket" runat="server" Text="Reopen Ticket" CssClass="btn btn-sm btn-outline-primary" OnClick="BtnSetStatus_Click" CommandArgument="Open" />
        </div>
    </div>

    <!-- Alert Notifications -->
    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
        <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
    </asp:Panel>

    <!-- Ticket Summary Header Card -->
    <div class="card-custom mb-4">
        <div class="card-body p-4">
            <div class="d-flex flex-wrap justify-content-between align-items-start gap-3">
                <div>
                    <div class="d-flex align-items-center gap-2 mb-2">
                        <span class="fs-5 fw-bold font-monospace text-primary"><asp:Literal ID="litTicketNumber" runat="server">TKT-0000</asp:Literal></span>
                        <asp:Label ID="lblStatusBadge" runat="server" CssClass="badge bg-danger">Open</asp:Label>
                        <asp:Label ID="lblPriorityBadge" runat="server" CssClass="badge bg-primary">Medium</asp:Label>
                        <span class="badge bg-light text-dark border"><asp:Literal ID="litCategory" runat="server">Inventory</asp:Literal></span>
                    </div>
                    <h4 class="fw-bold text-dark mb-1"><asp:Literal ID="litSubject" runat="server">Ticket Subject</asp:Literal></h4>
                    <div class="text-muted small">
                        Opened by <strong class="text-dark"><asp:Literal ID="litCreatedBy" runat="server">User</asp:Literal></strong> on 
                        <asp:Literal ID="litCreatedDate" runat="server">-</asp:Literal>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Message Thread -->
    <h5 class="fw-bold text-dark mb-3"><i class="bi bi-chat-left-text me-2"></i>Conversation History</h5>

    <asp:Repeater ID="rptMessages" runat="server">
        <ItemTemplate>
            <div class='<%# "thread-item " + (Eval("SenderRole").ToString() == "Admin" ? "admin" : "") %>'>
                <div class='<%# "thread-avatar " + (Eval("SenderRole").ToString() == "Admin" ? "bg-primary text-white" : "bg-secondary text-white") %>'>
                    <i class='<%# Eval("SenderRole").ToString() == "Admin" ? "bi bi-shield-check" : "bi bi-person-fill" %>'></i>
                </div>
                <div class="thread-body">
                    <div class="d-flex justify-content-between align-items-center mb-2">
                        <div>
                            <strong class="text-dark"><%# Eval("Username") %></strong>
                            <span class='<%# "badge ms-2 " + (Eval("SenderRole").ToString() == "Admin" ? "bg-primary" : "bg-secondary") %>' style="font-size: 0.68rem;">
                                <%# Eval("SenderRole") %>
                            </span>
                        </div>
                        <span class="text-muted small"><%# Convert.ToDateTime(Eval("CreatedDate")).ToString("dd MMM yyyy, hh:mm tt") %></span>
                    </div>
                    <div class="text-dark small" style="white-space: pre-wrap; line-height: 1.6;"><%# Eval("Message") %></div>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>

    <!-- Reply Box -->
    <div class="card-custom mt-4">
        <div class="card-header bg-light">
            <h6 class="mb-0 fw-bold"><i class="bi bi-reply-fill text-primary me-1"></i>Post a Response</h6>
        </div>
        <div class="card-body p-4">
            <div class="mb-3">
                <asp:TextBox ID="txtReplyMessage" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" placeholder="Type your response or update here..."></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvReply" runat="server" ControlToValidate="txtReplyMessage"
                    ErrorMessage="Please enter a message before posting." CssClass="text-danger val-error" Display="Dynamic" ValidationGroup="vgReply"></asp:RequiredFieldValidator>
            </div>
            <div class="d-flex justify-content-end">
                <asp:Button ID="btnSendReply" runat="server" Text="Submit Response" CssClass="btn btn-primary fw-semibold"
                    ValidationGroup="vgReply" OnClick="BtnSendReply_Click" />
            </div>
        </div>
    </div>
</asp:Content>

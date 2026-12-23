<%@ Page Title="Notification Center" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Notifications.aspx.cs" Inherits="InventoryManagementSystem.Notifications" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .notif-row {
            transition: background 0.15s ease;
            border-left: 4px solid transparent;
        }
        .notif-row.unread {
            background-color: #f0f7ff;
            border-left-color: #1a73e8;
        }
        .notif-row:hover {
            background-color: #f8fafc;
        }
        .notif-avatar-circle {
            width: 44px;
            height: 44px;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 1.25rem;
            flex-shrink: 0;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Header -->
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-4 gap-3">
        <div>
            <h3 class="fw-bold mb-1 text-dark">Notification Center</h3>
            <p class="text-muted mb-0 small">Real-time system events, stock alerts, transaction confirmations, and ticket updates.</p>
        </div>
        <div class="d-flex flex-wrap gap-2">
            <asp:LinkButton ID="btnMarkAllRead" runat="server" CssClass="btn btn-outline-primary btn-sm fw-semibold" OnClick="BtnMarkAllRead_Click">
                <i class="bi bi-check-all"></i> Mark All as Read
            </asp:LinkButton>
            <asp:LinkButton ID="btnClearRead" runat="server" CssClass="btn btn-outline-secondary btn-sm" OnClick="BtnClearRead_Click"
                OnClientClick="return confirm('Clear all read notifications from your history?');">
                <i class="bi bi-trash3"></i> Clear Read
            </asp:LinkButton>
        </div>
    </div>

    <!-- Alert Panel -->
    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
        <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
    </asp:Panel>

    <!-- Filter Bar -->
    <div class="card-custom mb-4">
        <div class="card-body p-3">
            <div class="d-flex flex-wrap align-items-center justify-content-between gap-3">
                <div class="d-flex flex-wrap gap-2 align-items-center">
                    <span class="small text-muted fw-semibold me-1"><i class="bi bi-funnel"></i> Filter:</span>
                    <asp:LinkButton ID="btnFilterAll" runat="server" CssClass="btn btn-sm btn-primary" OnClick="BtnFilter_Click" CommandArgument="All">All</asp:LinkButton>
                    <asp:LinkButton ID="btnFilterStock" runat="server" CssClass="btn btn-sm btn-outline-secondary" OnClick="BtnFilter_Click" CommandArgument="LowStock">Stock Alerts</asp:LinkButton>
                    <asp:LinkButton ID="btnFilterSales" runat="server" CssClass="btn btn-sm btn-outline-secondary" OnClick="BtnFilter_Click" CommandArgument="Sale">Sales</asp:LinkButton>
                    <asp:LinkButton ID="btnFilterPurchases" runat="server" CssClass="btn btn-sm btn-outline-secondary" OnClick="BtnFilter_Click" CommandArgument="Purchase">Purchases</asp:LinkButton>
                    <asp:LinkButton ID="btnFilterPayments" runat="server" CssClass="btn btn-sm btn-outline-secondary" OnClick="BtnFilter_Click" CommandArgument="PaymentSuccess">Payments</asp:LinkButton>
                    <asp:LinkButton ID="btnFilterTickets" runat="server" CssClass="btn btn-sm btn-outline-secondary" OnClick="BtnFilter_Click" CommandArgument="SupportTicket">Tickets</asp:LinkButton>
                </div>
                <div class="small text-muted">
                    Unread: <strong class="text-primary"><asp:Literal ID="litUnreadCount" runat="server">0</asp:Literal></strong> notification(s)
                </div>
            </div>
        </div>
    </div>

    <!-- Notification List -->
    <div class="card-custom">
        <div class="card-body p-0">
            <asp:Repeater ID="rptNotifications" runat="server" OnItemCommand="RptNotifications_ItemCommand">
                <ItemTemplate>
                    <div class='<%# "p-3 border-bottom d-flex align-items-center justify-content-between notif-row " + (Convert.ToBoolean(Eval("IsRead")) ? "" : "unread") %>'>
                        <div class="d-flex align-items-start gap-3">
                            <div class='<%# "notif-avatar-circle " + GetIconBgClass(Eval("Type").ToString()) %>'>
                                <i class='<%# GetIconClass(Eval("Type").ToString()) %>'></i>
                            </div>
                            <div>
                                <div class="d-flex align-items-center gap-2 mb-1">
                                    <h6 class="mb-0 fw-bold text-dark"><%# Eval("Title") %></h6>
                                    <span class='<%# "badge rounded-pill " + GetTypeBadgeClass(Eval("Type").ToString()) %>' style="font-size: 0.7rem;">
                                        <%# Eval("Type") %>
                                    </span>
                                    <%# !Convert.ToBoolean(Eval("IsRead")) ? "<span class='badge bg-primary' style='font-size: 0.65rem;'>NEW</span>" : "" %>
                                </div>
                                <p class="text-muted small mb-1"><%# Eval("Message") %></p>
                                <div class="text-muted" style="font-size: 0.75rem;">
                                    <i class="bi bi-clock me-1"></i><%# Convert.ToDateTime(Eval("CreatedDate")).ToString("dd MMM yyyy, hh:mm tt") %>
                                </div>
                            </div>
                        </div>
                        <div class="d-flex align-items-center gap-2">
                            <%# Eval("LinkUrl") != null && !string.IsNullOrEmpty(Eval("LinkUrl").ToString()) ? 
                                "<a href='" + ResolveUrl(Eval("LinkUrl").ToString()) + "' class='btn btn-sm btn-outline-primary py-1 px-2 small'><i class='bi bi-box-arrow-up-right me-1'></i>View</a>" : "" %>
                            <asp:LinkButton ID="btnMarkReadSingle" runat="server" CommandName="MarkRead" CommandArgument='<%# Eval("NotificationID") %>'
                                Visible='<%# !Convert.ToBoolean(Eval("IsRead")) %>' CssClass="btn btn-sm btn-light border py-1 px-2 small text-secondary" title="Mark as read">
                                <i class="bi bi-check"></i>
                            </asp:LinkButton>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>

            <asp:Panel ID="pnlNoNotifications" runat="server" Visible="false" CssClass="text-center py-5 text-muted">
                <i class="bi bi-bell-slash fs-1 text-secondary opacity-50 d-block mb-2"></i>
                <h5 class="fw-semibold">No notifications found</h5>
                <p class="small mb-0">System updates, alerts, and transactional messages will appear here.</p>
            </asp:Panel>
        </div>
    </div>
</asp:Content>

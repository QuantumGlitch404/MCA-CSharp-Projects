<%@ Page Title="Support Tickets" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SupportTickets.aspx.cs" Inherits="InventoryManagementSystem.Tickets.SupportTickets" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .ticket-stat-card {
            background: #ffffff;
            border-radius: 12px;
            border: 1px solid var(--border-color);
            padding: 1.25rem;
            box-shadow: var(--card-shadow);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Header -->
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-4 gap-3">
        <div>
            <h3 class="fw-bold mb-1 text-dark">Support Ticket Helpdesk</h3>
            <p class="text-muted mb-0 small">Track and resolve inventory discrepancies, payment settlement inquiries, and technical issues.</p>
        </div>
        <div>
            <button type="button" class="btn btn-primary fw-semibold" data-bs-toggle="modal" data-bs-target="#newTicketModal">
                <i class="bi bi-plus-circle-fill me-1"></i> Create New Ticket
            </button>
        </div>
    </div>

    <!-- Alert Panel -->
    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
        <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
    </asp:Panel>

    <!-- 4 KPI Metrics -->
    <div class="row g-3 mb-4">
        <div class="col-md-3 col-sm-6">
            <div class="ticket-stat-card">
                <div class="small text-muted text-uppercase fw-semibold mb-1">Total Tickets</div>
                <div class="fs-4 fw-bold text-dark"><asp:Label ID="lblTotalTickets" runat="server">0</asp:Label></div>
                <div class="small text-muted mt-1">Logged requests</div>
            </div>
        </div>
        <div class="col-md-3 col-sm-6">
            <div class="ticket-stat-card border-danger border-opacity-50">
                <div class="small text-danger text-uppercase fw-semibold mb-1">Open Tickets</div>
                <div class="fs-4 fw-bold text-danger"><asp:Label ID="lblOpenTickets" runat="server">0</asp:Label></div>
                <div class="small text-muted mt-1">Awaiting response</div>
            </div>
        </div>
        <div class="col-md-3 col-sm-6">
            <div class="ticket-stat-card border-warning border-opacity-50">
                <div class="small text-warning text-uppercase fw-semibold mb-1">In Progress</div>
                <div class="fs-4 fw-bold text-warning"><asp:Label ID="lblInProgressTickets" runat="server">0</asp:Label></div>
                <div class="small text-muted mt-1">Currently being handled</div>
            </div>
        </div>
        <div class="col-md-3 col-sm-6">
            <div class="ticket-stat-card border-success border-opacity-50">
                <div class="small text-success text-uppercase fw-semibold mb-1">Resolved / Closed</div>
                <div class="fs-4 fw-bold text-success"><asp:Label ID="lblResolvedTickets" runat="server">0</asp:Label></div>
                <div class="small text-muted mt-1">Successfully addressed</div>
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
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search ticket # or subject..."></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3">
                    <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="form-select form-select-sm" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged">
                        <asp:ListItem Value="All">All Statuses</asp:ListItem>
                        <asp:ListItem Value="Open">Open Only</asp:ListItem>
                        <asp:ListItem Value="In Progress">In Progress</asp:ListItem>
                        <asp:ListItem Value="Pending">Pending</asp:ListItem>
                        <asp:ListItem Value="Resolved">Resolved</asp:ListItem>
                        <asp:ListItem Value="Closed">Closed</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-md-3">
                    <asp:DropDownList ID="ddlPriorityFilter" runat="server" CssClass="form-select form-select-sm" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged">
                        <asp:ListItem Value="All">All Priorities</asp:ListItem>
                        <asp:ListItem Value="Urgent">Urgent</asp:ListItem>
                        <asp:ListItem Value="High">High</asp:ListItem>
                        <asp:ListItem Value="Medium">Medium</asp:ListItem>
                        <asp:ListItem Value="Low">Low</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-md-2 d-grid">
                    <asp:Button ID="btnFilter" runat="server" Text="Filter" CssClass="btn btn-sm btn-outline-secondary" OnClick="BtnFilter_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- Tickets List Table -->
    <div class="card-custom">
        <div class="card-header">
            <h5><i class="bi bi-ticket-detailed text-primary"></i> Support Tickets</h5>
        </div>
        <div class="card-body p-0">
            <div class="table-custom-wrapper">
                <asp:GridView ID="gvTickets" runat="server" AutoGenerateColumns="False" 
                    CssClass="table table-custom mb-0" EmptyDataText="No tickets found matching your criteria."
                    GridLines="None">
                    <Columns>
                        <asp:TemplateField HeaderText="Ticket #">
                            <ItemTemplate>
                                <a href='<%# ResolveUrl("~/Tickets/TicketDetails.aspx?id=" + Eval("TicketID")) %>' class="fw-bold font-monospace text-primary text-decoration-none">
                                    <i class="bi bi-tag-fill me-1"></i><%# Eval("TicketNumber") %>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Subject" HeaderText="Subject" ItemStyle-CssClass="fw-semibold" />
                        <asp:BoundField DataField="Category" HeaderText="Category" />
                        <asp:TemplateField HeaderText="Priority" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
                            <ItemTemplate>
                                <span class='<%# GetPriorityBadgeClass(Eval("Priority").ToString()) %>'>
                                    <%# Eval("Priority") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Status" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
                            <ItemTemplate>
                                <span class='<%# GetStatusBadgeClass(Eval("Status").ToString()) %>'>
                                    <%# Eval("Status") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="CreatedDate" HeaderText="Created" DataFormatString="{0:dd MMM yyyy, hh:mm tt}" />
                        <asp:BoundField DataField="LastRepliedBy" HeaderText="Last Reply" NullDisplayText="Creator" />
                        <asp:TemplateField HeaderText="Action" HeaderStyle-CssClass="text-end" ItemStyle-CssClass="text-end">
                            <ItemTemplate>
                                <a href='<%# ResolveUrl("~/Tickets/TicketDetails.aspx?id=" + Eval("TicketID")) %>' class="btn btn-xs btn-outline-primary py-1 px-2 small">
                                    <i class="bi bi-chat-left-text me-1"></i> View Thread
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>

    <!-- Modal: Create New Support Ticket -->
    <div class="modal fade" id="newTicketModal" tabindex="-1" aria-labelledby="newTicketModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title fw-bold" id="newTicketModalLabel">
                        <i class="bi bi-headset text-primary me-2"></i>Create New Support Ticket
                    </h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body p-4">
                    <div class="mb-3">
                        <label class="form-label" for="txtTicketSubject">Ticket Subject <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtTicketSubject" runat="server" CssClass="form-control" placeholder="Brief summary of the issue"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvSubject" runat="server" ControlToValidate="txtTicketSubject"
                            ErrorMessage="Subject is required." CssClass="text-danger val-error" Display="Dynamic" ValidationGroup="vgTicket"></asp:RequiredFieldValidator>
                    </div>

                    <div class="row g-2 mb-3">
                        <div class="col-6">
                            <label class="form-label" for="ddlTicketCategory">Category</label>
                            <asp:DropDownList ID="ddlTicketCategory" runat="server" CssClass="form-select">
                                <asp:ListItem Value="Inventory Discrepancy">Inventory Discrepancy</asp:ListItem>
                                <asp:ListItem Value="Payment Issue">Payment Issue</asp:ListItem>
                                <asp:ListItem Value="System Bug">System Bug</asp:ListItem>
                                <asp:ListItem Value="Account Inquiry">Account Inquiry</asp:ListItem>
                                <asp:ListItem Value="Other">Other</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-6">
                            <label class="form-label" for="ddlTicketPriority">Priority</label>
                            <asp:DropDownList ID="ddlTicketPriority" runat="server" CssClass="form-select">
                                <asp:ListItem Value="Medium" Selected="True">Medium</asp:ListItem>
                                <asp:ListItem Value="Low">Low</asp:ListItem>
                                <asp:ListItem Value="High">High</asp:ListItem>
                                <asp:ListItem Value="Urgent">Urgent</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="mb-3">
                        <label class="form-label" for="txtTicketDescription">Detailed Description <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtTicketDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" placeholder="Provide full background information, SKU IDs, or transaction references..."></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvDesc" runat="server" ControlToValidate="txtTicketDescription"
                            ErrorMessage="Description is required." CssClass="text-danger val-error" Display="Dynamic" ValidationGroup="vgTicket"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnSubmitTicket" runat="server" Text="Submit Ticket" CssClass="btn btn-primary fw-semibold"
                        ValidationGroup="vgTicket" OnClick="BtnSubmitTicket_Click" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>

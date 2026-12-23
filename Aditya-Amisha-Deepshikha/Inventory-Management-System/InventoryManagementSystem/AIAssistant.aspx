<%@ Page Title="AI Inventory Assistant" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AIAssistant.aspx.cs" Inherits="InventoryManagementSystem.AIAssistant" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <!-- Marked.js for rendering AI Markdown tables & formatting -->
    <script src="https://cdn.jsdelivr.net/npm/marked/marked.min.js"></script>
    <style>
        .ai-chat-card {
            background: #ffffff;
            border-radius: 12px;
            border: 1px solid var(--border-color);
            box-shadow: var(--card-shadow);
            min-height: 600px;
            display: flex;
            flex-direction: column;
        }
        .ai-message-pane {
            flex: 1;
            overflow-y: auto;
            max-height: 520px;
            padding: 1.5rem;
            background-color: #f8fafc;
            border-bottom: 1px solid var(--border-color);
        }
        .ai-markdown-content table {
            width: 100%;
            margin-bottom: 1rem;
            background: #ffffff;
            border-collapse: collapse;
            font-size: 0.88rem;
        }
        .ai-markdown-content th, .ai-markdown-content td {
            border: 1px solid #e2e8f0;
            padding: 0.6rem 0.85rem;
            text-align: left;
        }
        .ai-markdown-content th {
            background-color: #f1f5f9;
            font-weight: 700;
        }
        .ai-markdown-content h3 {
            font-size: 1.15rem;
            font-weight: 700;
            margin-top: 0.25rem;
            margin-bottom: 0.75rem;
            color: #0f172a;
        }
        .ai-markdown-content ul, .ai-markdown-content ol {
            padding-left: 1.25rem;
            margin-bottom: 0.75rem;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Header -->
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-4 gap-3">
        <div>
            <h3 class="fw-bold mb-1 text-dark">
                <i class="bi bi-robot text-primary me-2"></i>AI Inventory &amp; Stock Assistant
            </h3>
            <p class="text-muted mb-0 small">Automated stock health diagnostics, demand forecasting, velocity grading, and intelligent reorder suggestions.</p>
        </div>
        <div>
            <span class="badge bg-success bg-opacity-10 text-success border border-success border-opacity-25 px-3 py-2 rounded-pill small">
                <i class="bi bi-cpu-fill me-1"></i> Live SQL Server Contextual AI Active
            </span>
        </div>
    </div>

    <!-- Suggested Quick Analytics Chips -->
    <div class="card-custom mb-3">
        <div class="card-body p-3">
            <div class="small fw-bold text-muted text-uppercase mb-2">
                <i class="bi bi-lightning-charge-fill text-warning me-1"></i> One-Click Analytical Diagnostics:
            </div>
            <div class="d-flex flex-wrap gap-2">
                <asp:LinkButton ID="btnChipSummary" runat="server" CssClass="ai-prompt-chip d-inline-flex align-items-center" OnClick="BtnPromptChip_Click" CommandArgument="Provide a comprehensive inventory health summary">
                    <i class="bi bi-bar-chart-fill text-primary me-1"></i> Inventory Summary
                </asp:LinkButton>
                <asp:LinkButton ID="btnChipLowStock" runat="server" CssClass="ai-prompt-chip d-inline-flex align-items-center" OnClick="BtnPromptChip_Click" CommandArgument="Which products are running low on stock or completely depleted?">
                    <i class="bi bi-exclamation-triangle-fill text-warning me-1"></i> Low Stock &amp; Shortages
                </asp:LinkButton>
                <asp:LinkButton ID="btnChipFastMoving" runat="server" CssClass="ai-prompt-chip d-inline-flex align-items-center" OnClick="BtnPromptChip_Click" CommandArgument="Which products sell the most and have the highest velocity?">
                    <i class="bi bi-fire text-danger me-1"></i> Fast-Moving Products
                </asp:LinkButton>
                <asp:LinkButton ID="btnChipSlowMoving" runat="server" CssClass="ai-prompt-chip d-inline-flex align-items-center" OnClick="BtnPromptChip_Click" CommandArgument="Which products are slow-moving or stagnant?">
                    <i class="bi bi-snow text-info me-1"></i> Slow-Moving Analysis
                </asp:LinkButton>
                <asp:LinkButton ID="btnChipReorder" runat="server" CssClass="ai-prompt-chip d-inline-flex align-items-center" OnClick="BtnPromptChip_Click" CommandArgument="What are the recommended reorder quantities and procurement costs?">
                    <i class="bi bi-box-seam-fill text-primary me-1"></i> Reorder Quantity (EOQ)
                </asp:LinkButton>
                <asp:LinkButton ID="btnChipTrends" runat="server" CssClass="ai-prompt-chip d-inline-flex align-items-center" OnClick="BtnPromptChip_Click" CommandArgument="Summarize our monthly sales trends and revenue performance">
                    <i class="bi bi-graph-up-arrow text-success me-1"></i> Sales &amp; Revenue Trends
                </asp:LinkButton>
                <asp:LinkButton ID="btnChipValuation" runat="server" CssClass="ai-prompt-chip d-inline-flex align-items-center" OnClick="BtnPromptChip_Click" CommandArgument="What is our current inventory valuation and projected gross profit?">
                    <i class="bi bi-currency-rupee text-success me-1"></i> Inventory Valuation
                </asp:LinkButton>
            </div>
        </div>
    </div>

    <!-- Main Chat Workspace -->
    <div class="ai-chat-card">
        <!-- Message History Stream -->
        <div class="ai-message-pane" id="chatPane">
            <!-- Welcome Assistant Intro Message -->
            <div class="ai-msg assistant">
                <div class="ai-avatar bg-primary text-white">
                    <i class="bi bi-robot"></i>
                </div>
                <div class="bubble">
                    <h6 class="fw-bold mb-1 text-primary">Inventory Pro AI Assistant</h6>
                    <p class="mb-2">
                        Hello! I am your AI Inventory &amp; Stock Intelligence Assistant. I have real-time access to all products, suppliers, purchases, sales, stock levels, and transaction records in your database.
                    </p>
                    <p class="mb-0 small text-muted">
                        Click any of the prompt chips above or ask custom questions in the box below (e.g. <em>"Which monitors need restocking?"</em> or <em>"How much stock is tied up in computer components?"</em>).
                    </p>
                </div>
            </div>

            <!-- Dynamic Conversation Repeater -->
            <asp:Repeater ID="rptChatHistory" runat="server">
                <ItemTemplate>
                    <!-- User Message -->
                    <div class="ai-msg user">
                        <div class="bubble">
                            <strong>You:</strong> <%# Eval("UserPrompt") %>
                        </div>
                    </div>
                    <!-- Assistant Response -->
                    <div class="ai-msg assistant mt-2 mb-3">
                        <div class="ai-avatar bg-primary text-white">
                            <i class="bi bi-robot"></i>
                        </div>
                        <div class="bubble ai-markdown-content w-100">
                            <div class="raw-markdown" style="display: none;"><%# Server.HtmlEncode(Eval("AssistantResponse") != null ? Eval("AssistantResponse").ToString() : "") %></div>
                            <div class="rendered-markdown"></div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>

        <!-- Input Box & Submit -->
        <div class="p-3 bg-white">
            <div class="input-group">
                <asp:TextBox ID="txtQuery" runat="server" CssClass="form-control py-2" placeholder="Ask anything about your stock, products, suppliers, or sales trends..."></asp:TextBox>
                <asp:Button ID="btnAsk" runat="server" Text="Ask AI" CssClass="btn btn-primary px-4 fw-semibold" OnClick="BtnAsk_Click" />
            </div>
            <div class="d-flex justify-content-between align-items-center mt-2 small text-muted">
                <span><i class="bi bi-info-circle me-1"></i> Responses are generated in real-time from your SQL Server database.</span>
                <asp:LinkButton ID="btnClearChat" runat="server" CssClass="text-secondary text-decoration-none" OnClick="BtnClearChat_Click" CausesValidation="false">
                    <i class="bi bi-trash3 me-1"></i> Clear Conversation
                </asp:LinkButton>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="FooterScripts" runat="server">
    <script>
        function renderMarkdownBubbles() {
            const rawElements = document.querySelectorAll('.raw-markdown');
            rawElements.forEach(function (el) {
                const parent = el.closest('.ai-markdown-content');
                if (parent) {
                    const target = parent.querySelector('.rendered-markdown');
                    if (target && !target.dataset.rendered) {
                        target.innerHTML = marked.parse(el.textContent);
                        target.dataset.rendered = "true";
                    }
                }
            });

            // Scroll chat to bottom
            const chatPane = document.getElementById('chatPane');
            if (chatPane) {
                chatPane.scrollTop = chatPane.scrollHeight;
            }
        }

        document.addEventListener("DOMContentLoaded", renderMarkdownBubbles);
    </script>
</asp:Content>

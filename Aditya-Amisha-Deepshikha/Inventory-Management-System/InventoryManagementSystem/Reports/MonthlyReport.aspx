<%@ Page Title="Monthly Financial Analytics" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MonthlyReport.aspx.cs" Inherits="InventoryManagementSystem.Reports.MonthlyReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Page Header & Action -->
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-3 gap-2">
        <div>
            <h3 class="fw-bold mb-1 text-dark">Monthly Financial &amp; Performance Report</h3>
            <p class="text-muted mb-0 small">Month-by-month comparison of procurement expenditure versus sales revenue.</p>
        </div>
        <div class="d-flex gap-2">
            <button type="button" class="btn btn-outline-secondary d-inline-flex align-items-center gap-2" onclick="printReportOrInvoice();">
                <i class="bi bi-printer"></i> Print Financial Statement
            </button>
        </div>
    </div>

    <!-- Year Filter Toolbar -->
    <div class="card-custom mb-4 no-print">
        <div class="card-body p-3">
            <div class="row g-2 align-items-center">
                <div class="col-md-4">
                    <label class="form-label small text-muted mb-1">Select Financial Year</label>
                    <asp:DropDownList ID="ddlYear" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="DdlYear_SelectedIndexChanged">
                    </asp:DropDownList>
                </div>
            </div>
        </div>
    </div>

    <!-- Annual Financial KPI Summary Cards -->
    <div class="row g-3 mb-4">
        <!-- Annual Purchases -->
        <div class="col-md-3 col-sm-6">
            <div class="stat-card">
                <div>
                    <div class="stat-title">Annual Purchases</div>
                    <div class="stat-value text-primary" style="font-size: 1.35rem;"><asp:Label ID="lblAnnualPurchases" runat="server">&#8377;0.00</asp:Label></div>
                </div>
                <div class="stat-icon icon-cyan">
                    <i class="bi bi-cart-check"></i>
                </div>
            </div>
        </div>

        <!-- Annual Sales -->
        <div class="col-md-3 col-sm-6">
            <div class="stat-card">
                <div>
                    <div class="stat-title">Annual Sales Revenue</div>
                    <div class="stat-value text-success" style="font-size: 1.35rem;"><asp:Label ID="lblAnnualSales" runat="server">&#8377;0.00</asp:Label></div>
                </div>
                <div class="stat-icon icon-green">
                    <i class="bi bi-cash-stack"></i>
                </div>
            </div>
        </div>

        <!-- Net Profit / Cashflow -->
        <div class="col-md-3 col-sm-6">
            <div class="stat-card">
                <div>
                    <div class="stat-title">Net Trading Margin</div>
                    <div class="stat-value text-dark" style="font-size: 1.35rem;"><asp:Label ID="lblNetMargin" runat="server">&#8377;0.00</asp:Label></div>
                </div>
                <div class="stat-icon icon-purple">
                    <i class="bi bi-graph-up"></i>
                </div>
            </div>
        </div>

        <!-- Profit Ratio -->
        <div class="col-md-3 col-sm-6">
            <div class="stat-card">
                <div>
                    <div class="stat-title">Gross Operating Margin</div>
                    <div class="stat-value text-dark"><asp:Label ID="lblMarginRatio" runat="server">0.0%</asp:Label></div>
                </div>
                <div class="stat-icon icon-blue">
                    <i class="bi bi-pie-chart-fill"></i>
                </div>
            </div>
        </div>
    </div>

    <!-- Visual Monthly Comparison Chart -->
    <div class="card-custom mb-4">
        <div class="card-header">
            <h5><i class="bi bi-bar-chart-fill text-primary"></i> Monthly Revenue vs. Procurement Expenditure</h5>
        </div>
        <div class="card-body">
            <canvas id="monthlyComparisonChart" height="90"></canvas>
        </div>
    </div>

    <!-- Monthly Detailed Breakdown Table -->
    <div class="card-custom">
        <div class="card-header">
            <h5><i class="bi bi-table text-primary"></i> Annual Month-by-Month Statement</h5>
        </div>
        <div class="card-body p-0">
            <div class="table-custom-wrapper">
                <asp:GridView ID="gvMonthlyFinancials" runat="server" AutoGenerateColumns="False" 
                    CssClass="table table-custom mb-0" GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="MonthName" HeaderText="Month" ItemStyle-CssClass="fw-bold text-dark" />

                        <asp:BoundField DataField="PurchaseOrders" HeaderText="POs Placed" 
                            ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" />

                        <asp:BoundField DataField="PurchaseCost" HeaderText="Total Purchases (&#8377;)" DataFormatString="&#8377;{0:N2}" 
                            ItemStyle-CssClass="text-end text-primary fw-semibold" HeaderStyle-CssClass="text-end" />

                        <asp:BoundField DataField="SalesOrders" HeaderText="Invoices Raised" 
                            ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" />

                        <asp:BoundField DataField="SalesRevenue" HeaderText="Sales Revenue (&#8377;)" DataFormatString="&#8377;{0:N2}" 
                            ItemStyle-CssClass="text-end text-success fw-bold" HeaderStyle-CssClass="text-end" />

                        <asp:BoundField DataField="NetMargin" HeaderText="Net Operating Cashflow" DataFormatString="&#8377;{0:N2}" 
                            ItemStyle-CssClass="text-end fw-bold" HeaderStyle-CssClass="text-end" />

                        <asp:TemplateField HeaderText="Margin %" ItemStyle-CssClass="text-center fw-semibold" HeaderStyle-CssClass="text-center">
                            <ItemTemplate>
                                <span class='<%# Convert.ToDecimal(Eval("MarginRatio")) >= 0 ? "text-success" : "text-danger" %>'>
                                    <%# Eval("MarginRatio", "{0:0.0}%") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="FooterScripts" runat="server">
    <script>
        document.addEventListener("DOMContentLoaded", function () {
            const months = <%= MonthsJson %>;
            const salesData = <%= SalesRevenueJson %>;
            const purchasesData = <%= PurchasesCostJson %>;

            const ctx = document.getElementById('monthlyComparisonChart').getContext('2d');
            new Chart(ctx, {
                type: 'bar',
                data: {
                    labels: months,
                    datasets: [
                        {
                            label: 'Sales Revenue (\u20B9)',
                            data: salesData,
                            backgroundColor: 'rgba(22, 163, 74, 0.75)',
                            borderColor: '#16a34a',
                            borderWidth: 1,
                            borderRadius: 6
                        },
                        {
                            label: 'Purchase Cost (\u20B9)',
                            data: purchasesData,
                            backgroundColor: 'rgba(2, 132, 199, 0.75)',
                            borderColor: '#0284c7',
                            borderWidth: 1,
                            borderRadius: 6
                        }
                    ]
                },
                options: {
                    responsive: true,
                    scales: {
                        y: {
                            beginAtZero: true,
                            ticks: {
                                callback: function (value) { return '\u20B9' + value.toLocaleString(); }
                            }
                        }
                    }
                }
            });
        });
    </script>
</asp:Content>

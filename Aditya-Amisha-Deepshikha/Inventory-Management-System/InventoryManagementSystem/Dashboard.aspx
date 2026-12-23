<%@ Page Title="Dashboard Overview" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="InventoryManagementSystem.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .quick-action-btn {
            font-size: 0.85rem;
            font-weight: 600;
            padding: 0.45rem 0.9rem;
            display: inline-flex;
            align-items: center;
            gap: 0.4rem;
        }
        .chart-container-card {
            position: relative;
            min-height: 280px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Page Header & Quick Actions -->
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-4 gap-3">
        <div>
            <h3 class="fw-bold mb-1 text-dark">Executive Business Dashboard</h3>
            <p class="text-muted mb-0 small">Real-time inventory levels, financial valuation, sales analytics, and stock alerts.</p>
        </div>
        <div class="d-flex flex-wrap gap-2">
            <a href='<%= ResolveUrl("~/Sales/AddSale.aspx") %>' class="btn btn-success quick-action-btn">
                <i class="bi bi-cart-plus-fill"></i> New Sale
            </a>
            <a href='<%= ResolveUrl("~/Purchases/AddPurchase.aspx") %>' class="btn btn-primary quick-action-btn">
                <i class="bi bi-bag-plus-fill"></i> New Purchase
            </a>
            <a href='<%= ResolveUrl("~/Payments/PaymentManagement.aspx") %>' class="btn btn-outline-primary quick-action-btn">
                <i class="bi bi-credit-card-2-front"></i> Process Payment
            </a>
            <a href='<%= ResolveUrl("~/AIAssistant.aspx") %>' class="btn btn-info text-white quick-action-btn">
                <i class="bi bi-robot"></i> AI Analysis
            </a>
        </div>
    </div>

    <!-- Alert Message Panel (if needed) -->
    <asp:Panel ID="pnlDashboardAlert" runat="server" Visible="false" CssClass="alert alert-info alert-dismissible fade show" role="alert">
        <asp:Literal ID="litDashboardAlert" runat="server"></asp:Literal>
        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
    </asp:Panel>

    <!-- 8 Executive KPI Stat Cards -->
    <div class="row g-3 mb-4">
        <!-- Card 1: Total Products -->
        <div class="col-xl-3 col-md-6 col-sm-6">
            <div class="stat-card">
                <div>
                    <div class="stat-title">Catalog Products</div>
                    <div class="stat-value"><asp:Label ID="lblTotalProducts" runat="server">0</asp:Label></div>
                    <div class="small text-muted mt-1">Active inventory SKUs</div>
                </div>
                <div class="stat-icon icon-blue">
                    <i class="bi bi-box-seam"></i>
                </div>
            </div>
        </div>

        <!-- Card 2: Total Suppliers -->
        <div class="col-xl-3 col-md-6 col-sm-6">
            <div class="stat-card">
                <div>
                    <div class="stat-title">Registered Suppliers</div>
                    <div class="stat-value"><asp:Label ID="lblTotalSuppliers" runat="server">0</asp:Label></div>
                    <div class="small text-muted mt-1">Vendor partnerships</div>
                </div>
                <div class="stat-icon icon-purple">
                    <i class="bi bi-truck"></i>
                </div>
            </div>
        </div>

        <!-- Card 3: Total Stock Valuation -->
        <div class="col-xl-3 col-md-6 col-sm-6">
            <div class="stat-card">
                <div>
                    <div class="stat-title text-primary">Total Stock Value</div>
                    <div class="stat-value text-primary" style="font-size: 1.45rem;"><asp:Label ID="lblTotalStockValue" runat="server">&#8377;0.00</asp:Label></div>
                    <div class="small text-muted mt-1"><asp:Label ID="lblTotalUnits" runat="server">0</asp:Label> units on hand</div>
                </div>
                <div class="stat-icon icon-cyan">
                    <i class="bi bi-cash-coin"></i>
                </div>
            </div>
        </div>

        <!-- Card 4: Total Revenue (Sales) -->
        <div class="col-xl-3 col-md-6 col-sm-6">
            <div class="stat-card">
                <div>
                    <div class="stat-title text-success">Total Revenue (Sales)</div>
                    <div class="stat-value text-success" style="font-size: 1.45rem;"><asp:Label ID="lblTotalSales" runat="server">&#8377;0.00</asp:Label></div>
                    <div class="small text-muted mt-1">Cumulative sales billing</div>
                </div>
                <div class="stat-icon icon-green">
                    <i class="bi bi-cash-stack"></i>
                </div>
            </div>
        </div>

        <!-- Card 5: Total Purchases Expense -->
        <div class="col-xl-3 col-md-6 col-sm-6">
            <div class="stat-card">
                <div>
                    <div class="stat-title">Total Purchases</div>
                    <div class="stat-value" style="font-size: 1.45rem;"><asp:Label ID="lblTotalPurchases" runat="server">&#8377;0.00</asp:Label></div>
                    <div class="small text-muted mt-1">Procurement expense</div>
                </div>
                <div class="stat-icon icon-amber">
                    <i class="bi bi-receipt"></i>
                </div>
            </div>
        </div>

        <!-- Card 6: Available Stock Units -->
        <div class="col-xl-3 col-md-6 col-sm-6">
            <div class="stat-card">
                <div>
                    <div class="stat-title">Stock Units</div>
                    <div class="stat-value"><asp:Label ID="lblTotalStock" runat="server">0</asp:Label></div>
                    <div class="small text-muted mt-1">Available in warehouse</div>
                </div>
                <div class="stat-icon icon-blue">
                    <i class="bi bi-boxes"></i>
                </div>
            </div>
        </div>

        <!-- Card 7: Low Stock Products Count -->
        <div class="col-xl-3 col-md-6 col-sm-6">
            <a href='<%= ResolveUrl("~/Reports/LowStock.aspx") %>' class="text-decoration-none">
                <div class="stat-card border-warning border-opacity-50">
                    <div>
                        <div class="stat-title text-warning">Low Stock Alerts</div>
                        <div class="stat-value text-warning"><asp:Label ID="lblLowStockCount" runat="server">0</asp:Label></div>
                        <div class="small text-muted mt-1">Below safety reorder mark</div>
                    </div>
                    <div class="stat-icon icon-amber">
                        <i class="bi bi-exclamation-triangle-fill"></i>
                    </div>
                </div>
            </a>
        </div>

        <!-- Card 8: Out of Stock Products Count -->
        <div class="col-xl-3 col-md-6 col-sm-6">
            <a href='<%= ResolveUrl("~/Reports/LowStock.aspx") %>' class="text-decoration-none">
                <div class="stat-card border-danger border-opacity-50">
                    <div>
                        <div class="stat-title text-danger">Out of Stock</div>
                        <div class="stat-value text-danger"><asp:Label ID="lblOutOfStockCount" runat="server">0</asp:Label></div>
                        <div class="small text-muted mt-1">Zero units remaining</div>
                    </div>
                    <div class="stat-icon icon-red">
                        <i class="bi bi-x-circle-fill"></i>
                    </div>
                </div>
            </a>
        </div>
    </div>

    <!-- Charts Row 1: Monthly Sales & Monthly Purchases -->
    <div class="row g-3 mb-4">
        <!-- Sales Performance Chart -->
        <div class="col-lg-6">
            <div class="card-custom">
                <div class="card-header">
                    <h5><i class="bi bi-graph-up-arrow text-success"></i> Monthly Sales Analytics</h5>
                    <span class="badge bg-light text-muted border"><%: DateTime.Now.Year %></span>
                </div>
                <div class="card-body chart-container-card">
                    <canvas id="salesChart" height="150"></canvas>
                </div>
            </div>
        </div>

        <!-- Purchases Procurement Chart -->
        <div class="col-lg-6">
            <div class="card-custom">
                <div class="card-header">
                    <h5><i class="bi bi-cart-check text-primary"></i> Monthly Purchase Procurement Analytics</h5>
                    <span class="badge bg-light text-muted border"><%: DateTime.Now.Year %></span>
                </div>
                <div class="card-body chart-container-card">
                    <canvas id="purchasesChart" height="150"></canvas>
                </div>
            </div>
        </div>
    </div>

    <!-- Charts Row 2: Category Stock Distribution & Top-Selling Products -->
    <div class="row g-3 mb-4">
        <!-- Product Category Distribution Chart -->
        <div class="col-lg-6">
            <div class="card-custom">
                <div class="card-header">
                    <h5><i class="bi bi-pie-chart-fill text-info"></i> Product Category Stock Distribution</h5>
                    <span class="badge bg-light text-muted border">By Units</span>
                </div>
                <div class="card-body chart-container-card d-flex justify-content-center align-items-center">
                    <div style="max-width: 360px; width: 100%;">
                        <canvas id="categoryChart" height="240"></canvas>
                    </div>
                </div>
            </div>
        </div>

        <!-- Top Selling Products Chart -->
        <div class="col-lg-6">
            <div class="card-custom">
                <div class="card-header">
                    <h5><i class="bi bi-trophy-fill text-warning"></i> Top-Selling Products</h5>
                    <span class="badge bg-light text-muted border">By Units Sold</span>
                </div>
                <div class="card-body chart-container-card">
                    <canvas id="topProductsChart" height="240"></canvas>
                </div>
            </div>
        </div>
    </div>

    <!-- Recent Transactions Row -->
    <div class="row g-3 mb-4">
        <!-- Recent Purchases -->
        <div class="col-lg-6">
            <div class="card-custom">
                <div class="card-header">
                    <h5><i class="bi bi-bag-check text-primary"></i> Recent Purchases</h5>
                    <a href='<%= ResolveUrl("~/Purchases/PurchaseReport.aspx") %>' class="btn btn-sm btn-link text-decoration-none">View All</a>
                </div>
                <div class="card-body p-0">
                    <div class="table-custom-wrapper">
                        <asp:GridView ID="gvRecentPurchases" runat="server" AutoGenerateColumns="False" 
                            CssClass="table table-custom mb-0" EmptyDataText="No purchase transactions recorded yet."
                            GridLines="None">
                            <Columns>
                                <asp:BoundField DataField="PurchaseID" HeaderText="PO #" />
                                <asp:BoundField DataField="SupplierName" HeaderText="Supplier" />
                                <asp:BoundField DataField="PurchaseDate" HeaderText="Date" DataFormatString="{0:dd MMM yyyy}" />
                                <asp:BoundField DataField="TotalAmount" HeaderText="Amount" DataFormatString="&#8377;{0:N2}" ItemStyle-CssClass="fw-bold text-end" HeaderStyle-CssClass="text-end" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>

        <!-- Recent Sales -->
        <div class="col-lg-6">
            <div class="card-custom">
                <div class="card-header">
                    <h5><i class="bi bi-currency-rupee text-success"></i> Recent Sales</h5>
                    <a href='<%= ResolveUrl("~/Sales/SalesReport.aspx") %>' class="btn btn-sm btn-link text-decoration-none">View All</a>
                </div>
                <div class="card-body p-0">
                    <div class="table-custom-wrapper">
                        <asp:GridView ID="gvRecentSales" runat="server" AutoGenerateColumns="False" 
                            CssClass="table table-custom mb-0" EmptyDataText="No sales recorded yet."
                            GridLines="None">
                            <Columns>
                                <asp:BoundField DataField="SaleID" HeaderText="Invoice #" />
                                <asp:BoundField DataField="CustomerName" HeaderText="Customer" />
                                <asp:BoundField DataField="SaleDate" HeaderText="Date" DataFormatString="{0:dd MMM yyyy}" />
                                <asp:BoundField DataField="TotalAmount" HeaderText="Amount" DataFormatString="&#8377;{0:N2}" ItemStyle-CssClass="fw-bold text-success text-end" HeaderStyle-CssClass="text-end" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Critical Low Stock Alerts Section -->
    <div class="row g-3">
        <div class="col-12">
            <div class="card-custom border-danger border-opacity-50">
                <div class="card-header bg-danger bg-opacity-10">
                    <h5 class="text-danger">
                        <i class="bi bi-exclamation-triangle-fill"></i> Critical Stock Alerts
                    </h5>
                    <a href='<%= ResolveUrl("~/Reports/LowStock.aspx") %>' class="btn btn-sm btn-outline-danger">Manage Low Stock</a>
                </div>
                <div class="card-body p-0">
                    <div class="table-custom-wrapper">
                        <asp:GridView ID="gvLowStock" runat="server" AutoGenerateColumns="False" 
                            CssClass="table table-custom mb-0" EmptyDataText="All products have healthy stock levels."
                            GridLines="None">
                            <Columns>
                                <asp:BoundField DataField="ProductID" HeaderText="ID" ItemStyle-Width="60px" />
                                <asp:BoundField DataField="ProductName" HeaderText="Product Name" ItemStyle-CssClass="fw-semibold" />
                                <asp:BoundField DataField="Category" HeaderText="Category" />
                                <asp:BoundField DataField="SupplierName" HeaderText="Primary Supplier" />
                                <asp:BoundField DataField="Quantity" HeaderText="Available" ItemStyle-CssClass="fw-bold text-danger" />
                                <asp:BoundField DataField="MinimumStock" HeaderText="Min Threshold" />
                                <asp:TemplateField HeaderText="Status">
                                    <ItemTemplate>
                                        <span class='<%# Convert.ToInt32(Eval("Quantity")) == 0 ? "badge-stock badge-out-stock" : "badge-stock badge-low-stock" %>'>
                                            <i class='<%# Convert.ToInt32(Eval("Quantity")) == 0 ? "bi bi-x-circle-fill" : "bi bi-exclamation-circle-fill" %>'></i>
                                            <%# Eval("StockStatus") %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Quick Action" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end">
                                    <ItemTemplate>
                                        <a href='<%# ResolveUrl("~/Purchases/AddPurchase.aspx") %>' class="btn btn-xs btn-outline-primary py-1 px-2 small">
                                            <i class="bi bi-cart-plus"></i> Reorder
                                        </a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="FooterScripts" runat="server">
    <script>
        document.addEventListener("DOMContentLoaded", function () {
            // 1. Monthly Sales Chart
            const salesLabels = <%= SalesChartLabelsJson %>;
            const salesData = <%= SalesChartDataJson %>;

            const ctxSales = document.getElementById('salesChart');
            if (ctxSales && salesLabels.length > 0) {
                new Chart(ctxSales, {
                    type: 'line',
                    data: {
                        labels: salesLabels,
                        datasets: [{
                            label: 'Sales Revenue (\u20B9)',
                            data: salesData,
                            borderColor: '#16a34a',
                            backgroundColor: 'rgba(22, 163, 74, 0.1)',
                            borderWidth: 2,
                            fill: true,
                            tension: 0.3,
                            pointBackgroundColor: '#16a34a',
                            pointRadius: 4
                        }]
                    },
                    options: {
                        responsive: true,
                        maintainAspectRatio: false,
                        plugins: {
                            legend: { display: false },
                            tooltip: {
                                callbacks: {
                                    label: function(context) {
                                        return 'Revenue: \u20B9' + Number(context.raw).toLocaleString('en-IN', { minimumFractionDigits: 2 });
                                    }
                                }
                            }
                        },
                        scales: {
                            y: {
                                beginAtZero: true,
                                ticks: {
                                    callback: function(value) { return '\u20B9' + Number(value).toLocaleString('en-IN'); }
                                }
                            }
                        }
                    }
                });
            }

            // 2. Monthly Purchases Chart
            const purchaseLabels = <%= PurchaseChartLabelsJson %>;
            const purchaseData = <%= PurchaseChartDataJson %>;

            const ctxPurchases = document.getElementById('purchasesChart');
            if (ctxPurchases && purchaseLabels.length > 0) {
                new Chart(ctxPurchases, {
                    type: 'bar',
                    data: {
                        labels: purchaseLabels,
                        datasets: [{
                            label: 'Procurement Expense (\u20B9)',
                            data: purchaseData,
                            backgroundColor: '#0284c7',
                            borderColor: '#0284c7',
                            borderWidth: 1,
                            borderRadius: 6
                        }]
                    },
                    options: {
                        responsive: true,
                        maintainAspectRatio: false,
                        plugins: {
                            legend: { display: false },
                            tooltip: {
                                callbacks: {
                                    label: function(context) {
                                        return 'Expense: \u20B9' + Number(context.raw).toLocaleString('en-IN', { minimumFractionDigits: 2 });
                                    }
                                }
                            }
                        },
                        scales: {
                            y: {
                                beginAtZero: true,
                                ticks: {
                                    callback: function(value) { return '\u20B9' + Number(value).toLocaleString('en-IN'); }
                                }
                            }
                        }
                    }
                });
            }

            // 3. Category Distribution Doughnut Chart
            const categoryLabels = <%= CategoryChartLabelsJson %>;
            const categoryData = <%= CategoryChartDataJson %>;

            const ctxCategory = document.getElementById('categoryChart');
            if (ctxCategory && categoryLabels.length > 0) {
                new Chart(ctxCategory, {
                    type: 'doughnut',
                    data: {
                        labels: categoryLabels,
                        datasets: [{
                            data: categoryData,
                            backgroundColor: ['#0284c7', '#16a34a', '#d97706', '#9333ea', '#0d9488', '#dc2626', '#f59e0b'],
                            borderWidth: 2,
                            borderColor: '#ffffff'
                        }]
                    },
                    options: {
                        responsive: true,
                        maintainAspectRatio: false,
                        plugins: {
                            legend: {
                                position: 'bottom',
                                labels: { boxWidth: 12, padding: 10 }
                            },
                            tooltip: {
                                callbacks: {
                                    label: function(context) {
                                        return ' ' + context.label + ': ' + context.raw + ' units';
                                    }
                                }
                            }
                        },
                        cutout: '65%'
                    }
                });
            }

            // 4. Top Selling Products Horizontal Bar Chart
            const topProductsLabels = <%= TopProductsLabelsJson %>;
            const topProductsData = <%= TopProductsDataJson %>;

            const ctxTopProducts = document.getElementById('topProductsChart');
            if (ctxTopProducts && topProductsLabels.length > 0) {
                new Chart(ctxTopProducts, {
                    type: 'bar',
                    indexAxis: 'y',
                    data: {
                        labels: topProductsLabels,
                        datasets: [{
                            label: 'Units Sold',
                            data: topProductsData,
                            backgroundColor: '#f59e0b',
                            borderRadius: 4
                        }]
                    },
                    options: {
                        responsive: true,
                        maintainAspectRatio: false,
                        plugins: {
                            legend: { display: false },
                            tooltip: {
                                callbacks: {
                                    label: function(context) {
                                        return 'Sold: ' + context.raw + ' units';
                                    }
                                }
                            }
                        },
                        scales: {
                            x: {
                                beginAtZero: true,
                                ticks: { precision: 0 }
                            }
                        }
                    }
                });
            }
        });
    </script>
</asp:Content>

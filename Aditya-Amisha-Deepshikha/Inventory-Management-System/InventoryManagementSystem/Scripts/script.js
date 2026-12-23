/**
 * Inventory and Stock Management System - Main JavaScript
 * Team 4 MCA Project
 */

document.addEventListener("DOMContentLoaded", function () {
    // 1. Sidebar Toggle Functionality
    const sidebarToggleBtn = document.getElementById("sidebarCollapse");
    const sidebar = document.getElementById("sidebar");

    if (sidebarToggleBtn && sidebar) {
        sidebarToggleBtn.addEventListener("click", function () {
            sidebar.classList.toggle("collapsed");
        });
    }

    // 2. Auto-fade alerts after 5 seconds
    const alerts = document.querySelectorAll(".alert-dismissible");
    alerts.forEach(function (alert) {
        setTimeout(function () {
            const bsAlert = bootstrap.Alert.getOrCreateInstance(alert);
            if (bsAlert) {
                bsAlert.close();
            }
        }, 5000);
    });
});

/**
 * Universal confirmation dialog before destructive actions (Delete, Void)
 */
function confirmAction(message) {
    return confirm(message || "Are you sure you want to proceed with this action?");
}

/**
 * Helper to trigger print dialog for reports and invoices
 */
function printReportOrInvoice() {
    window.print();
}

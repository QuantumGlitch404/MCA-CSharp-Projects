<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PaymentReceipt.aspx.cs" Inherits="PaymentReceipt" %>
<!DOCTYPE html><html lang="en"><head runat="server"><meta charset="utf-8"/><title>Payment Receipt | Campus Transit</title><style>
body{font-family:Arial,sans-serif;color:#111;background:#fff;max-width:800px;margin:34px auto;padding:24px}h1{font-size:24px;margin-bottom:6px}h2{font-size:18px;border-bottom:1px solid #aaa;padding-bottom:8px}table{border-collapse:collapse;width:100%;margin:24px 0}th,td{padding:12px;border-bottom:1px solid #ddd;text-align:left}th{width:34%}p{line-height:1.5}.muted{color:#555;font-size:13px}.actions{margin-top:24px}@media print{.actions{display:none}}</style></head><body>
<h1>Campus Transit</h1><p class="muted">College Bus Transport and Pass Management System</p><h2>Payment Receipt</h2>
<asp:Literal ID="litReceipt" runat="server"/><p class="muted">Computer-generated receipt for academic demonstration. For a gateway payment, the external provider is the authoritative payment record.</p>
<div class="actions"><button onclick="window.print()">Print Receipt</button> <a href="Passes.aspx">Back to Passes</a></div>
</body></html>

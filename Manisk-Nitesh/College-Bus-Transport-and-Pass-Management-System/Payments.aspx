<%@ Page Title="Online Payments" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Payments.aspx.cs" Inherits="Payments" %>
<asp:Content ID="c" ContentPlaceHolderID="MainContent" runat="server">
<script src="https://checkout.razorpay.com/v1/checkout.js"></script>
<div class="page-lead"><div><div class="eyebrow">Payment Processing</div><h1>Online Payments</h1><p class="muted">Optional Razorpay checkout with server-side payment verification.</p></div></div>
<div class="card"><div class="card-header"><h2>Pay for Bus Pass</h2><asp:Literal ID="litGateway" runat="server"/></div>
<p class="page-note">Real payments require a Razorpay test/live key pair. No charge is made until Checkout is explicitly completed. Use test keys for demonstrations.</p>
<label>Unpaid Bus Pass</label><asp:DropDownList ID="ddlPass" runat="server" CssClass="select" style="max-width:600px"/>
<asp:HiddenField ID="hidOrder" runat="server"/><asp:HiddenField ID="hidPayment" runat="server"/><asp:HiddenField ID="hidSignature" runat="server"/>
<asp:Label ID="lblMessage" runat="server" EnableViewState="false"/>
<div class="form-actions"><asp:Button ID="btnPay" runat="server" Text="Open Razorpay Checkout" CssClass="btn btn-primary" OnClick="btnPay_Click"/>
<asp:LinkButton ID="btnVerify" runat="server" Text="Confirm Payment" OnClick="btnVerify_Click" style="display:none"/></div></div>
<div class="card"><div class="card-header"><h2>Payment History</h2></div><asp:GridView ID="gvPayments" runat="server" CssClass="data-grid" GridLines="None" AutoGenerateColumns="false" EmptyDataText="No online orders yet."><Columns>
<asp:BoundField DataField="PassNumber" HeaderText="Pass"/><asp:BoundField DataField="ProviderOrderId" HeaderText="Order ID"/><asp:BoundField DataField="PaymentId" HeaderText="Payment ID"/><asp:BoundField DataField="Amount" HeaderText="INR" DataFormatString="{0:N2}"/><asp:BoundField DataField="Status" HeaderText="Status"/>
</Columns></asp:GridView></div></asp:Content>

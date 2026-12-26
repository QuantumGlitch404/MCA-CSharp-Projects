<%@ Page Title="Import and Export" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="ImportExport.aspx.cs" Inherits="ImportExport" %>
<asp:Content ID="c" ContentPlaceHolderID="MainContent" runat="server">
<div class="page-lead"><div><div class="eyebrow">Data Tools</div><h1>Import and Export</h1><p class="muted">Transfer student and bus data using CSV files.</p></div></div>
<div class="card"><div class="card-header"><h2>CSV Import / Export</h2></div>
<p class="page-note">Choose the data type. Imports only add new enrollment numbers or bus numbers; existing records are preserved. Maximum 500 records / 1 MB per import.</p>
<label>Data Type</label><asp:DropDownList ID="ddlType" runat="server" CssClass="select" style="max-width:350px"><asp:ListItem Value="Students">Students</asp:ListItem><asp:ListItem Value="Buses">Buses</asp:ListItem></asp:DropDownList>
<label>CSV File</label><asp:FileUpload ID="fileCsv" runat="server" CssClass="field" style="max-width:600px"/>
<asp:Label ID="lblMessage" runat="server" EnableViewState="false"/>
<div class="form-actions"><asp:Button ID="btnImport" runat="server" Text="Import CSV" CssClass="btn btn-primary" OnClick="btnImport_Click"/><asp:Button ID="btnExport" runat="server" Text="Export CSV" CssClass="btn" OnClick="btnExport_Click"/></div>
<p class="page-note">Students columns: EnrollmentNo,FullName,Course,Semester,Phone,IsActive (0/1). Buses columns: BusNumber,Capacity,DriverName,ContactPhone,IsActive (0/1).</p></div>
</asp:Content>

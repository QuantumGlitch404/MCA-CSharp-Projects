<%@ Page Title="Admin Panel - Employee Management" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminPanel.aspx.cs" Inherits="InventoryManagementSystem.Admin.AdminPanel" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .emp-avatar {
            width: 38px;
            height: 38px;
            border-radius: 10px;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            font-weight: 700;
            font-size: 0.88rem;
            flex-shrink: 0;
        }
        .role-pill-main {
            background: #1e293b;
            color: #fbbf24;
            border: 1px solid #334155;
            font-weight: 600;
            padding: 0.3rem 0.65rem;
            border-radius: 99px;
            font-size: 0.76rem;
        }
        .role-pill-manager {
            background: #eff6ff;
            color: #1d4ed8;
            border: 1px solid #bfdbfe;
            font-weight: 600;
            padding: 0.3rem 0.65rem;
            border-radius: 99px;
            font-size: 0.76rem;
        }
        .role-pill-employee {
            background: #f1f5f9;
            color: #334155;
            border: 1px solid #cbd5e1;
            font-weight: 600;
            padding: 0.3rem 0.65rem;
            border-radius: 99px;
            font-size: 0.76rem;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Breadcrumb -->
    <nav aria-label="breadcrumb" class="mb-3">
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href='<%= ResolveUrl("~/Dashboard.aspx") %>'>Dashboard</a></li>
            <li class="breadcrumb-item active" aria-current="page">Admin Panel</li>
        </ol>
    </nav>

    <!-- Page Header -->
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-4 gap-3">
        <div>
            <div class="d-flex align-items-center gap-2 mb-1">
                <h3 class="fw-bold mb-0 text-dark">
                    <i class="bi bi-shield-lock-fill text-primary me-1"></i> Main Admin Panel
                </h3>
                <span class="role-pill-main"><i class="bi bi-star-fill me-1"></i>Main Admin Only</span>
            </div>
            <p class="text-muted mb-0 small">Add or remove employees, assign roles, suspend access, and manage team credentials.</p>
        </div>
        <div>
            <button type="button" class="btn btn-primary d-inline-flex align-items-center gap-2 fw-semibold" data-bs-toggle="modal" data-bs-target="#addEmployeeModal">
                <i class="bi bi-person-plus-fill"></i> Add Employee
            </button>
        </div>
    </div>

    <!-- Alert Panel -->
    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
        <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
    </asp:Panel>

    <!-- KPI Cards -->
    <div class="row g-3 mb-4">
        <div class="col-sm-6 col-xl-3">
            <div class="stat-card">
                <div>
                    <div class="stat-title">Total Accounts</div>
                    <div class="stat-value"><asp:Label ID="lblTotalUsers" runat="server">0</asp:Label></div>
                </div>
                <div class="stat-icon icon-blue">
                    <i class="bi bi-people-fill"></i>
                </div>
            </div>
        </div>
        <div class="col-sm-6 col-xl-3">
            <div class="stat-card">
                <div>
                    <div class="stat-title">Main Admins</div>
                    <div class="stat-value"><asp:Label ID="lblAdminCount" runat="server">0</asp:Label></div>
                </div>
                <div class="stat-icon icon-purple">
                    <i class="bi bi-shield-fill-check"></i>
                </div>
            </div>
        </div>
        <div class="col-sm-6 col-xl-3">
            <div class="stat-card">
                <div>
                    <div class="stat-title">Active Employees</div>
                    <div class="stat-value text-success"><asp:Label ID="lblActiveEmployees" runat="server">0</asp:Label></div>
                </div>
                <div class="stat-icon icon-green">
                    <i class="bi bi-person-check-fill"></i>
                </div>
            </div>
        </div>
        <div class="col-sm-6 col-xl-3">
            <div class="stat-card">
                <div>
                    <div class="stat-title">Suspended</div>
                    <div class="stat-value text-danger"><asp:Label ID="lblSuspendedCount" runat="server">0</asp:Label></div>
                </div>
                <div class="stat-icon icon-red">
                    <i class="bi bi-person-slash"></i>
                </div>
            </div>
        </div>
    </div>

    <!-- Search & Filter Bar -->
    <div class="card-custom mb-4">
        <div class="card-body p-3">
            <div class="row g-2 align-items-end">
                <div class="col-md-5">
                    <label class="form-label small text-muted mb-1">Search Employee</label>
                    <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search by name, username, email, or department..."></asp:TextBox>
                </div>
                <div class="col-md-3">
                    <label class="form-label small text-muted mb-1">Filter by Role</label>
                    <asp:DropDownList ID="ddlRoleFilter" runat="server" CssClass="form-select">
                        <asp:ListItem Text="All Roles" Value=""></asp:ListItem>
                        <asp:ListItem Text="Main Admin" Value="Main Admin"></asp:ListItem>
                        <asp:ListItem Text="Manager" Value="Manager"></asp:ListItem>
                        <asp:ListItem Text="Employee" Value="Employee"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-md-4 d-flex gap-2">
                    <asp:Button ID="btnFilter" runat="server" Text="Search" CssClass="btn btn-primary fw-semibold px-4" OnClick="BtnFilter_Click" CausesValidation="false" />
                    <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-outline-secondary" OnClick="BtnReset_Click" CausesValidation="false" />
                </div>
            </div>
        </div>
    </div>

    <!-- Employees Directory Table -->
    <div class="card-custom">
        <div class="card-header d-flex justify-content-between align-items-center">
            <h5><i class="bi bi-person-lines-fill text-primary me-1"></i> Team &amp; Employee Directory</h5>
            <span class="badge bg-light text-muted border">
                Total shown: <asp:Label ID="lblShownCount" runat="server" CssClass="fw-bold text-dark">0</asp:Label>
            </span>
        </div>
        <div class="card-body p-0">
            <div class="table-custom-wrapper">
                <asp:GridView ID="gvEmployees" runat="server" AutoGenerateColumns="False"
                    DataKeyNames="UserID" CssClass="table table-custom mb-0 align-middle"
                    EmptyDataText="No employees found matching your search criteria."
                    GridLines="None" OnRowCommand="GvEmployees_RowCommand">
                    <Columns>
                        <asp:TemplateField HeaderText="Employee">
                            <ItemTemplate>
                                <div class="d-flex align-items-center gap-2">
                                    <div class="emp-avatar <%# GetAvatarClass(Eval("Role").ToString()) %>">
                                        <%# GetInitials(Eval("FullName") != DBNull.Value ? Eval("FullName").ToString() : Eval("Username").ToString()) %>
                                    </div>
                                    <div>
                                        <div class="fw-bold text-dark">
                                            <%# Server.HtmlEncode(Eval("FullName") != DBNull.Value && !string.IsNullOrEmpty(Eval("FullName").ToString()) ? Eval("FullName").ToString() : Eval("Username").ToString()) %>
                                        </div>
                                        <div class="small text-muted">
                                            @<%# Server.HtmlEncode(Eval("Username").ToString()) %>
                                            <%# Eval("Department") != DBNull.Value && !string.IsNullOrEmpty(Eval("Department").ToString()) ? " &bull; " + Server.HtmlEncode(Eval("Department").ToString()) : "" %>
                                        </div>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Contact">
                            <ItemTemplate>
                                <div class="small text-dark">
                                    <i class="bi bi-envelope me-1 text-muted"></i><%# Server.HtmlEncode(Eval("Email") != DBNull.Value ? Eval("Email").ToString() : "-") %>
                                </div>
                                <div class="small text-muted">
                                    <i class="bi bi-telephone me-1"></i><%# Server.HtmlEncode(Eval("MobileNumber") != DBNull.Value && !string.IsNullOrEmpty(Eval("MobileNumber").ToString()) ? Eval("MobileNumber").ToString() : "-") %>
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Role">
                            <ItemTemplate>
                                <%# GetRoleBadgeHtml(Eval("Role").ToString()) %>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Status" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                            <ItemTemplate>
                                <%# Convert.ToBoolean(Eval("IsActive")) 
                                    ? "<span class='badge bg-success bg-opacity-10 text-success border border-success border-opacity-25 px-2 py-1'><i class='bi bi-check-circle-fill me-1'></i>Active</span>" 
                                    : "<span class='badge bg-danger bg-opacity-10 text-danger border border-danger border-opacity-25 px-2 py-1'><i class='bi bi-slash-circle-fill me-1'></i>Suspended</span>" %>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="2FA" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                            <ItemTemplate>
                                <%# Convert.ToBoolean(Eval("TwoFactorEnabled"))
                                    ? "<span class='badge bg-primary bg-opacity-10 text-primary'>Enabled</span>"
                                    : "<span class='text-muted small'>Off</span>" %>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Last Login">
                            <ItemTemplate>
                                <span class="small text-muted">
                                    <%# Eval("LastLoginDate") != DBNull.Value ? Convert.ToDateTime(Eval("LastLoginDate")).ToString("dd MMM yyyy, hh:mm tt") : "Never" %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" ItemStyle-Width="240px">
                            <ItemTemplate>
                                <asp:PlaceHolder ID="phProtected" runat="server" Visible='<%# IsProtectedAccount(Convert.ToInt32(Eval("UserID")), Eval("Role").ToString()) %>'>
                                    <span class="badge bg-light text-muted border px-2 py-1">
                                        <i class="bi bi-lock-fill me-1"></i>Protected Account
                                    </span>
                                </asp:PlaceHolder>

                                <asp:PlaceHolder ID="phActions" runat="server" Visible='<%# !IsProtectedAccount(Convert.ToInt32(Eval("UserID")), Eval("Role").ToString()) %>'>
                                    <div class="d-inline-flex gap-1">
                                        <asp:LinkButton ID="btnEditEmp" runat="server" CommandName="OpenEdit"
                                            CommandArgument='<%# Eval("UserID") %>' CssClass="btn btn-sm btn-outline-primary"
                                            CausesValidation="false" title="Edit Role / Reset Password">
                                            <i class="bi bi-pencil-square"></i>
                                        </asp:LinkButton>

                                        <asp:LinkButton ID="btnToggleActive" runat="server" CommandName="ToggleStatus"
                                            CommandArgument='<%# Eval("UserID") %>'
                                            CssClass='<%# Convert.ToBoolean(Eval("IsActive")) ? "btn btn-sm btn-outline-warning" : "btn btn-sm btn-outline-success" %>'
                                            CausesValidation="false"
                                            title='<%# Convert.ToBoolean(Eval("IsActive")) ? "Suspend Employee" : "Activate Employee" %>'>
                                            <i class='<%# Convert.ToBoolean(Eval("IsActive")) ? "bi bi-pause-circle" : "bi bi-play-circle" %>'></i>
                                        </asp:LinkButton>

                                        <asp:LinkButton ID="btnRemoveEmp" runat="server" CommandName="RemoveEmployee"
                                            CommandArgument='<%# Eval("UserID") %>' CssClass="btn btn-sm btn-outline-danger"
                                            CausesValidation="false" title="Permanently Remove Employee"
                                            OnClientClick="return confirm('Permanently remove this employee? They will immediately lose access to the system.');">
                                            <i class="bi bi-trash3-fill"></i> Remove
                                        </asp:LinkButton>
                                    </div>
                                </asp:PlaceHolder>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>

    <!-- Modal 1: Add New Employee -->
    <div class="modal fade" id="addEmployeeModal" tabindex="-1" aria-labelledby="addEmployeeModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content border-0 shadow-lg">
                <div class="modal-header bg-light">
                    <h5 class="modal-title fw-bold" id="addEmployeeModalLabel">
                        <i class="bi bi-person-plus-fill text-primary me-2"></i>Add New Employee
                    </h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body p-4">
                    <div class="row g-3">
                        <div class="col-md-6">
                            <label class="form-label" for="txtNewFullName">Full Name <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtNewFullName" runat="server" CssClass="form-control" placeholder="e.g. Rahul Sharma"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvNewFullName" runat="server" ControlToValidate="txtNewFullName"
                                ErrorMessage="Full name is required." CssClass="text-danger val-error" Display="Dynamic" ValidationGroup="vgAddEmp"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-6">
                            <label class="form-label" for="txtNewUsername">Username <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtNewUsername" runat="server" CssClass="form-control" placeholder="e.g. rahul_staff"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvNewUsername" runat="server" ControlToValidate="txtNewUsername"
                                ErrorMessage="Username is required." CssClass="text-danger val-error" Display="Dynamic" ValidationGroup="vgAddEmp"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-7">
                            <label class="form-label" for="txtNewEmail">Email Address <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtNewEmail" runat="server" CssClass="form-control" TextMode="Email" placeholder="employee@company.com"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvNewEmail" runat="server" ControlToValidate="txtNewEmail"
                                ErrorMessage="Email is required." CssClass="text-danger val-error" Display="Dynamic" ValidationGroup="vgAddEmp"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-5">
                            <label class="form-label" for="txtNewMobile">Mobile Number</label>
                            <asp:TextBox ID="txtNewMobile" runat="server" CssClass="form-control" placeholder="10-digit mobile"></asp:TextBox>
                        </div>
                        <div class="col-md-6">
                            <label class="form-label" for="ddlNewRole">Assigned Role <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlNewRole" runat="server" CssClass="form-select">
                                <asp:ListItem Text="Employee (Staff / POS)" Value="Employee" Selected="True"></asp:ListItem>
                                <asp:ListItem Text="Manager (Inventory Lead)" Value="Manager"></asp:ListItem>
                                <asp:ListItem Text="Main Admin (Full Access)" Value="Main Admin"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-6">
                            <label class="form-label" for="txtNewDepartment">Department</label>
                            <asp:TextBox ID="txtNewDepartment" runat="server" CssClass="form-control" placeholder="e.g. Sales, Warehouse"></asp:TextBox>
                        </div>
                        <div class="col-12">
                            <label class="form-label" for="txtNewPassword">Initial Password <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Minimum 6 characters"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvNewPassword" runat="server" ControlToValidate="txtNewPassword"
                                ErrorMessage="Password is required." CssClass="text-danger val-error" Display="Dynamic" ValidationGroup="vgAddEmp"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-12">
                            <div class="form-check">
                                <asp:CheckBox ID="chkNew2FA" runat="server" CssClass="form-check-input" />
                                <label class="form-check-label small text-muted" for="chkNew2FA">Require 2-Step Email OTP on login</label>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer bg-light">
                    <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnCreateEmployee" runat="server" Text="Create Employee Account" CssClass="btn btn-primary fw-semibold"
                        ValidationGroup="vgAddEmp" OnClick="BtnCreateEmployee_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- Modal 2: Edit Employee Role / Reset Password -->
    <div class="modal fade" id="editEmployeeModal" tabindex="-1" aria-labelledby="editEmployeeModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content border-0 shadow-lg">
                <div class="modal-header bg-light">
                    <h5 class="modal-title fw-bold" id="editEmployeeModalLabel">
                        <i class="bi bi-pencil-square text-primary me-2"></i>Manage Employee
                    </h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body p-4">
                    <asp:HiddenField ID="hfEditUserId" runat="server" />
                    <div class="mb-3 p-2 bg-light rounded border small">
                        Editing account: <strong class="text-dark"><asp:Literal ID="litEditEmpName" runat="server"></asp:Literal></strong>
                    </div>
                    <div class="mb-3">
                        <label class="form-label" for="ddlEditRole">Role</label>
                        <asp:DropDownList ID="ddlEditRole" runat="server" CssClass="form-select">
                            <asp:ListItem Text="Employee (Staff / POS)" Value="Employee"></asp:ListItem>
                            <asp:ListItem Text="Manager (Inventory Lead)" Value="Manager"></asp:ListItem>
                            <asp:ListItem Text="Main Admin (Full Access)" Value="Main Admin"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="mb-3">
                        <label class="form-label" for="txtEditDepartment">Department</label>
                        <asp:TextBox ID="txtEditDepartment" runat="server" CssClass="form-control" placeholder="e.g. Sales, Warehouse"></asp:TextBox>
                    </div>
                    <div class="mb-1">
                        <label class="form-label" for="txtEditPassword">Reset Password <span class="text-muted small fw-normal">(Optional - leave blank to keep current)</span></label>
                        <asp:TextBox ID="txtEditPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Enter new password to reset"></asp:TextBox>
                    </div>
                </div>
                <div class="modal-footer bg-light">
                    <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnSaveEditEmp" runat="server" Text="Save Changes" CssClass="btn btn-primary fw-semibold"
                        CausesValidation="false" OnClick="BtnSaveEditEmp_Click" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="FooterScripts" runat="server">
</asp:Content>

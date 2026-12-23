<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="InventoryManagementSystem.Register" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <meta http-equiv="Cache-Control" content="no-cache, no-store, must-revalidate" />
    <meta http-equiv="Pragma" content="no-cache" />
    <meta http-equiv="Expires" content="0" />
    <title>Create an account - Inventory Pro</title>

    <!-- Editorial & Humanistic Typography -->
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin />
    <link href="https://fonts.googleapis.com/css2?family=DM+Sans:ital,opsz,wght@0,9..40,400;0,9..40,500;0,9..40,600;1,9..40,400&family=Instrument+Serif:ital@0;1&display=swap" rel="stylesheet" />

    <% if (IsGoogleAuthConfigured) { %>
    <script src="https://accounts.google.com/gsi/client" async defer></script>
    <% } %>

    <style>
        *, *::before, *::after {
            box-sizing: border-box;
        }

        :root {
            --paper: #F7F5F0;
            --surface: #FFFFFF;
            --ink: #1A1917;
            --ink-soft: #59554E;
            --ink-muted: #868076;
            --border: #DFDAD0;
            --border-hover: #C8C1B4;
            --accent: #1C2E2A;
            --danger: #B43C32;
            --danger-bg: #FCF2F1;
            --danger-border: #F2D3D0;
            --success: #255944;
            --success-bg: #F0F7F4;
            --success-border: #CBE3D8;
            --warning: #8A5A1B;
            --warning-bg: #FDF8EE;
            --warning-border: #F0DFB8;
        }

        html, body {
            margin: 0;
            padding: 0;
            min-height: 100vh;
            background-color: var(--paper);
            color: var(--ink);
            font-family: 'DM Sans', -apple-system, BlinkMacSystemFont, sans-serif;
            -webkit-font-smoothing: antialiased;
            -moz-osx-font-smoothing: grayscale;
        }

        .auth-shell {
            display: grid;
            grid-template-columns: minmax(400px, 45%) 1fr;
            min-height: 100vh;
            width: 100%;
        }

        /* Left Framed Editorial Visual Panel */
        .auth-visual-col {
            padding: 18px;
            display: flex;
            min-height: 100vh;
        }

        .auth-visual-frame {
            position: relative;
            width: 100%;
            height: 100%;
            border-radius: 22px;
            overflow: hidden;
            background-color: #212A2B;
            background-image: url('Content/images/login-editorial.jpg');
            background-size: cover;
            background-position: center;
            display: flex;
            flex-direction: column;
            justify-content: space-between;
            padding: 34px 36px;
            box-shadow: inset 0 0 0 1px rgba(255, 255, 255, 0.12);
        }

        .auth-visual-frame::before {
            content: '';
            position: absolute;
            inset: 0;
            background: linear-gradient(
                180deg,
                rgba(18, 22, 21, 0.44) 0%,
                rgba(18, 22, 21, 0.05) 36%,
                rgba(16, 19, 18, 0.18) 62%,
                rgba(14, 17, 16, 0.78) 100%
            );
            pointer-events: none;
        }

        .visual-brand,
        .visual-footer {
            position: relative;
            z-index: 2;
        }

        .brand-mark {
            display: inline-flex;
            align-items: center;
            gap: 10px;
            text-decoration: none;
            color: #FAF8F4;
        }

        .brand-mark-dark {
            color: var(--ink);
        }

        .brand-icon-svg {
            width: 28px;
            height: 28px;
            display: flex;
            align-items: center;
            justify-content: center;
            border-radius: 7px;
            background: rgba(250, 248, 244, 0.16);
            backdrop-filter: blur(8px);
            border: 1px solid rgba(250, 248, 244, 0.22);
        }

        .brand-mark-dark .brand-icon-svg {
            background: var(--ink);
            color: var(--paper);
            border: none;
        }

        .brand-wordmark {
            font-size: 15px;
            font-weight: 600;
            letter-spacing: -0.015em;
        }

        .visual-quote {
            font-family: 'Instrument Serif', Georgia, serif;
            font-size: clamp(1.75rem, 2.25vw, 2.3rem);
            line-height: 1.18;
            font-weight: 400;
            color: #FAF8F4;
            margin: 0 0 14px 0;
            max-width: 420px;
            letter-spacing: -0.01em;
        }

        .visual-quote em {
            font-style: italic;
            color: #E7DEC9;
        }

        .visual-meta {
            display: flex;
            align-items: center;
            gap: 10px;
            font-size: 12.5px;
            color: rgba(250, 248, 244, 0.72);
            letter-spacing: 0.02em;
        }

        .visual-meta-dot {
            width: 3px;
            height: 3px;
            border-radius: 50%;
            background: rgba(250, 248, 244, 0.5);
        }

        /* Right Form Column */
        .auth-form-col {
            display: flex;
            flex-direction: column;
            justify-content: center;
            align-items: center;
            padding: 36px 28px;
        }

        .mobile-brand {
            display: none;
            margin-bottom: 24px;
        }

        .auth-form-inner {
            width: 100%;
            max-width: 440px;
            animation: fadeUp 0.45s cubic-bezier(0.22, 1, 0.36, 1) both;
        }

        @keyframes fadeUp {
            from { opacity: 0; transform: translateY(10px); }
            to { opacity: 1; transform: translateY(0); }
        }

        .auth-heading {
            font-family: 'Instrument Serif', Georgia, serif;
            font-size: 2.4rem;
            font-weight: 400;
            line-height: 1.08;
            letter-spacing: -0.02em;
            color: var(--ink);
            margin: 0 0 8px 0;
        }

        .auth-subtitle {
            font-size: 14.5px;
            color: var(--ink-soft);
            margin: 0 0 26px 0;
            line-height: 1.5;
        }

        /* Editorial Alert Styling */
        .alert {
            position: relative;
            padding: 12px 38px 12px 14px;
            border-radius: 10px;
            font-size: 13.5px;
            line-height: 1.45;
            margin-bottom: 20px;
            border: 1px solid transparent;
        }

        .alert-danger {
            background-color: var(--danger-bg);
            border-color: var(--danger-border);
            color: var(--danger);
        }

        .alert-success {
            background-color: var(--success-bg);
            border-color: var(--success-border);
            color: var(--success);
        }

        .alert-warning, .alert-info {
            background-color: var(--warning-bg);
            border-color: var(--warning-border);
            color: var(--warning);
        }

        .alert-close-btn {
            position: absolute;
            top: 10px;
            right: 10px;
            background: transparent;
            border: none;
            color: currentColor;
            opacity: 0.6;
            cursor: pointer;
            padding: 4px;
            line-height: 1;
            font-size: 16px;
        }

        .alert-close-btn:hover {
            opacity: 1;
        }

        /* Form Layout */
        .field-row {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 14px;
        }

        .field-group {
            margin-bottom: 16px;
        }

        .field-label {
            display: block;
            font-size: 13px;
            font-weight: 500;
            color: var(--ink);
            margin-bottom: 6px;
        }

        .input-wrap {
            position: relative;
        }

        .text-input {
            width: 100%;
            height: 44px;
            padding: 0 13px;
            font-family: inherit;
            font-size: 14px;
            color: var(--ink);
            background-color: var(--surface);
            border: 1px solid var(--border);
            border-radius: 10px;
            outline: none;
            transition: border-color 0.18s ease, box-shadow 0.18s ease;
        }

        .text-input::placeholder {
            color: #A8A298;
        }

        .text-input:hover {
            border-color: var(--border-hover);
        }

        .text-input:focus {
            border-color: var(--ink);
            box-shadow: 0 0 0 3px rgba(26, 25, 23, 0.08);
        }

        .text-input.has-action {
            padding-right: 40px;
        }

        .pw-toggle {
            position: absolute;
            right: 6px;
            top: 50%;
            transform: translateY(-50%);
            width: 30px;
            height: 30px;
            border: none;
            background: transparent;
            color: var(--ink-muted);
            cursor: pointer;
            border-radius: 7px;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            transition: color 0.15s ease, background-color 0.15s ease;
        }

        .pw-toggle:hover {
            color: var(--ink);
            background-color: rgba(26, 25, 23, 0.05);
        }

        /* Respects ASP.NET inline display:none - NO !important */
        .field-error {
            display: block;
            font-size: 12.2px;
            color: var(--danger);
            margin-top: 5px;
        }

        /* Tactile Primary Button */
        .btn-submit {
            width: 100%;
            height: 46px;
            margin-top: 8px;
            border: none;
            border-radius: 10px;
            background-color: var(--ink);
            color: #FAF9F6;
            font-family: inherit;
            font-size: 14.5px;
            font-weight: 500;
            letter-spacing: -0.005em;
            cursor: pointer;
            transition: background-color 0.18s ease, transform 0.15s ease, box-shadow 0.18s ease;
        }

        .btn-submit:hover {
            background-color: #2C2A27;
            transform: translateY(-1px);
            box-shadow: 0 6px 16px -4px rgba(26, 25, 23, 0.22);
        }

        .btn-submit:active {
            transform: translateY(0);
            box-shadow: none;
        }

        .divider {
            display: flex;
            align-items: center;
            gap: 14px;
            margin: 22px 0 18px 0;
            color: var(--ink-muted);
            font-size: 12px;
        }

        .divider::before,
        .divider::after {
            content: '';
            flex: 1;
            height: 1px;
            background: var(--border);
        }

        .google-wrap {
            display: flex;
            justify-content: center;
            margin-bottom: 6px;
        }

        .auth-footer {
            margin-top: 24px;
            text-align: center;
            font-size: 13.5px;
            color: var(--ink-soft);
        }

        .auth-footer a {
            color: var(--ink);
            font-weight: 500;
            text-decoration: underline;
            text-underline-offset: 3px;
            text-decoration-color: var(--border-hover);
            transition: text-decoration-color 0.15s ease;
        }

        .auth-footer a:hover {
            text-decoration-color: var(--ink);
        }

        @media (max-width: 920px) {
            .auth-shell {
                grid-template-columns: 1fr;
            }
            .auth-visual-col {
                display: none;
            }
            .mobile-brand {
                display: flex;
            }
            .auth-form-col {
                justify-content: flex-start;
                padding: 36px 22px 32px;
            }
        }

        @media (max-width: 520px) {
            .field-row {
                grid-template-columns: 1fr;
                gap: 0;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:HiddenField ID="hfGoogleCredential" runat="server" />
        <asp:Button ID="btnGooglePostBack" runat="server" OnClick="BtnGooglePostBack_Click" Style="display: none;" CausesValidation="false" />

        <div class="auth-shell">
            <!-- Left Framed Editorial Visual Panel -->
            <aside class="auth-visual-col" aria-label="Inventory Pro Studio">
                <div class="auth-visual-frame">
                    <div class="visual-brand">
                        <a href="Login.aspx" class="brand-mark">
                            <span class="brand-icon-svg" aria-hidden="true">
                                <svg width="15" height="15" viewBox="0 0 18 18" fill="none" xmlns="http://www.w3.org/2000/svg">
                                    <rect x="2" y="2.5" width="6" height="5.5" rx="1.2" stroke="currentColor" stroke-width="1.5"/>
                                    <rect x="10" y="2.5" width="6" height="5.5" rx="1.2" stroke="currentColor" stroke-width="1.5"/>
                                    <rect x="2" y="10" width="14" height="5.5" rx="1.2" stroke="currentColor" stroke-width="1.5"/>
                                </svg>
                            </span>
                            <span class="brand-wordmark">Inventory Pro</span>
                        </a>
                    </div>

                    <div class="visual-footer">
                        <p class="visual-quote">
                            Start with a <em>clean ledger</em>. Keep your shelves, suppliers, and billing effortlessly in sync.
                        </p>
                        <div class="visual-meta">
                            <span>Stockroom &amp; Operations</span>
                            <span class="visual-meta-dot"></span>
                            <span>Built for teams</span>
                        </div>
                    </div>
                </div>
            </aside>

            <!-- Right Form Column -->
            <main class="auth-form-col">
                <div class="auth-form-inner">
                    <div class="mobile-brand">
                        <a href="Login.aspx" class="brand-mark brand-mark-dark">
                            <span class="brand-icon-svg" aria-hidden="true">
                                <svg width="15" height="15" viewBox="0 0 18 18" fill="none" xmlns="http://www.w3.org/2000/svg">
                                    <rect x="2" y="2.5" width="6" height="5.5" rx="1.2" stroke="currentColor" stroke-width="1.5"/>
                                    <rect x="10" y="2.5" width="6" height="5.5" rx="1.2" stroke="currentColor" stroke-width="1.5"/>
                                    <rect x="2" y="10" width="14" height="5.5" rx="1.2" stroke="currentColor" stroke-width="1.5"/>
                                </svg>
                            </span>
                            <span class="brand-wordmark">Inventory Pro</span>
                        </a>
                    </div>

                    <h1 class="auth-heading">Create your account</h1>
                    <p class="auth-subtitle">Enter your details below to get started.</p>

                    <!-- Alert Messages -->
                    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert" role="alert">
                        <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
                        <button type="button" class="alert-close-btn" aria-label="Dismiss" onclick="this.parentElement.style.display='none';">&times;</button>
                    </asp:Panel>

                    <!-- Full Name -->
                    <div class="field-group">
                        <label class="field-label" for="txtFullName">Full name</label>
                        <div class="input-wrap">
                            <asp:TextBox ID="txtFullName" runat="server" CssClass="text-input" placeholder="e.g. Aditya Kumar" autocomplete="name"></asp:TextBox>
                        </div>
                        <asp:RequiredFieldValidator ID="rfvFullName" runat="server" ControlToValidate="txtFullName"
                            ErrorMessage="Please enter your full name." CssClass="field-error" Display="Dynamic" ValidationGroup="vgRegister"></asp:RequiredFieldValidator>
                    </div>

                    <!-- Email & Mobile -->
                    <div class="field-row">
                        <div class="field-group">
                            <label class="field-label" for="txtEmail">Email address</label>
                            <div class="input-wrap">
                                <asp:TextBox ID="txtEmail" runat="server" CssClass="text-input" TextMode="Email" placeholder="you@company.com" autocomplete="email"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                                ErrorMessage="Email is required." CssClass="field-error" Display="Dynamic" ValidationGroup="vgRegister"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                                ValidationExpression="^[\w\.-]+@([\w-]+\.)+[\w-]{2,4}$" ErrorMessage="Enter a valid email address."
                                CssClass="field-error" Display="Dynamic" ValidationGroup="vgRegister"></asp:RegularExpressionValidator>
                        </div>

                        <div class="field-group">
                            <label class="field-label" for="txtMobile">Mobile number</label>
                            <div class="input-wrap">
                                <asp:TextBox ID="txtMobile" runat="server" CssClass="text-input" placeholder="9876543210" autocomplete="tel"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="rfvMobile" runat="server" ControlToValidate="txtMobile"
                                ErrorMessage="Mobile number is required." CssClass="field-error" Display="Dynamic" ValidationGroup="vgRegister"></asp:RequiredFieldValidator>
                        </div>
                    </div>

                    <!-- Username -->
                    <div class="field-group">
                        <label class="field-label" for="txtUsername">Username</label>
                        <div class="input-wrap">
                            <asp:TextBox ID="txtUsername" runat="server" CssClass="text-input" placeholder="Choose a unique username" autocomplete="username"></asp:TextBox>
                        </div>
                        <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername"
                            ErrorMessage="Please choose a username." CssClass="field-error" Display="Dynamic" ValidationGroup="vgRegister"></asp:RequiredFieldValidator>
                    </div>

                    <!-- Password & Confirm Password -->
                    <div class="field-row">
                        <div class="field-group">
                            <label class="field-label" for="txtPassword">Password</label>
                            <div class="input-wrap">
                                <asp:TextBox ID="txtPassword" runat="server" CssClass="text-input has-action" TextMode="Password" placeholder="Min. 6 characters" autocomplete="new-password"></asp:TextBox>
                                <button type="button" class="pw-toggle" id="btnToggleRegPw" aria-label="Show password">
                                    <svg id="regEyeOpen" width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.75" stroke-linecap="round" stroke-linejoin="round">
                                        <path d="M2 12s3.5-7 10-7 10 7 10 7-3.5 7-10 7-10-7-10-7Z"/>
                                        <circle cx="12" cy="12" r="3"/>
                                    </svg>
                                    <svg id="regEyeClosed" width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.75" stroke-linecap="round" stroke-linejoin="round" style="display:none;">
                                        <path d="M9.88 9.88a3 3 0 1 0 4.24 4.24"/>
                                        <path d="M10.73 5.08A10.43 10.43 0 0 1 12 5c7 0 10 7 10 7a13.16 13.16 0 0 1-1.67 2.68"/>
                                        <path d="M6.61 6.61A13.526 13.526 0 0 0 2 12s3 7 10 7a9.74 9.74 0 0 0 5.39-1.61"/>
                                        <line x1="2" y1="2" x2="22" y2="22"/>
                                    </svg>
                                </button>
                            </div>
                            <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                                ErrorMessage="Password is required." CssClass="field-error" Display="Dynamic" ValidationGroup="vgRegister"></asp:RequiredFieldValidator>
                        </div>

                        <div class="field-group">
                            <label class="field-label" for="txtConfirmPassword">Confirm password</label>
                            <div class="input-wrap">
                                <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="text-input" TextMode="Password" placeholder="Repeat password" autocomplete="new-password"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="rfvConfirmPassword" runat="server" ControlToValidate="txtConfirmPassword"
                                ErrorMessage="Please confirm your password." CssClass="field-error" Display="Dynamic" ValidationGroup="vgRegister"></asp:RequiredFieldValidator>
                            <asp:CompareValidator ID="cvPasswords" runat="server" ControlToValidate="txtConfirmPassword" ControlToCompare="txtPassword"
                                ErrorMessage="Passwords do not match." CssClass="field-error" Display="Dynamic" ValidationGroup="vgRegister"></asp:CompareValidator>
                        </div>
                    </div>

                    <!-- Submit Button -->
                    <asp:Button ID="btnRegister" runat="server" Text="Create account"
                        CssClass="btn-submit" ValidationGroup="vgRegister" OnClick="BtnRegister_Click" />

                    <% if (IsGoogleAuthConfigured) { %>
                    <div class="divider">or</div>
                    <div class="google-wrap">
                        <div id="g_id_onload"
                             data-client_id="<%= GoogleClientId %>"
                             data-context="signup"
                             data-ux_mode="popup"
                             data-callback="handleGoogleCredentialResponse"
                             data-auto_prompt="false">
                        </div>
                        <div class="g_id_signin"
                             data-type="standard"
                             data-shape="rectangular"
                             data-theme="outline"
                             data-text="signup_with"
                             data-size="large"
                             data-logo_alignment="left"
                             data-width="440">
                        </div>
                    </div>
                    <% } %>

                    <div class="auth-footer">
                        Already have an account? <a href="Login.aspx">Sign in</a>
                    </div>
                </div>
            </main>
        </div>
    </form>

    <script>
        document.addEventListener('DOMContentLoaded', function () {
            var toggleBtn = document.getElementById('btnToggleRegPw');
            if (toggleBtn) {
                toggleBtn.addEventListener('click', function () {
                    var pw = document.getElementById('<%= txtPassword.ClientID %>');
                    var eyeOpen = document.getElementById('regEyeOpen');
                    var eyeClosed = document.getElementById('regEyeClosed');
                    if (pw.type === 'password') {
                        pw.type = 'text';
                        eyeOpen.style.display = 'none';
                        eyeClosed.style.display = 'block';
                    } else {
                        pw.type = 'password';
                        eyeOpen.style.display = 'block';
                        eyeClosed.style.display = 'none';
                    }
                });
            }
        });

        function handleGoogleCredentialResponse(response) {
            if (response && response.credential) {
                document.getElementById('<%= hfGoogleCredential.ClientID %>').value = response.credential;
                document.getElementById('<%= btnGooglePostBack.ClientID %>').click();
            }
        }
    </script>
</body>
</html>

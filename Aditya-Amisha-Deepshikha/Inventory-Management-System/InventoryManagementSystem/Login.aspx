<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="InventoryManagementSystem.Login" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <meta http-equiv="Cache-Control" content="no-cache, no-store, must-revalidate" />
    <meta http-equiv="Pragma" content="no-cache" />
    <meta http-equiv="Expires" content="0" />
    <title>Sign in - Inventory Pro</title>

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
            --track: #EAE6DD;
            --ink: #1A1917;
            --ink-soft: #59554E;
            --ink-muted: #868076;
            --border: #DFDAD0;
            --border-hover: #C8C1B4;
            --accent: #1C2E2A;
            --accent-hover: #13211E;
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
            grid-template-columns: minmax(420px, 47%) 1fr;
            min-height: 100vh;
            width: 100%;
        }

        /* Left Framed Editorial Photo Column */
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
            font-size: clamp(1.75rem, 2.3vw, 2.35rem);
            line-height: 1.18;
            font-weight: 400;
            color: #FAF8F4;
            margin: 0 0 14px 0;
            max-width: 440px;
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
            padding: 40px 28px;
            position: relative;
        }

        .mobile-brand {
            display: none;
            margin-bottom: 32px;
        }

        .auth-form-inner {
            width: 100%;
            max-width: 388px;
            animation: fadeUp 0.45s cubic-bezier(0.22, 1, 0.36, 1) both;
        }

        @keyframes fadeUp {
            from {
                opacity: 0;
                transform: translateY(10px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }

        .auth-heading {
            font-family: 'Instrument Serif', Georgia, serif;
            font-size: 2.5rem;
            font-weight: 400;
            line-height: 1.08;
            letter-spacing: -0.02em;
            color: var(--ink);
            margin: 0 0 8px 0;
        }

        .auth-subtitle {
            font-size: 14.5px;
            color: var(--ink-soft);
            margin: 0 0 28px 0;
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

        /* Segmented Mode Switcher */
        .mode-switch {
            display: grid;
            grid-template-columns: 1fr 1fr;
            background: var(--track);
            padding: 4px;
            border-radius: 11px;
            margin-bottom: 24px;
        }

        .mode-btn {
            appearance: none;
            border: none;
            background: transparent;
            color: var(--ink-soft);
            font-family: inherit;
            font-size: 13.5px;
            font-weight: 500;
            padding: 9px 12px;
            border-radius: 8px;
            cursor: pointer;
            transition: all 0.2s ease;
        }

        .mode-btn:hover:not(.is-active) {
            color: var(--ink);
        }

        .mode-btn.is-active {
            background: var(--surface);
            color: var(--ink);
            box-shadow: 0 1px 3px rgba(26, 25, 23, 0.08), 0 1px 1px rgba(26, 25, 23, 0.04);
        }

        .mode-pane {
            display: none;
        }

        .mode-pane.is-active {
            display: block;
            animation: paneIn 0.22s ease both;
        }

        @keyframes paneIn {
            from { opacity: 0; transform: translateY(4px); }
            to { opacity: 1; transform: translateY(0); }
        }

        /* Form Controls */
        .field-group {
            margin-bottom: 18px;
        }

        .field-label-row {
            display: flex;
            justify-content: space-between;
            align-items: baseline;
            margin-bottom: 7px;
        }

        .field-label {
            display: block;
            font-size: 13px;
            font-weight: 500;
            color: var(--ink);
            margin-bottom: 7px;
        }

        .field-label-row .field-label {
            margin-bottom: 0;
        }

        .forgot-link {
            font-size: 12.5px;
            color: var(--ink-soft);
            text-decoration: none;
            transition: color 0.15s ease;
        }

        .forgot-link:hover {
            color: var(--ink);
            text-decoration: underline;
            text-underline-offset: 3px;
        }

        .input-wrap {
            position: relative;
        }

        .text-input {
            width: 100%;
            height: 46px;
            padding: 0 14px;
            font-family: inherit;
            font-size: 14.5px;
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
            padding-right: 44px;
        }

        .pw-toggle {
            position: absolute;
            right: 8px;
            top: 50%;
            transform: translateY(-50%);
            width: 32px;
            height: 32px;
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

        .field-error {
            display: block;
            font-size: 12.5px;
            color: var(--danger);
            margin-top: 6px;
        }

        /* Subtle Checkboxes */
        .checks-stack {
            display: flex;
            flex-direction: column;
            gap: 10px;
            margin: 18px 0 24px 0;
        }

        .check-row {
            display: inline-flex;
            align-items: center;
            gap: 9px;
            cursor: pointer;
            font-size: 13.5px;
            color: var(--ink-soft);
            user-select: none;
        }

        .check-row:hover {
            color: var(--ink);
        }

        .check-row input[type="checkbox"] {
            width: 16px;
            height: 16px;
            margin: 0;
            accent-color: var(--accent);
            cursor: pointer;
            border-radius: 4px;
        }

        .check-badge {
            font-size: 11px;
            font-weight: 500;
            color: var(--accent);
            background: #E5ECE9;
            padding: 2px 7px;
            border-radius: 99px;
            letter-spacing: 0.01em;
        }

        /* Primary Tactile CTA Button */
        .btn-submit {
            width: 100%;
            height: 46px;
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

        .mail-intro {
            font-size: 13.5px;
            color: var(--ink-soft);
            line-height: 1.55;
            margin: 0 0 20px 0;
        }

        /* Divider & Social */
        .divider {
            display: flex;
            align-items: center;
            gap: 14px;
            margin: 24px 0 20px 0;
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
            margin-bottom: 8px;
        }

        /* Footer */
        .auth-footer {
            margin-top: 28px;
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

        /* Responsive */
        @media (max-width: 920px) {
            .auth-shell {
                grid-template-columns: 1fr;
            }
            .auth-visual-col {
                display: none;
            }
            .mobile-brand {
                display: flex;
                justify-content: flex-start;
            }
            .auth-form-col {
                justify-content: flex-start;
                padding: 44px 24px 36px;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:HiddenField ID="hfGoogleCredential" runat="server" />
        <asp:HiddenField ID="hfActiveTab" runat="server" Value="password" />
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
                            Order brings <em>clarity</em>. Every shelf, supplier, and dispatch - accounted for in one quiet place.
                        </p>
                        <div class="visual-meta">
                            <span>Stockroom &amp; Operations</span>
                            <span class="visual-meta-dot"></span>
                            <span>Real-time ledger</span>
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

                    <h1 class="auth-heading">Welcome back</h1>
                    <p class="auth-subtitle">Sign in to continue to your workspace.</p>

                    <!-- Status / Error Alert -->
                    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert" role="alert">
                        <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
                        <button type="button" class="alert-close-btn" aria-label="Dismiss" onclick="this.parentElement.style.display='none';">&times;</button>
                    </asp:Panel>

                    <!-- Clean Segmented Mode Switcher -->
                    <div class="mode-switch" role="tablist" aria-label="Sign in method">
                        <button type="button" class="mode-btn is-active" id="btnModePassword" role="tab" aria-selected="true" onclick="setLoginMode('password')">
                            Password
                        </button>
                        <button type="button" class="mode-btn" id="btnModeMail" role="tab" aria-selected="false" onclick="setLoginMode('mail')">
                            Email code
                        </button>
                    </div>

                    <!-- Mode 1: Password Sign-In -->
                    <div class="mode-pane is-active" id="panePassword" role="tabpanel" aria-labelledby="btnModePassword">
                        <div class="field-group">
                            <label class="field-label" for="txtUsername">Email or username</label>
                            <div class="input-wrap">
                                <asp:TextBox ID="txtUsername" runat="server" CssClass="text-input"
                                    placeholder="name@company.com" autocomplete="username"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername"
                                ErrorMessage="Please enter your email or username." CssClass="field-error"
                                Display="Dynamic" ValidationGroup="vgPasswordLogin"></asp:RequiredFieldValidator>
                        </div>

                        <div class="field-group">
                            <div class="field-label-row">
                                <label class="field-label" for="txtPassword">Password</label>
                                <a href="ForgotPassword.aspx" class="forgot-link">Forgot password?</a>
                            </div>
                            <div class="input-wrap">
                                <asp:TextBox ID="txtPassword" runat="server" CssClass="text-input has-action"
                                    TextMode="Password" placeholder="Enter your password" autocomplete="current-password"></asp:TextBox>
                                <button type="button" class="pw-toggle" id="btnTogglePassword" aria-label="Show password">
                                    <svg id="eyeOpenIcon" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.75" stroke-linecap="round" stroke-linejoin="round">
                                        <path d="M2 12s3.5-7 10-7 10 7 10 7-3.5 7-10 7-10-7-10-7Z"/>
                                        <circle cx="12" cy="12" r="3"/>
                                    </svg>
                                    <svg id="eyeClosedIcon" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.75" stroke-linecap="round" stroke-linejoin="round" style="display:none;">
                                        <path d="M9.88 9.88a3 3 0 1 0 4.24 4.24"/>
                                        <path d="M10.73 5.08A10.43 10.43 0 0 1 12 5c7 0 10 7 10 7a13.16 13.16 0 0 1-1.67 2.68"/>
                                        <path d="M6.61 6.61A13.526 13.526 0 0 0 2 12s3 7 10 7a9.74 9.74 0 0 0 5.39-1.61"/>
                                        <line x1="2" y1="2" x2="22" y2="22"/>
                                    </svg>
                                </button>
                            </div>
                            <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                                ErrorMessage="Please enter your password." CssClass="field-error"
                                Display="Dynamic" ValidationGroup="vgPasswordLogin"></asp:RequiredFieldValidator>
                        </div>

                        <div class="checks-stack">
                            <label class="check-row" for="chkRequire2FA">
                                <asp:CheckBox ID="chkRequire2FA" runat="server" />
                                <span>Verify with email code</span>
                                <span class="check-badge">2-step</span>
                            </label>
                            <label class="check-row" for="chkRememberMe">
                                <asp:CheckBox ID="chkRememberMe" runat="server" />
                                <span>Keep me signed in for 30 days</span>
                            </label>
                        </div>

                        <asp:Button ID="btnLogin" runat="server" Text="Sign in"
                            CssClass="btn-submit" ValidationGroup="vgPasswordLogin" OnClick="BtnLogin_Click" />
                    </div>

                    <!-- Mode 2: Passwordless Email Code (Login with Mail) -->
                    <div class="mode-pane" id="paneMail" role="tabpanel" aria-labelledby="btnModeMail">
                        <p class="mail-intro">
                            Enter your registered email address and we'll send a one-time 6-digit code straight to your inbox.
                        </p>

                        <div class="field-group">
                            <label class="field-label" for="txtEmailLogin">Email address</label>
                            <div class="input-wrap">
                                <asp:TextBox ID="txtEmailLogin" runat="server" CssClass="text-input"
                                    TextMode="Email" placeholder="you@example.com" autocomplete="email"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="rfvEmailLogin" runat="server" ControlToValidate="txtEmailLogin"
                                ErrorMessage="Please enter your email address." CssClass="field-error"
                                Display="Dynamic" ValidationGroup="vgMailLogin"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revEmailLogin" runat="server" ControlToValidate="txtEmailLogin"
                                ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$"
                                ErrorMessage="That doesn't look like a valid email address." CssClass="field-error"
                                Display="Dynamic" ValidationGroup="vgMailLogin"></asp:RegularExpressionValidator>
                        </div>

                        <div class="checks-stack">
                            <label class="check-row" for="chkRememberMeEmail">
                                <asp:CheckBox ID="chkRememberMeEmail" runat="server" />
                                <span>Keep me signed in for 30 days</span>
                            </label>
                        </div>

                        <asp:Button ID="btnSendEmailOtp" runat="server" Text="Send sign-in code"
                            CssClass="btn-submit" ValidationGroup="vgMailLogin" OnClick="BtnSendEmailOtp_Click" />
                    </div>

                    <% if (IsGoogleAuthConfigured) { %>
                    <div class="divider">or</div>
                    <div class="google-wrap">
                        <div id="g_id_onload"
                             data-client_id="<%= GoogleClientId %>"
                             data-context="signin"
                             data-ux_mode="popup"
                             data-callback="handleGoogleCredentialResponse"
                             data-auto_prompt="false">
                        </div>
                        <div class="g_id_signin"
                             data-type="standard"
                             data-shape="rectangular"
                             data-theme="outline"
                             data-text="signin_with"
                             data-size="large"
                             data-logo_alignment="left"
                             data-width="388">
                        </div>
                    </div>
                    <% } %>

                    <div class="auth-footer">
                        Don't have an account? <a href="Register.aspx">Create one</a>
                    </div>
                </div>
            </main>
        </div>
    </form>

    <script>
        function setLoginMode(mode) {
            var btnPass = document.getElementById('btnModePassword');
            var btnMail = document.getElementById('btnModeMail');
            var panePass = document.getElementById('panePassword');
            var paneMail = document.getElementById('paneMail');
            var hfActive = document.getElementById('<%= hfActiveTab.ClientID %>');

            if (mode === 'mail') {
                btnPass.classList.remove('is-active');
                btnPass.setAttribute('aria-selected', 'false');
                btnMail.classList.add('is-active');
                btnMail.setAttribute('aria-selected', 'true');
                panePass.classList.remove('is-active');
                paneMail.classList.add('is-active');
                if (hfActive) hfActive.value = 'mail';
            } else {
                btnMail.classList.remove('is-active');
                btnMail.setAttribute('aria-selected', 'false');
                btnPass.classList.add('is-active');
                btnPass.setAttribute('aria-selected', 'true');
                paneMail.classList.remove('is-active');
                panePass.classList.add('is-active');
                if (hfActive) hfActive.value = 'password';
            }
        }

        document.addEventListener('DOMContentLoaded', function () {
            // Password visibility toggle
            var toggleBtn = document.getElementById('btnTogglePassword');
            if (toggleBtn) {
                toggleBtn.addEventListener('click', function () {
                    var input = document.getElementById('<%= txtPassword.ClientID %>');
                    var eyeOpen = document.getElementById('eyeOpenIcon');
                    var eyeClosed = document.getElementById('eyeClosedIcon');
                    if (input.type === 'password') {
                        input.type = 'text';
                        eyeOpen.style.display = 'none';
                        eyeClosed.style.display = 'block';
                        toggleBtn.setAttribute('aria-label', 'Hide password');
                    } else {
                        input.type = 'password';
                        eyeOpen.style.display = 'block';
                        eyeClosed.style.display = 'none';
                        toggleBtn.setAttribute('aria-label', 'Show password');
                    }
                });
            }

            // Restore selected tab on postback or ?mode=mail
            var params = new URLSearchParams(window.location.search);
            var hfActive = document.getElementById('<%= hfActiveTab.ClientID %>');
            if (params.get('mode') === 'mail' || (hfActive && hfActive.value === 'mail')) {
                setLoginMode('mail');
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

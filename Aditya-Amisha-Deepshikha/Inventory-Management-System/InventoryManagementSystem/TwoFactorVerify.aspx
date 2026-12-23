<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TwoFactorVerify.aspx.cs" Inherits="InventoryManagementSystem.TwoFactorVerify" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <meta http-equiv="Cache-Control" content="no-cache, no-store, must-revalidate" />
    <meta http-equiv="Pragma" content="no-cache" />
    <meta http-equiv="Expires" content="0" />
    <title>Verify your sign-in - Inventory Pro</title>

    <!-- Editorial & Humanistic Typography -->
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin />
    <link href="https://fonts.googleapis.com/css2?family=DM+Sans:ital,opsz,wght@0,9..40,400;0,9..40,500;0,9..40,600;1,9..40,400&family=Instrument+Serif:ital@0;1&display=swap" rel="stylesheet" />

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

        /* Right Verification Column */
        .auth-form-col {
            display: flex;
            flex-direction: column;
            justify-content: center;
            align-items: center;
            padding: 40px 28px;
        }

        .mobile-brand {
            display: none;
            margin-bottom: 28px;
        }

        .auth-form-inner {
            width: 100%;
            max-width: 388px;
            animation: fadeUp 0.45s cubic-bezier(0.22, 1, 0.36, 1) both;
        }

        @keyframes fadeUp {
            from { opacity: 0; transform: translateY(10px); }
            to { opacity: 1; transform: translateY(0); }
        }

        .back-link {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            font-size: 13.5px;
            color: var(--ink-soft);
            text-decoration: none;
            margin-bottom: 28px;
            transition: color 0.15s ease;
        }

        .back-link:hover {
            color: var(--ink);
        }

        .eyebrow-label {
            display: inline-block;
            font-size: 12px;
            font-weight: 500;
            letter-spacing: 0.04em;
            text-transform: uppercase;
            color: var(--accent);
            margin-bottom: 10px;
        }

        .auth-heading {
            font-family: 'Instrument Serif', Georgia, serif;
            font-size: 2.45rem;
            font-weight: 400;
            line-height: 1.08;
            letter-spacing: -0.02em;
            color: var(--ink);
            margin: 0 0 10px 0;
        }

        .auth-subtitle {
            font-size: 14.5px;
            color: var(--ink-soft);
            margin: 0 0 26px 0;
            line-height: 1.55;
        }

        .recipient-email {
            color: var(--ink);
            font-weight: 600;
        }

        /* Editorial Alert Styling */
        .alert {
            position: relative;
            padding: 12px 38px 12px 14px;
            border-radius: 10px;
            font-size: 13.5px;
            line-height: 1.45;
            margin-bottom: 22px;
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

        /* 6-Box Tactile OTP Input */
        .otp-grid {
            display: grid;
            grid-template-columns: repeat(6, 1fr);
            gap: 10px;
            margin-bottom: 10px;
        }

        .otp-digit {
            width: 100%;
            height: 58px;
            text-align: center;
            font-family: 'DM Sans', sans-serif;
            font-size: 22px;
            font-weight: 600;
            color: var(--ink);
            background-color: var(--surface);
            border: 1px solid var(--border);
            border-radius: 11px;
            outline: none;
            transition: border-color 0.16s ease, box-shadow 0.16s ease, transform 0.12s ease;
        }

        .otp-digit:hover {
            border-color: var(--border-hover);
        }

        .otp-digit:focus {
            border-color: var(--ink);
            box-shadow: 0 0 0 3px rgba(26, 25, 23, 0.08);
            transform: translateY(-1px);
        }

        .sr-only-otp {
            position: absolute;
            width: 1px;
            height: 1px;
            padding: 0;
            margin: -1px;
            overflow: hidden;
            clip: rect(0, 0, 0, 0);
            border: 0;
        }

        .field-error {
            display: block;
            font-size: 12.5px;
            color: var(--danger);
            margin: 6px 0 14px 0;
        }

        .btn-submit {
            width: 100%;
            height: 46px;
            margin-top: 16px;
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

        .resend-row {
            margin-top: 24px;
            text-align: center;
            font-size: 13.5px;
            color: var(--ink-soft);
        }

        .resend-link {
            color: var(--ink);
            font-weight: 500;
            text-decoration: underline;
            text-underline-offset: 3px;
            text-decoration-color: var(--border-hover);
            margin-left: 4px;
        }

        .resend-link:hover {
            text-decoration-color: var(--ink);
        }

        .demo-otp-panel {
            margin-top: 22px;
            padding: 14px;
            border-radius: 10px;
            background: #EFECE5;
            border: 1px solid var(--border);
            text-align: center;
            font-size: 13px;
            color: var(--ink-soft);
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
                padding: 40px 24px 36px;
            }
            .otp-grid {
                gap: 7px;
            }
            .otp-digit {
                height: 52px;
                font-size: 20px;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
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
                            Protected access for every <em>ledger</em>, stockroom, and dispatch.
                        </p>
                        <div class="visual-meta">
                            <span>Verified sign-in</span>
                            <span class="visual-meta-dot"></span>
                            <span>Expires in 5 minutes</span>
                        </div>
                    </div>
                </div>
            </aside>

            <!-- Right Verification Form Column -->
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

                    <a href="Login.aspx" class="back-link">
                        <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">
                            <line x1="19" y1="12" x2="5" y2="12"/>
                            <polyline points="12 19 5 12 12 5"/>
                        </svg>
                        Back to sign in
                    </a>

                    <div class="eyebrow-label">
                        <asp:Literal ID="litModeBadge" runat="server">Two-step verification</asp:Literal>
                    </div>

                    <h1 class="auth-heading">
                        <asp:Literal ID="litVerificationTitle" runat="server">Check your inbox</asp:Literal>
                    </h1>

                    <p class="auth-subtitle">
                        <asp:Literal ID="litVerificationSubtitle" runat="server">We sent a 6-digit verification code to</asp:Literal>
                        <span class="recipient-email"><asp:Literal ID="litMaskedEmail" runat="server"></asp:Literal></span>.
                    </p>

                    <!-- Alert Messages -->
                    <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert" role="alert">
                        <asp:Literal ID="litAlertMessage" runat="server"></asp:Literal>
                        <button type="button" class="alert-close-btn" aria-label="Dismiss" onclick="this.parentElement.style.display='none';">&times;</button>
                    </asp:Panel>

                    <!-- 6 Individual Tactile Digit Boxes -->
                    <div class="otp-grid" id="otpGrid" aria-label="6-digit verification code">
                        <input type="text" class="otp-digit" inputmode="numeric" maxlength="1" autocomplete="one-time-code" aria-label="Digit 1" />
                        <input type="text" class="otp-digit" inputmode="numeric" maxlength="1" aria-label="Digit 2" />
                        <input type="text" class="otp-digit" inputmode="numeric" maxlength="1" aria-label="Digit 3" />
                        <input type="text" class="otp-digit" inputmode="numeric" maxlength="1" aria-label="Digit 4" />
                        <input type="text" class="otp-digit" inputmode="numeric" maxlength="1" aria-label="Digit 5" />
                        <input type="text" class="otp-digit" inputmode="numeric" maxlength="1" aria-label="Digit 6" />
                    </div>

                    <!-- Synced ASP.NET OTP Control -->
                    <asp:TextBox ID="txtOtp" runat="server" CssClass="sr-only-otp" MaxLength="6"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvOtp" runat="server" ControlToValidate="txtOtp"
                        ErrorMessage="Please enter all 6 digits from your email." CssClass="field-error"
                        Display="Dynamic" ValidationGroup="vgOtp"></asp:RequiredFieldValidator>

                    <!-- Verify Button -->
                    <asp:Button ID="btnVerifyOtp" runat="server" Text="Verify &amp; continue"
                        CssClass="btn-submit" ValidationGroup="vgOtp" OnClick="BtnVerifyOtp_Click" />

                    <!-- Resend Row -->
                    <div class="resend-row">
                        Didn't receive an email?
                        <asp:LinkButton ID="btnResendOtp" runat="server" CssClass="resend-link"
                            OnClick="BtnResendOtp_Click" CausesValidation="false">Resend code</asp:LinkButton>
                    </div>

                    <!-- Optional Dev OTP Panel (Hidden by default via Web.config) -->
                    <asp:Panel ID="pnlDemoOtp" runat="server" Visible="false" CssClass="demo-otp-panel">
                        Test code: <strong><asp:Literal ID="litDemoOtp" runat="server"></asp:Literal></strong>
                    </asp:Panel>
                </div>
            </main>
        </div>
    </form>

    <script>
        document.addEventListener('DOMContentLoaded', function () {
            var inputs = Array.prototype.slice.call(document.querySelectorAll('.otp-digit'));
            var hiddenOtp = document.getElementById('<%= txtOtp.ClientID %>');

            function syncOtp() {
                if (hiddenOtp) {
                    hiddenOtp.value = inputs.map(function (el) { return el.value.trim(); }).join('');
                }
            }

            // Pre-populate if server preserved txtOtp on postback
            if (hiddenOtp && hiddenOtp.value) {
                var chars = hiddenOtp.value.replace(/\D/g, '').slice(0, 6);
                for (var i = 0; i < chars.length; i++) {
                    if (inputs[i]) inputs[i].value = chars[i];
                }
            }

            if (inputs.length > 0) {
                inputs[0].focus();
            }

            inputs.forEach(function (input, idx) {
                input.addEventListener('input', function (e) {
                    var clean = input.value.replace(/\D/g, '');
                    if (clean.length > 1) {
                        // Handle autofill/paste of multiple digits into one box
                        for (var j = 0; j < clean.length && (idx + j) < inputs.length; j++) {
                            inputs[idx + j].value = clean[j];
                        }
                        var nextFocus = Math.min(idx + clean.length, inputs.length - 1);
                        inputs[nextFocus].focus();
                    } else {
                        input.value = clean;
                        if (clean && idx < inputs.length - 1) {
                            inputs[idx + 1].focus();
                        }
                    }
                    syncOtp();
                });

                input.addEventListener('keydown', function (e) {
                    if (e.key === 'Backspace' && !input.value && idx > 0) {
                        inputs[idx - 1].value = '';
                        inputs[idx - 1].focus();
                        syncOtp();
                    } else if (e.key === 'ArrowLeft' && idx > 0) {
                        inputs[idx - 1].focus();
                    } else if (e.key === 'ArrowRight' && idx < inputs.length - 1) {
                        inputs[idx + 1].focus();
                    }
                });

                input.addEventListener('paste', function (e) {
                    e.preventDefault();
                    var pasted = (e.clipboardData || window.clipboardData).getData('text') || '';
                    var digits = pasted.replace(/\D/g, '').slice(0, 6);
                    for (var k = 0; k < inputs.length; k++) {
                        inputs[k].value = digits[k] || '';
                    }
                    var focusIdx = Math.min(digits.length, inputs.length - 1);
                    inputs[focusIdx].focus();
                    syncOtp();
                });
            });
        });
    </script>
</body>
</html>

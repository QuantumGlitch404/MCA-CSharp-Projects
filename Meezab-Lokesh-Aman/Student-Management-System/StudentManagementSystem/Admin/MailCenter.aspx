<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" ValidateRequest="false" CodeBehind="MailCenter.aspx.cs" Inherits="StudentManagementSystem.Admin.MailCenter" %>

<asp:Content ID="cHead" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="/Content/css/pages/mail.css?v=20261222-2" rel="stylesheet"/>
</asp:Content>
<asp:Content ID="cTitle" ContentPlaceHolderID="TitleContent" runat="server">Mail centre</asp:Content>
<asp:Content ID="cMain" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page mc-page">
        <%= FlashHtml %>
        <div class="page-head">
            <div>
                <h1>Mail centre</h1>
                <p>Send, schedule, and track campus email from your own mailbox. No paid mail service required.</p>
            </div>
            <div class="page-actions">
                <a class="btn btn-sms btn-sm" href="/Admin/MailCenter.aspx?tab=compose">New message</a>
            </div>
        </div>
        <%= StatusStripHtml %>
        <nav class="tabs mc-tabs" role="tablist" aria-label="Mail centre sections"><%= TabsHtml %></nav>
        <%= BodyHtml %>
    </div>
</asp:Content>
<asp:Content ID="cScript" ContentPlaceHolderID="ScriptContent" runat="server">
<script>
(function () {
    // Merge field insertion at cursor in composer
    document.querySelectorAll("[data-mc-token]").forEach(function (btn) {
        btn.addEventListener("click", function () {
            var ta = document.getElementById("mcBody");
            if (!ta) return;
            var token = btn.getAttribute("data-mc-token") || "";
            var start = ta.selectionStart || 0;
            var end = ta.selectionEnd || 0;
            var val = ta.value || "";
            ta.value = val.slice(0, start) + token + val.slice(end);
            ta.focus();
            var pos = start + token.length;
            ta.setSelectionRange(pos, pos);
        });
    });

    // Live message preview toggle
    var previewBtn = document.getElementById("mcPreviewBtn");
    var previewBox = document.getElementById("mcPreviewBox");
    var bodyEl = document.getElementById("mcBody");
    if (previewBtn && previewBox && bodyEl) {
        previewBtn.addEventListener("click", function () {
            var show = previewBox.hasAttribute("hidden");
            if (show) {
                var raw = (bodyEl.value || "").trim();
                if (!raw) {
                    previewBox.innerHTML = "<span class='text-muted'>Nothing to preview yet.</span>";
                } else if (raw.indexOf("<") >= 0) {
                    previewBox.innerHTML = raw.replace(/<script[\s\S]*?>[\s\S]*?<\/script>/gi, "");
                } else {
                    var esc = raw.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;");
                    previewBox.innerHTML = "<p>" + esc.replace(/\n\n/g, "</p><p>").replace(/\n/g, "<br/>") + "</p>";
                }
                previewBox.removeAttribute("hidden");
                previewBtn.textContent = "Hide preview";
            } else {
                previewBox.setAttribute("hidden", "hidden");
                previewBtn.textContent = "Preview";
            }
        });
    }

    // Recipient mode toggle (Audience vs Specific emails)
    var modeInputs = document.querySelectorAll("input[name='recipientMode']");
    var audWrap = document.getElementById("mcAudienceWrap");
    var toWrap = document.getElementById("mcToWrap");
    var toInput = document.getElementById("mcTo");
    function syncMode() {
        var checked = document.querySelector("input[name='recipientMode']:checked");
        var mode = checked ? checked.value : "audience";
        if (audWrap) audWrap.style.display = mode === "audience" ? "" : "none";
        if (toWrap) toWrap.style.display = mode === "direct" ? "" : "none";
        if (toInput && mode === "audience") toInput.value = "";
    }
    if (modeInputs.length) {
        modeInputs.forEach(function (r) { r.addEventListener("change", syncMode); });
        syncMode();
    }

    // Provider quick-presets in Setup tab
    var presets = {
        gmail: { sh: "smtp.gmail.com", sp: "587", ss: true, ih: "imap.gmail.com", ip: "993", is: true },
        outlook: { sh: "smtp.office365.com", sp: "587", ss: true, ih: "outlook.office365.com", ip: "993", is: true },
        yahoo: { sh: "smtp.mail.yahoo.com", sp: "465", ss: true, ih: "imap.mail.yahoo.com", ip: "993", is: true },
        zoho: { sh: "smtp.zoho.in", sp: "587", ss: true, ih: "imap.zoho.in", ip: "993", is: true }
    };
    document.querySelectorAll("[data-mc-preset]").forEach(function (btn) {
        btn.addEventListener("click", function () {
            var p = presets[btn.getAttribute("data-mc-preset")];
            if (!p) return;
            var f = btn.closest("form") || document;
            var set = function (n, v) { var el = f.querySelector("[name='" + n + "']"); if (el) el.value = v; };
            var chk = function (n, v) { var el = f.querySelector("[name='" + n + "']"); if (el) el.checked = !!v; };
            set("smtpHost", p.sh); set("smtpPort", p.sp); chk("smtpSsl", p.ss);
            set("imapHost", p.ih); set("imapPort", p.ip); chk("imapSsl", p.is);
        });
    });
})();
</script>
</asp:Content>

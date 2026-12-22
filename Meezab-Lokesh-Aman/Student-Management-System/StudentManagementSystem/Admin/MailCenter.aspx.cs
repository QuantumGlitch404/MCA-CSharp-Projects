using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using StudentManagementSystem.Data;
using StudentManagementSystem.Lib;

namespace StudentManagementSystem.Admin
{
    /// <summary>Admin/faculty mail centre: accounts, composer, queue, inbox and templates.</summary>
    public partial class MailCenter : SmsPage
    {
        protected override string[] AllowedRoles { get { return new[] { "Admin", "Faculty" }; } }

        protected string FlashHtml, StatusStripHtml, TabsHtml, BodyHtml;
        private bool IsAdmin { get { return CurrentUser.RoleName == "Admin"; } }

        private static readonly string[] Tabs = { "compose", "queue", "inbox", "templates", "setup" };

        private string Tab()
        {
            string t = (Request.QueryString["tab"] ?? "compose").Trim().ToLowerInvariant();
            return Array.IndexOf(Tabs, t) >= 0 ? t : "compose";
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.HttpMethod == "POST") { HandlePost(); if (Response.IsRequestBeingRedirected) return; }
            FlashHtml = PopFlash();
            BuildStatusStrip();
            BuildTabs();
            BuildBody();
        }

        private void BuildStatusStrip()
        {
            DataRow def = MailRepo.DefaultAccount();
            int unread = MailRepo.UnreadCount();
            int queued = 0;
            try
            {
                DataTable qdt = MailRepo.Queue(100);
                foreach (DataRow r in qdt.Rows)
                {
                    string st = Convert.ToString(r["Status"]);
                    if (st == "queued" || st == "sending") queued++;
                }
            }
            catch (Exception) { }

            var sb = new StringBuilder("<div class='mc-status'>");
            if (def != null)
            {
                sb.Append("<div class='mc-status__item'><span class='mc-dot mc-dot--ok'></span><span>Active mailbox: <strong>")
                  .Append(E(def["Label"])).Append("</strong> (").Append(E(def["EmailAddress"])).Append(")</span></div>");
            }
            else
            {
                sb.Append("<div class='mc-status__item'><span class='mc-dot mc-dot--warn'></span><span>No mailbox configured yet. ");
                if (IsAdmin) sb.Append("<a href='?tab=setup'>Configure SMTP / IMAP</a>");
                else sb.Append("Ask an administrator to add a mailbox in Setup.");
                sb.Append("</span></div>");
            }
            sb.Append("<div class='mc-status__meta'>");
            sb.Append("<a class='mc-stat-pill' href='?tab=inbox'>Inbox unread: <strong>").Append(unread).Append("</strong></a>");
            sb.Append("<a class='mc-stat-pill' href='?tab=queue'>Active queue: <strong>").Append(queued).Append("</strong></a>");
            sb.Append("</div></div>");
            StatusStripHtml = sb.ToString();
        }

        private void BuildTabs()
        {
            string current = Tab();
            int unread = MailRepo.UnreadCount();
            var sb = new StringBuilder();
            foreach (string tab in Tabs)
            {
                if (tab == "setup" && !IsAdmin) continue;
                sb.Append("<a role='tab' aria-selected='").Append(tab == current ? "true" : "false").Append("' class='tab").Append(tab == current ? " active" : "").Append("' href='?tab=")
                  .Append(tab).Append("'>").Append(Cap(tab));
                if (tab == "inbox" && unread > 0)
                    sb.Append(" <span class='mc-tab-badge'>").Append(unread).Append("</span>");
                sb.Append("</a>");
            }
            TabsHtml = sb.ToString();
        }

        private void HandlePost()
        {
            string error = null;
            string redirectTab = Tab();
            string extraQuery = "";
            try
            {
                switch ((Request.Form["op"] ?? "").Trim())
                {
                    case "saveaccount":
                        {
                            RequireAdmin();
                            int id = ParseInt(Request.Form["id"]);
                            string label = Trim(Request.Form["label"]);
                            string email = Trim(Request.Form["email"]);
                            if (label.Length == 0 || email.Length == 0) throw new Exception("Label and email address are required.");
                            int smtpPort = ParseInt(Request.Form["smtpPort"], 587);
                            int imapPort = ParseInt(Request.Form["imapPort"], 993);
                            int daily = ParseInt(Request.Form["dailyLimit"], 400);
                            int perMin = ParseInt(Request.Form["perMinute"], 20);
                            MailRepo.SaveAccount(id,
                                label, email, Trim(Request.Form["display"]),
                                Trim(Request.Form["smtpHost"]), smtpPort, FormBool("smtpSsl"),
                                Trim(Request.Form["smtpUser"]), Request.Form["smtpPassword"],
                                Trim(Request.Form["imapHost"]), imapPort, FormBool("imapSsl"),
                                Trim(Request.Form["imapUser"]), Request.Form["imapPassword"],
                                daily, perMin, FormBool("isDefault"), FormBool("isActive"));
                            Flash("success", id > 0 ? "Mail account updated." : "Mail account added.");
                            redirectTab = "setup";
                            break;
                        }
                    case "deleteaccount":
                        RequireAdmin();
                        MailRepo.DeleteAccount(ParseInt(Request.Form["id"]));
                        Flash("info", "Mail account removed.");
                        redirectTab = "setup";
                        break;
                    case "testaccount":
                        {
                            RequireAdmin();
                            string to = Trim(Request.Form["to"]);
                            if (to.Length == 0) throw new Exception("Enter a recipient email address for the test.");
                            string fail = MailRepo.TestAccount(ParseInt(Request.Form["id"]), to);
                            Flash(fail == null ? "success" : "danger", fail == null
                                ? "Test message delivered to " + to + "."
                                : "Send failed: " + fail);
                            redirectTab = "setup";
                            break;
                        }
                    case "send":
                        {
                            string subject = Trim(Request.Form["subject"]);
                            if (subject.Length == 0) throw new Exception("Add a subject.");
                            string body = ComposeHtml(Request.Form["body"]);
                            if (body.Length == 0) throw new Exception("Write a message.");
                            int accountId = ParseInt(Request.Form["accountId"]);
                            DateTime? when = ParseLocal(Request.Form["schedule"]);
                            string mode = Trim(Request.Form["recipientMode"]);
                            string manual = Trim(Request.Form["to"]);
                            int queueId;
                            if (mode == "direct" || (mode != "audience" && manual.Length > 0))
                            {
                                if (manual.Length == 0) throw new Exception("Enter at least one recipient email address.");
                                queueId = MailRepo.Enqueue(accountId, subject, body, ParsePeople(manual),
                                    CurrentUser.UserId, when, FormBool("bulk"));
                            }
                            else
                            {
                                queueId = MailRepo.EnqueueToAudience(accountId, subject, body,
                                    Trim(Request.Form["audience"]), CurrentUser.UserId, when, FormBool("bulk"));
                            }
                            if (when.HasValue && when.Value > DateTime.UtcNow.AddMinutes(1))
                                Flash("success", "Campaign #" + queueId + " scheduled for " + when.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm") + ".");
                            else
                            {
                                string result = MailRepo.SendCampaign(queueId);
                                Flash("success", "Campaign #" + queueId + " processed: " + result + ".");
                            }
                            AuditService.Log("MailCampaign", "MailQueue", queueId, subject);
                            redirectTab = "queue";
                            break;
                        }
                    case "retryfailed":
                        {
                            int id = ParseInt(Request.Form["id"]);
                            string result = MailRepo.RetryFailed(id);
                            Flash("info", "Campaign #" + id + " retry: " + result);
                            redirectTab = "queue";
                            extraQuery = "&view=" + id;
                            break;
                        }
                    case "pause":
                    case "resume":
                    case "cancel":
                        {
                            int id = ParseInt(Request.Form["id"]);
                            if (Request.Form["op"] == "cancel") MailRepo.Cancel(id);
                            else MailRepo.Pause(id, Request.Form["op"] == "pause");
                            Flash("info", "Campaign updated.");
                            redirectTab = "queue";
                            break;
                        }
                    case "sendnow":
                        {
                            int id = ParseInt(Request.Form["id"]);
                            string result = MailRepo.SendCampaign(id);
                            Flash("success", "Campaign #" + id + ": " + result);
                            redirectTab = "queue";
                            break;
                        }
                    case "sync":
                        {
                            string result = MailRepo.SyncInbox(ParseInt(Request.Form["id"]));
                            Flash(result.StartsWith("IMAP sync failed", StringComparison.OrdinalIgnoreCase) ? "danger" : "success", result);
                            redirectTab = "inbox";
                            break;
                        }
                    case "savetemplate":
                        {
                            string name = Trim(Request.Form["name"]);
                            if (name.Length == 0) throw new Exception("Template name is required.");
                            int tid = ParseInt(Request.Form["templateId"]);
                            MailRepo.SaveTemplate(tid, name, Trim(Request.Form["subject"]), Request.Form["body"]);
                            Flash("success", tid > 0 ? "Template updated." : "Template saved.");
                            redirectTab = "templates";
                            break;
                        }
                    case "deletetemplate":
                        MailRepo.DeleteTemplate(ParseInt(Request.Form["templateId"]));
                        Flash("info", "Template removed.");
                        redirectTab = "templates";
                        break;
                    case "mark":
                        {
                            int id = ParseInt(Request.Form["messageId"]);
                            bool? read = Request.Form["read"] == "1" ? true : (Request.Form["read"] == "0" ? false : (bool?)null);
                            bool? star = Request.Form["star"] == "1" ? true : (Request.Form["star"] == "0" ? false : (bool?)null);
                            string moveFolder = Trim(Request.Form["moveFolder"]);
                            MailRepo.MarkMessage(id, read, star, string.IsNullOrEmpty(moveFolder) ? null : moveFolder);
                            redirectTab = "inbox";
                            string curFolder = Trim(Request.Form["curFolder"]);
                            string curMsg = Trim(Request.Form["curMsg"]);
                            if (!string.IsNullOrEmpty(curFolder)) extraQuery += "&folder=" + HttpUtility.UrlEncode(curFolder);
                            if (!string.IsNullOrEmpty(curMsg) && string.IsNullOrEmpty(moveFolder)) extraQuery += "&msg=" + HttpUtility.UrlEncode(curMsg);
                            break;
                        }
                    case "savesettings":
                        {
                            RequireAdmin();
                            MailRepo.SetSetting("Mail.FromName", Trim(Request.Form["fromName"]), CurrentUser.UserId);
                            MailRepo.SetSetting("Mail.DailyLimit", Trim(Request.Form["dailyLimit"]), CurrentUser.UserId);
                            MailRepo.SetSetting("Mail.PerMinute", Trim(Request.Form["perMinute"]), CurrentUser.UserId);
                            MailRepo.SetSetting("Mail.AutoSyncMinutes", Trim(Request.Form["autoSync"]), CurrentUser.UserId);
                            Flash("success", "Mail centre settings saved.");
                            redirectTab = "setup";
                            break;
                        }
                    case "suppress":
                        {
                            string email = Trim(Request.Form["email"]);
                            if (email.Length == 0) throw new Exception("Enter an email address.");
                            MailRepo.Suppress(email, "added by admin");
                            Flash("info", email + " added to the suppression list.");
                            redirectTab = "setup";
                            break;
                        }
                    case "unsuppress":
                        {
                            RequireAdmin();
                            string email = Trim(Request.Form["email"]);
                            MailRepo.Unsuppress(email);
                            Flash("info", email + " removed from the suppression list.");
                            redirectTab = "setup";
                            break;
                        }
                    default: throw new Exception("Unknown operation.");
                }
            }
            catch (Exception ex)
            {
                error = SqlHelper.FriendlyError(ex).Message;
                Global.WriteLog("MailCenter", "operation failed", ex);
            }
            if (error != null) Flash("danger", error);
            Redirect("/Admin/MailCenter.aspx?tab=" + redirectTab + extraQuery);
        }

        private void BuildBody()
        {
            switch (Tab())
            {
                case "queue": BodyHtml = QueueSection(); break;
                case "inbox": BodyHtml = InboxSection(); break;
                case "templates": BodyHtml = TemplatesSection(); break;
                case "setup": BodyHtml = IsAdmin ? SetupSection() : ComposeSection(); break;
                default: BodyHtml = ComposeSection(); break;
            }
        }

        private string ComposeSection()
        {
            DataTable accounts = MailRepo.Accounts();
            int templateId = ParseInt(Request.QueryString["templateId"]);
            int replyId = ParseInt(Request.QueryString["reply"]);
            string preTo = "", preSubject = "", preBody = "", preMode = "audience";

            if (templateId > 0)
            {
                DataRow tpl = MailRepo.Template(templateId);
                if (tpl != null)
                {
                    preSubject = Convert.ToString(tpl["Subject"]);
                    preBody = Convert.ToString(tpl["BodyHtml"]);
                }
            }
            else if (replyId > 0)
            {
                DataRow msg = MailRepo.Message(replyId);
                if (msg != null)
                {
                    preMode = "direct";
                    preTo = Convert.ToString(msg["FromAddress"]);
                    string origSub = Convert.ToString(msg["Subject"]);
                    preSubject = origSub.StartsWith("Re:", StringComparison.OrdinalIgnoreCase) ? origSub : "Re: " + origSub;
                    string origText = Convert.ToString(msg["BodyText"]);
                    if (string.IsNullOrWhiteSpace(origText))
                        origText = System.Text.RegularExpressions.Regex.Replace(Convert.ToString(msg["BodyHtml"]), "<[^>]+>", " ").Trim();
                    preBody = "\n\n--- On " + Convert.ToDateTime(msg["ReceivedUtc"]).ToString("yyyy-MM-dd HH:mm") + ", " + preTo + " wrote ---\n" + origText;
                }
            }

            var sb = new StringBuilder();
            sb.Append("<div class='mc-grid'>");

            // Main composer card
            sb.Append("<div class='mc-main'><div class='tile'><div class='tile__head d-flex justify-content-between align-items-center'><span>Compose message</span>");
            if (templateId > 0 || replyId > 0) sb.Append("<a class='small' href='?tab=compose'>Clear form</a>");
            sb.Append("</div><div class='tile__body'>");
            sb.Append("<form method='post' action='/Admin/MailCenter.aspx?tab=compose'>").Append(CsrfField());
            sb.Append("<input type='hidden' name='op' value='send'/>");
            sb.Append("<div class='mc-form-grid'>");

            sb.Append("<div class='mc-col-6'><label class='field-label' for='mcAccount'>Send from</label><select id='mcAccount' name='accountId' class='form-select form-select-sm'>");
            if (accounts.Rows.Count == 0)
                sb.Append("<option value='0'>Default Web.config / No mailbox configured</option>");
            foreach (DataRow a in accounts.Rows)
                sb.Append("<option value='").Append(a["AccountId"]).Append("'>")
                  .Append(E(a["Label"])).Append(" &lt;").Append(E(a["EmailAddress"])).Append("&gt;</option>");
            sb.Append("</select></div>");

            sb.Append("<div class='mc-col-6'><label class='field-label'>Recipient mode</label><div class='mc-mode-switch'>");
            sb.Append("<label class='mc-radio'><input type='radio' name='recipientMode' value='audience'").Append(preMode == "audience" ? " checked" : "").Append("/> Campus audience</label>");
            sb.Append("<label class='mc-radio'><input type='radio' name='recipientMode' value='direct'").Append(preMode == "direct" ? " checked" : "").Append("/> Specific emails</label>");
            sb.Append("</div></div>");

            sb.Append("<div class='mc-col-12' id='mcAudienceWrap'><label class='field-label' for='mcAudience'>Audience</label><select id='mcAudience' name='audience' class='form-select form-select-sm'>");
            sb.Append("<option value='students'>All active students</option>");
            sb.Append("<option value='faculty'>All active faculty</option>");
            sb.Append("<option value='all'>Everyone (students, faculty &amp; staff)</option>");
            sb.Append("<option value='role:Admin'>Administrators</option>");
            foreach (DataRow c in SafeCourses().Rows)
                sb.Append("<option value='course:").Append(E(c["CourseCode"])).Append("'>Course ").Append(E(c["CourseCode"])).Append("</option>");
            sb.Append("</select></div>");

            sb.Append("<div class='mc-col-12' id='mcToWrap'><label class='field-label' for='mcTo'>Specific recipients (comma separated)</label>");
            sb.Append("<input id='mcTo' name='to' value='").Append(Attr(preTo)).Append("' class='form-control form-control-sm' placeholder='name@example.com, second@example.com'/></div>");

            sb.Append("<div class='mc-col-12'><label class='field-label' for='mcSubject'>Subject</label>");
            sb.Append("<input id='mcSubject' name='subject' value='").Append(Attr(preSubject)).Append("' required class='form-control form-control-sm' maxlength='200' placeholder='Enter email subject...'/></div>");

            sb.Append("<div class='mc-col-12'><div class='mc-compose-bar'><label class='field-label mb-0' for='mcBody'>Message</label>");
            sb.Append("<div class='mc-tokens'>");
            foreach (string tok in new[] { "{{name}}", "{{email}}", "{{institution}}", "{{baseurl}}" })
                sb.Append("<button type='button' class='mc-chip' data-mc-token='").Append(tok).Append("'>").Append(tok).Append("</button>");
            sb.Append("<button type='button' id='mcPreviewBtn' class='mc-chip mc-chip--accent'>Preview</button>");
            sb.Append("</div></div>");
            sb.Append("<textarea id='mcBody' name='body' required rows='11' class='form-control form-control-sm mc-textarea' placeholder='Hello {{name}},&#10;&#10;Write your message here...'>")
              .Append(E(preBody)).Append("</textarea>");
            sb.Append("<div id='mcPreviewBox' class='mc-preview' hidden='hidden'></div>");
            sb.Append("<p class='field-hint'>Click a merge tag above to insert it at your cursor. Plain text or basic HTML is supported.</p></div>");

            sb.Append("<div class='mc-col-6'><label class='field-label' for='mcSchedule'>Schedule (optional, local time)</label>");
            sb.Append("<input id='mcSchedule' name='schedule' type='datetime-local' class='form-control form-control-sm'/></div>");
            sb.Append("<div class='mc-col-6 d-flex align-items-end'><label class='checkline mb-2'><input type='checkbox' name='bulk' value='1' checked/> Bulk campaign (adds unsubscribe link)</label></div>");
            sb.Append("<div class='mc-col-12 mc-compose-actions'><button class='btn btn-sms btn-sm'>Send now or schedule</button></div>");
            sb.Append("</div></form></div></div></div>");

            // Right rail: Templates & Delivery notes
            sb.Append("<div class='mc-side'>");
            sb.Append("<div class='tile mb-3'><div class='tile__head d-flex justify-content-between align-items-center'><span>Templates</span><a class='small' href='?tab=templates'>Manage</a></div><div class='tile__body'>");
            DataTable tpls = MailRepo.Templates();
            if (tpls.Rows.Count == 0)
            {
                sb.Append("<p class='small text-muted mb-2'>No templates saved yet.</p><a class='btn btn-outline-sms btn-sm' href='?tab=templates'>Create template</a>");
            }
            else
            {
                sb.Append("<p class='small text-muted mb-2'>Click a template to load its subject and body into the composer:</p><div class='mc-tpl-list'>");
                foreach (DataRow t in tpls.Rows)
                {
                    sb.Append("<a class='mc-tpl-pick' href='?tab=compose&amp;templateId=").Append(t["TemplateId"]).Append("'><strong>")
                      .Append(E(t["Name"])).Append("</strong><span>").Append(E(t["Subject"])).Append("</span></a>");
                }
                sb.Append("</div>");
            }
            sb.Append("</div></div>");

            sb.Append("<div class='tile'><div class='tile__head'>Delivery &amp; throttling</div><div class='tile__body small text-muted'>");
            sb.Append("<p class='mb-2'>Messages are sent in throttled batches (default 20/min) to protect mailbox reputation. Suppressed addresses are skipped automatically.</p>");
            sb.Append("<p class='mb-0'>Track live progress and retry any failed deliveries in the <a href='?tab=queue'>Queue tab</a>.</p>");
            sb.Append("</div></div></div></div>");
            return sb.ToString();
        }

        private string QueueSection()
        {
            DataTable dt = MailRepo.Queue(100);
            int total = dt.Rows.Count, sent = 0, active = 0, failed = 0;
            foreach (DataRow r in dt.Rows)
            {
                string st = Convert.ToString(r["Status"]);
                if (st == "sent") sent++;
                else if (st == "failed") failed++;
                else if (st == "queued" || st == "sending") active++;
            }

            var sb = new StringBuilder();
            sb.Append("<div class='mc-kpi-row mb-3'>");
            sb.Append("<div class='mc-kpi'><span class='mc-kpi__label'>Campaigns</span><strong class='mc-kpi__val'>").Append(total).Append("</strong></div>");
            sb.Append("<div class='mc-kpi'><span class='mc-kpi__label'>Completed</span><strong class='mc-kpi__val'>").Append(sent).Append("</strong></div>");
            sb.Append("<div class='mc-kpi'><span class='mc-kpi__label'>In queue</span><strong class='mc-kpi__val'>").Append(active).Append("</strong></div>");
            sb.Append("<div class='mc-kpi'><span class='mc-kpi__label'>Failed</span><strong class='mc-kpi__val'>").Append(failed).Append("</strong></div>");
            sb.Append("</div>");

            sb.Append("<div class='tile'><div class='tile__head'>Campaign queue</div><div class='tile__body sms-table-wrap table-wrap'>");
            sb.Append("<table class='table table-sm mc-table'><thead><tr><th>#</th><th>Subject</th><th>Status</th><th>Delivery progress</th><th>Created</th><th class='text-end'>Actions</th></tr></thead><tbody>");
            if (dt.Rows.Count == 0) sb.Append("<tr><td colspan='6' class='msg-empty'>Nothing queued yet. Compose your first message.</td></tr>");
            foreach (DataRow r in dt.Rows)
            {
                int id = Convert.ToInt32(r["QueueId"]);
                string status = Convert.ToString(r["Status"]);
                int totRec = Convert.ToInt32(r["TotalRecipients"]);
                int sentRec = Convert.ToInt32(r["SentCount"]);
                int failRec = Convert.ToInt32(r["FailedCount"]);
                int pct = totRec > 0 ? Math.Min(100, (int)Math.Round(sentRec * 100.0 / totRec)) : 0;

                sb.Append("<tr><td class='mono'>#").Append(id).Append("</td><td><div class='fw-semibold'>").Append(E(r["Subject"])).Append("</div>");
                if (r["LastError"] != DBNull.Value && !string.IsNullOrWhiteSpace(Convert.ToString(r["LastError"])))
                    sb.Append("<div class='small text-danger'>").Append(E(r["LastError"])).Append("</div>");
                sb.Append("</td><td><span class='badge ").Append(status == "sent" ? "badge-ok" : status == "failed" || status == "cancelled" ? "badge-off" : "badge-warn").Append("'>")
                  .Append(E(status)).Append("</span></td>");
                sb.Append("<td><div class='mc-prog'><div class='mc-prog__bar' style='width:").Append(pct).Append("%'></div></div>")
                  .Append("<div class='small mono mt-1'>").Append(sentRec).Append(" / ").Append(totRec)
                  .Append(failRec > 0 ? " <span class='text-danger'>(" + failRec + " failed)</span>" : "").Append("</div></td>");
                sb.Append("<td class='small mono'>").Append(E(Convert.ToDateTime(r["CreatedAtUtc"]).ToLocalTime().ToString("yyyy-MM-dd HH:mm"))).Append("</td>");
                sb.Append("<td class='text-end mc-actions'>");
                if (status != "sent" && status != "cancelled")
                {
                    sb.Append(FormButton("sendnow", id, "Send now", "imbtn")).Append(" ");
                    if (status == "paused") sb.Append(FormButton("resume", id, "Resume", "imbtn"));
                    else sb.Append(FormButton("pause", id, "Pause", "imbtn"));
                    sb.Append(" ").Append(FormButton("cancel", id, "Cancel", "imbtn", "Cancel this campaign?"));
                }
                if (failRec > 0 && status != "cancelled")
                    sb.Append(" ").Append(FormButton("retryfailed", id, "Retry failed", "imbtn"));
                sb.Append(" <a class='imbtn' href='?tab=queue&amp;view=").Append(id).Append("'>Recipients</a></td></tr>");
            }
            sb.Append("</tbody></table>");
            int view = ParseInt(Request.QueryString["view"]);
            if (view > 0)
            {
                sb.Append("<div class='mc-subpanel'><div class='d-flex justify-content-between align-items-center mb-2'><h2 class='h6 mb-0'>Recipients for campaign #").Append(view).Append("</h2><a class='small' href='?tab=queue'>Close</a></div>");
                sb.Append("<table class='table table-sm'><thead><tr><th>Email</th><th>Name</th><th>Status</th><th>Error</th></tr></thead><tbody>");
                foreach (DataRow p in MailRepo.Recipients(view).Rows)
                    sb.Append("<tr><td class='mono small'>").Append(E(p["Email"])).Append("</td><td>").Append(E(p["DisplayName"]))
                      .Append("</td><td><span class='badge ").Append(Convert.ToString(p["Status"]) == "sent" ? "badge-ok" : Convert.ToString(p["Status"]) == "failed" ? "badge-off" : "badge-warn").Append("'>").Append(E(p["Status"]))
                      .Append("</span></td><td class='small text-danger'>").Append(E(p["Error"])).Append("</td></tr>");
                sb.Append("</tbody></table></div>");
            }
            sb.Append("</div></div>");
            return sb.ToString();
        }

        private string InboxSection()
        {
            string folder = Trim(Request.QueryString["folder"]).ToUpperInvariant();
            if (folder != "INBOX" && folder != "STARRED" && folder != "ARCHIVE" && folder != "TRASH") folder = "INBOX";
            string q = Trim(Request.QueryString["q"]);
            int msgId = ParseInt(Request.QueryString["msg"]);

            Dictionary<string, int> counts = MailRepo.FolderCounts();
            DataTable dt = MailRepo.Messages(folder, q, 100);
            DataRow selected = msgId > 0 ? MailRepo.Message(msgId) : null;
            if (selected != null && !Convert.ToBoolean(selected["IsRead"]))
                MailRepo.MarkMessage(msgId, true, null, null);

            var sb = new StringBuilder();
            // Toolbar
            sb.Append("<div class='mc-inbox-bar mb-3'>");
            sb.Append("<form method='get' class='mc-search'><input type='hidden' name='tab' value='inbox'/><input type='hidden' name='folder' value='").Append(Attr(folder)).Append("'/>");
            sb.Append("<input name='q' value='").Append(Attr(q)).Append("' class='form-control form-control-sm' placeholder='Search subject, sender, or recipient...'/>");
            sb.Append("<button class='btn btn-outline-sms btn-sm'>Search</button>");
            if (q.Length > 0) sb.Append("<a class='btn btn-link btn-sm' href='?tab=inbox&amp;folder=").Append(Attr(folder)).Append("'>Clear</a>");
            sb.Append("</form>");
            sb.Append(FormButton("sync", 0, "Sync IMAP now", "btn btn-sms btn-sm"));
            sb.Append("</div>");

            // 3-pane shell
            sb.Append("<div class='mc-inbox-shell'>");

            // 1. Folder rail
            sb.Append("<aside class='mc-folders' aria-label='Mail folders'>");
            AppendFolderLink(sb, "INBOX", "Inbox", counts["INBOX"], counts["UNREAD"], folder);
            AppendFolderLink(sb, "STARRED", "Starred", counts["STARRED"], 0, folder);
            AppendFolderLink(sb, "ARCHIVE", "Archive", counts["ARCHIVE"], 0, folder);
            AppendFolderLink(sb, "TRASH", "Trash", counts["TRASH"], 0, folder);
            sb.Append("</aside>");

            // 2. Message list
            sb.Append("<div class='mc-msg-list'>");
            if (dt.Rows.Count == 0)
            {
                sb.Append("<div class='mc-empty-list'><p class='msg-empty mb-1'>No messages in ").Append(E(Cap(folder.ToLowerInvariant()))).Append(".</p>");
                if (folder == "INBOX") sb.Append("<p class='small text-muted mb-0'>Configure IMAP in Setup and click Sync IMAP now.</p>");
                sb.Append("</div>");
            }
            foreach (DataRow r in dt.Rows)
            {
                int id = Convert.ToInt32(r["MessageId"]);
                bool isRead = Convert.ToBoolean(r["IsRead"]);
                bool isStar = Convert.ToBoolean(r["IsStarred"]);
                bool active = id == msgId;
                sb.Append("<div class='mc-msg-row").Append(isRead ? "" : " is-unread").Append(active ? " is-active" : "").Append("'>");
                sb.Append("<form method='post' action='/Admin/MailCenter.aspx' class='mc-star-form'>").Append(CsrfField())
                  .Append("<input type='hidden' name='op' value='mark'/><input type='hidden' name='messageId' value='").Append(id).Append("'/>")
                  .Append("<input type='hidden' name='star' value='").Append(isStar ? "0" : "1").Append("'/>")
                  .Append("<input type='hidden' name='curFolder' value='").Append(Attr(folder)).Append("'/>")
                  .Append("<input type='hidden' name='curMsg' value='").Append(msgId > 0 ? msgId.ToString() : "").Append("'/>")
                  .Append("<button type='submit' class='mc-star-btn").Append(isStar ? " is-starred" : "").Append("' title='").Append(isStar ? "Unstar" : "Star").Append("'>").Append(isStar ? "&#9733;" : "&#9734;").Append("</button></form>");
                sb.Append("<a class='mc-msg-link' href='?tab=inbox&amp;folder=").Append(Attr(folder)).Append(q.Length > 0 ? "&amp;q=" + HttpUtility.UrlEncode(q) : "").Append("&amp;msg=").Append(id).Append("'>");
                sb.Append("<div class='mc-msg-top'><span class='mc-msg-from'>").Append(E(r["FromAddress"])).Append("</span><span class='mc-msg-date'>")
                  .Append(E(Convert.ToDateTime(r["ReceivedUtc"]).ToLocalTime().ToString("MMM dd"))).Append("</span></div>");
                sb.Append("<div class='mc-msg-sub'>").Append(E(r["Subject"])).Append("</div>");
                sb.Append("</a></div>");
            }
            sb.Append("</div>");

            // 3. Reading pane
            sb.Append("<div class='mc-reader'>");
            if (selected == null)
            {
                sb.Append("<div class='mc-reader-empty'><strong>Select a message</strong><p class='small text-muted mb-0'>Choose any email from the list to read, reply, star, or archive it.</p></div>");
            }
            else
            {
                int selId = Convert.ToInt32(selected["MessageId"]);
                bool selStar = Convert.ToBoolean(selected["IsStarred"]);
                string selFolder = Convert.ToString(selected["Folder"]);
                sb.Append("<div class='mc-reader__head'>");
                sb.Append("<div><h2 class='h5 mb-1'>").Append(E(selected["Subject"])).Append("</h2>");
                sb.Append("<div class='small text-muted'>From: <strong>").Append(E(selected["FromAddress"])).Append("</strong> &rarr; ").Append(E(selected["ToAddress"]))
                  .Append(" &middot; ").Append(E(Convert.ToDateTime(selected["ReceivedUtc"]).ToLocalTime().ToString("yyyy-MM-dd HH:mm"))).Append("</div></div>");
                sb.Append("<div class='mc-reader__actions'>");
                sb.Append("<a class='btn btn-sms btn-sm' href='?tab=compose&amp;reply=").Append(selId).Append("'>Reply</a>");
                sb.Append(InboxActionBtn(selId, selStar ? "Unstar" : "Star", "star", selStar ? "0" : "1", null, folder, selId));
                sb.Append(InboxActionBtn(selId, "Mark unread", "read", "0", null, folder, selId));
                if (selFolder != "ARCHIVE") sb.Append(InboxActionBtn(selId, "Archive", "moveFolder", "ARCHIVE", null, folder, selId));
                if (selFolder != "TRASH") sb.Append(InboxActionBtn(selId, "Delete", "moveFolder", "TRASH", "Move this message to Trash?", folder, selId));
                else sb.Append(InboxActionBtn(selId, "Restore", "moveFolder", "INBOX", null, folder, selId));
                sb.Append("</div></div>");

                string html = Convert.ToString(selected["BodyHtml"]);
                sb.Append("<div class='mc-reader__body'>").Append(string.IsNullOrEmpty(html)
                    ? "<pre class='mail-text'>" + HttpUtility.HtmlEncode(Convert.ToString(selected["BodyText"])) + "</pre>"
                    : Sanitize(html)).Append("</div>");
            }
            sb.Append("</div></div>");
            return sb.ToString();
        }

        private static void AppendFolderLink(StringBuilder sb, string key, string label, int total, int unread, string activeFolder)
        {
            sb.Append("<a class='mc-folder").Append(key == activeFolder ? " is-active" : "").Append("' href='?tab=inbox&amp;folder=").Append(key).Append("'>")
              .Append("<span>").Append(label).Append("</span><span class='mc-folder__cnt'>")
              .Append(unread > 0 ? unread + " / " + total : total.ToString()).Append("</span></a>");
        }

        private string InboxActionBtn(int msgId, string label, string field, string val, string confirm, string curFolder, int curMsg)
        {
            var sb = new StringBuilder("<form method='post' action='/Admin/MailCenter.aspx' style='display:inline'>");
            sb.Append(CsrfField()).Append("<input type='hidden' name='op' value='mark'/><input type='hidden' name='messageId' value='").Append(msgId).Append("'/>");
            sb.Append("<input type='hidden' name='").Append(field).Append("' value='").Append(Attr(val)).Append("'/>");
            sb.Append("<input type='hidden' name='curFolder' value='").Append(Attr(curFolder)).Append("'/>");
            sb.Append("<input type='hidden' name='curMsg' value='").Append(curMsg).Append("'/>");
            sb.Append("<button class='imbtn' type='submit'").Append(string.IsNullOrEmpty(confirm) ? "" : " data-confirm='" + Attr(confirm) + "'").Append(">").Append(E(label)).Append("</button></form>");
            return sb.ToString();
        }

        private string TemplatesSection()
        {
            int editId = ParseInt(Request.QueryString["edit"]);
            DataRow editRow = editId > 0 ? MailRepo.Template(editId) : null;
            DataTable dt = MailRepo.Templates();

            var sb = new StringBuilder("<div class='mc-grid mc-grid--even'><div class='mc-main'><div class='tile'><div class='tile__head'>Saved templates</div><div class='tile__body'>");
            if (dt.Rows.Count == 0) sb.Append("<p class='msg-empty'>No templates yet. Create your first reusable template on the right.</p>");
            foreach (DataRow r in dt.Rows)
            {
                int id = Convert.ToInt32(r["TemplateId"]);
                sb.Append("<div class='mail-template'><div><strong>").Append(E(r["Name"])).Append("</strong><div class='small text-muted'>")
                  .Append(E(r["Subject"])).Append("</div></div><div class='mc-actions'>")
                  .Append("<a class='imbtn' href='?tab=compose&amp;templateId=").Append(id).Append("'>Use</a> ")
                  .Append("<a class='imbtn' href='?tab=templates&amp;edit=").Append(id).Append("'>Edit</a> ")
                  .Append(FormButton("deletetemplate", 0, "Delete", "imbtn", "Delete this template?", "templateId", id.ToString()))
                  .Append("</div></div>");
            }
            sb.Append("</div></div></div>");

            sb.Append("<div class='mc-side'><div class='tile'><div class='tile__head d-flex justify-content-between align-items-center'><span>")
              .Append(editRow != null ? "Edit template" : "New template").Append("</span>");
            if (editRow != null) sb.Append("<a class='small' href='?tab=templates'>Cancel edit</a>");
            sb.Append("</div><div class='tile__body'>");
            sb.Append("<form method='post' action='/Admin/MailCenter.aspx?tab=templates'>").Append(CsrfField());
            sb.Append("<input type='hidden' name='op' value='savetemplate'/><input type='hidden' name='templateId' value='").Append(editRow != null ? editId : 0).Append("'/>");
            sb.Append("<label class='field-label'>Name</label><input name='name' required value='").Append(Attr(editRow != null ? editRow["Name"] : "")).Append("' class='form-control form-control-sm mb-2' maxlength='80' placeholder='Fee reminder'/>");
            sb.Append("<label class='field-label'>Subject</label><input name='subject' required value='").Append(Attr(editRow != null ? editRow["Subject"] : "")).Append("' class='form-control form-control-sm mb-2' maxlength='200' placeholder='Reminder: Semester fee due'/>");
            sb.Append("<label class='field-label'>Body</label><textarea name='body' required rows='9' class='form-control form-control-sm mb-2' placeholder='Hello {{name}},...'>").Append(E(editRow != null ? editRow["BodyHtml"] : "")).Append("</textarea>");
            sb.Append("<button class='btn btn-sms btn-sm'>").Append(editRow != null ? "Update template" : "Save template").Append("</button></form>");
            sb.Append("</div></div></div></div>");
            return sb.ToString();
        }

        private string SetupSection()
        {
            DataTable accounts = MailRepo.Accounts();
            int editId = ParseInt(Request.QueryString["edit"]);
            DataRow editAcc = editId > 0 ? MailRepo.Account(editId) : null;
            string adminEmail = "";
            try { adminEmail = UsersRepo.FindById(CurrentUser.UserId).Email; } catch (Exception) { adminEmail = ""; }

            var sb = new StringBuilder("<div class='mc-grid mc-grid--even'>");
            sb.Append("<div class='mc-main'><div class='tile mb-3'><div class='tile__head'>Mailbox accounts</div><div class='tile__body sms-table-wrap table-wrap'>");
            sb.Append("<table class='table table-sm'><thead><tr><th>Label</th><th>Address</th><th>SMTP</th><th>Default</th><th>Last sync</th><th class='text-end'>Actions</th></tr></thead><tbody>");
            if (accounts.Rows.Count == 0) sb.Append("<tr><td colspan='6' class='msg-empty'>No accounts yet. Add one below using a provider preset.</td></tr>");
            foreach (DataRow a in accounts.Rows)
            {
                int id = Convert.ToInt32(a["AccountId"]);
                sb.Append("<tr><td><strong>").Append(E(a["Label"])).Append("</strong>");
                if (a["LastError"] != DBNull.Value && !string.IsNullOrWhiteSpace(Convert.ToString(a["LastError"])))
                    sb.Append("<div class='small text-danger'>").Append(E(a["LastError"])).Append("</div>");
                sb.Append("</td><td>").Append(E(a["EmailAddress"])).Append("</td>");
                sb.Append("<td class='small mono'>").Append(E(a["SmtpHost"])).Append(":").Append(E(a["SmtpPort"])).Append("</td>");
                sb.Append("<td>").Append(Convert.ToBoolean(a["IsDefault"]) ? "<span class='badge badge-ok'>Default</span>" : "").Append("</td>");
                sb.Append("<td class='small mono'>").Append(a["LastSyncUtc"] == DBNull.Value ? "Never" : E(Convert.ToDateTime(a["LastSyncUtc"]).ToLocalTime().ToString("yyyy-MM-dd HH:mm"))).Append("</td>");
                sb.Append("<td class='text-end mc-actions'><a class='imbtn' href='?tab=setup&amp;edit=").Append(id).Append("'>Edit</a> ")
                  .Append(FormButton("testaccount", id, "Test", "imbtn", null, "to", adminEmail)).Append(" ")
                  .Append(FormButton("sync", id, "Sync", "imbtn")).Append(" ")
                  .Append(FormButton("deleteaccount", id, "Delete", "imbtn", "Remove this account?")).Append("</td></tr>");
            }
            sb.Append("</tbody></table></div></div>");

            sb.Append("<div class='tile'><div class='tile__head d-flex justify-content-between align-items-center'><span>")
              .Append(editAcc != null ? "Edit mailbox account" : "Add mailbox account").Append("</span>");
            if (editAcc != null) sb.Append("<a class='small' href='?tab=setup'>Cancel edit</a>");
            sb.Append("</div><div class='tile__body'>");
            sb.Append("<form method='post' action='/Admin/MailCenter.aspx?tab=setup' class='mc-form-grid'>").Append(CsrfField());
            sb.Append("<input type='hidden' name='op' value='saveaccount'/><input type='hidden' name='id' value='").Append(editAcc != null ? editId : 0).Append("'/>");
            sb.Append("<div class='mc-col-12 mc-presets'><span class='small text-muted'>Quick presets:</span> ");
            sb.Append("<button type='button' class='mc-chip' data-mc-preset='gmail'>Gmail</button>");
            sb.Append("<button type='button' class='mc-chip' data-mc-preset='outlook'>Outlook / 365</button>");
            sb.Append("<button type='button' class='mc-chip' data-mc-preset='yahoo'>Yahoo</button>");
            sb.Append("<button type='button' class='mc-chip' data-mc-preset='zoho'>Zoho</button>");
            sb.Append("</div>");
            sb.Append("<div class='mc-col-6'><label class='field-label'>Label</label><input name='label' required value='").Append(Attr(editAcc != null ? editAcc["Label"] : "")).Append("' class='form-control form-control-sm' placeholder='Admissions desk'/></div>");
            sb.Append("<div class='mc-col-6'><label class='field-label'>Email address</label><input name='email' type='email' required value='").Append(Attr(editAcc != null ? editAcc["EmailAddress"] : "")).Append("' class='form-control form-control-sm'/></div>");
            sb.Append("<div class='mc-col-6'><label class='field-label'>Display name</label><input name='display' value='").Append(Attr(editAcc != null ? editAcc["DisplayName"] : "")).Append("' class='form-control form-control-sm'/></div>");
            sb.Append("<div class='mc-col-6 d-flex align-items-end'><label class='checkline mb-1'><input type='checkbox' name='isDefault' value='1'").Append(editAcc != null && Convert.ToBoolean(editAcc["IsDefault"]) ? " checked" : "").Append("/> Default account</label></div>");
            sb.Append("<div class='mc-col-6'><label class='field-label'>SMTP host</label><input name='smtpHost' value='").Append(Attr(editAcc != null ? editAcc["SmtpHost"] : "")).Append("' class='form-control form-control-sm' placeholder='smtp.gmail.com'/></div>");
            sb.Append("<div class='mc-col-3'><label class='field-label'>Port</label><input name='smtpPort' value='").Append(Attr(editAcc != null ? editAcc["SmtpPort"] : "587")).Append("' class='form-control form-control-sm'/></div>");
            sb.Append("<div class='mc-col-3 d-flex align-items-end'><label class='checkline mb-1'><input type='checkbox' name='smtpSsl' value='1'").Append(editAcc == null || Convert.ToBoolean(editAcc["SmtpSsl"]) ? " checked" : "").Append("/> SSL</label></div>");
            sb.Append("<div class='mc-col-6'><label class='field-label'>SMTP user</label><input name='smtpUser' value='").Append(Attr(editAcc != null ? editAcc["SmtpUser"] : "")).Append("' class='form-control form-control-sm' autocomplete='off'/></div>");
            sb.Append("<div class='mc-col-6'><label class='field-label'>SMTP app password</label><input name='smtpPassword' type='password' class='form-control form-control-sm' autocomplete='new-password' placeholder='").Append(editAcc != null ? "Leave blank to keep existing" : "16-char app password").Append("'/></div>");
            sb.Append("<div class='mc-col-6'><label class='field-label'>IMAP host</label><input name='imapHost' value='").Append(Attr(editAcc != null ? editAcc["ImapHost"] : "")).Append("' class='form-control form-control-sm' placeholder='imap.gmail.com'/></div>");
            sb.Append("<div class='mc-col-3'><label class='field-label'>Port</label><input name='imapPort' value='").Append(Attr(editAcc != null ? editAcc["ImapPort"] : "993")).Append("' class='form-control form-control-sm'/></div>");
            sb.Append("<div class='mc-col-3 d-flex align-items-end'><label class='checkline mb-1'><input type='checkbox' name='imapSsl' value='1'").Append(editAcc == null || Convert.ToBoolean(editAcc["ImapSsl"]) ? " checked" : "").Append("/> SSL</label></div>");
            sb.Append("<div class='mc-col-6'><label class='field-label'>IMAP user</label><input name='imapUser' value='").Append(Attr(editAcc != null ? editAcc["ImapUser"] : "")).Append("' class='form-control form-control-sm' autocomplete='off'/></div>");
            sb.Append("<div class='mc-col-6'><label class='field-label'>IMAP app password</label><input name='imapPassword' type='password' class='form-control form-control-sm' autocomplete='new-password' placeholder='").Append(editAcc != null ? "Leave blank to keep existing" : "16-char app password").Append("'/></div>");
            sb.Append("<div class='mc-col-3'><label class='field-label'>Daily limit</label><input name='dailyLimit' value='").Append(Attr(editAcc != null ? editAcc["DailyLimit"] : "400")).Append("' class='form-control form-control-sm'/></div>");
            sb.Append("<div class='mc-col-3'><label class='field-label'>Per minute</label><input name='perMinute' value='").Append(Attr(editAcc != null ? editAcc["PerMinute"] : "20")).Append("' class='form-control form-control-sm'/></div>");
            sb.Append("<div class='mc-col-6 d-flex align-items-end'><label class='checkline mb-1'><input type='checkbox' name='isActive' value='1'").Append(editAcc == null || Convert.ToBoolean(editAcc["IsActive"]) ? " checked" : "").Append("/> Active</label></div>");
            sb.Append("<div class='mc-col-12'><button class='btn btn-sms btn-sm'>").Append(editAcc != null ? "Update account" : "Save account").Append("</button></div>");
            sb.Append("</form></div></div></div>");

            sb.Append("<div class='mc-side'><div class='tile mb-3'><div class='tile__head'>Sending rules</div><div class='tile__body'>");
            sb.Append("<form method='post' action='/Admin/MailCenter.aspx?tab=setup'>").Append(CsrfField());
            sb.Append("<input type='hidden' name='op' value='savesettings'/>");
            sb.Append("<label class='field-label'>From name</label><input name='fromName' class='form-control form-control-sm mb-2' value='").Append(Attr(MailRepo.GetSetting("Mail.FromName", "Campus Office"))).Append("'/>");
            sb.Append("<label class='field-label'>Daily limit</label><input name='dailyLimit' class='form-control form-control-sm mb-2' value='").Append(Attr(MailRepo.GetSetting("Mail.DailyLimit", "400"))).Append("'/>");
            sb.Append("<label class='field-label'>Per minute</label><input name='perMinute' class='form-control form-control-sm mb-2' value='").Append(Attr(MailRepo.GetSetting("Mail.PerMinute", "20"))).Append("'/>");
            sb.Append("<label class='field-label'>Receive every (minutes)</label><input name='autoSync' class='form-control form-control-sm mb-2' value='").Append(Attr(MailRepo.GetSetting("Mail.AutoSyncMinutes", "2"))).Append("'/>");
            sb.Append("<button class='btn btn-sms btn-sm'>Save rules</button></form></div></div>");

            sb.Append("<div class='tile mb-3'><div class='tile__head'>Send test email</div><div class='tile__body'>");
            sb.Append("<form method='post' action='/Admin/MailCenter.aspx?tab=setup' class='toolbar'>").Append(CsrfField());
            sb.Append("<input type='hidden' name='op' value='testaccount'/><input type='hidden' name='id' value='0'/>");
            sb.Append("<input name='to' type='email' required value='").Append(Attr(adminEmail)).Append("' class='form-control form-control-sm toolbar__grow' placeholder='recipient@example.com'/>");
            sb.Append("<button class='btn btn-outline-sms btn-sm'>Send test</button></form></div></div>");

            sb.Append("<div class='tile'><div class='tile__head'>Suppression list</div><div class='tile__body small'>");
            sb.Append("<form method='post' action='/Admin/MailCenter.aspx?tab=setup' class='toolbar mb-2'>").Append(CsrfField());
            sb.Append("<input type='hidden' name='op' value='suppress'/><input name='email' type='email' required class='form-control form-control-sm toolbar__grow' placeholder='address@example.com'/>");
            sb.Append("<button class='btn btn-outline-sms btn-sm'>Suppress</button></form>");
            DataTable sups = MailRepo.Suppressions();
            if (sups.Rows.Count == 0) sb.Append("<p class='text-muted mb-0'>No suppressed addresses.</p>");
            foreach (DataRow s in sups.Rows)
            {
                sb.Append("<div class='mc-sup-row'><span class='mono small'>").Append(E(s["Email"])).Append("</span>")
                  .Append(FormButton("unsuppress", 0, "Remove", "imbtn", null, "email", Convert.ToString(s["Email"])))
                  .Append("</div>");
            }
            sb.Append("</div></div></div></div>");
            return sb.ToString();
        }

        // ---------------------------------------------------------------- helpers

        private DataTable SafeCourses()
        {
            try { return SqlHelper.FillDataTable("SELECT CourseCode FROM dbo.Courses ORDER BY CourseCode"); }
            catch (Exception) { return new DataTable(); }
        }

        private static DateTime? ParseLocal(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;
            DateTime dt;
            if (!DateTime.TryParse(raw, out dt)) return null;
            return DateTime.SpecifyKind(dt, DateTimeKind.Local).ToUniversalTime();
        }

        private static IEnumerable<KeyValuePair<string, string>> ParsePeople(string raw)
        {
            var list = new List<KeyValuePair<string, string>>();
            foreach (string part in (raw ?? "").Split(new[] { ',', ';', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string email = part.Trim();
                int lt = email.LastIndexOf('<');
                string name = null;
                if (lt >= 0 && email.EndsWith(">"))
                {
                    name = email.Substring(0, lt).Trim().Trim('"');
                    email = email.Substring(lt + 1).TrimEnd('>').Trim();
                }
                list.Add(new KeyValuePair<string, string>(email, name));
            }
            return list;
        }

        private static string ComposeHtml(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";
            string raw = text.Trim();
            if (raw.IndexOf("<", StringComparison.Ordinal) >= 0) return Sanitize(raw);
            string safe = HttpUtility.HtmlEncode(raw);
            return "<p>" + safe.Replace("\r\n", "\n").Replace("\n\n", "</p><p>").Replace("\n", "<br/>") + "</p>";
        }

        private static string Sanitize(string html)
        {
            string s = html ?? "";
            s = System.Text.RegularExpressions.Regex.Replace(s, @"(?is)<(script|style|iframe|object|embed|form|input|button|link|meta)[^>]*>.*?</\1>", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            s = System.Text.RegularExpressions.Regex.Replace(s, @"(?is)<(script|style|iframe|object|embed|form|input|button|link|meta)[^>]*/?>", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            s = System.Text.RegularExpressions.Regex.Replace(s, @"(?i)\son[a-z]+\s*=\s*(""[^""]*""|'[^']*'|[^\s>]+)", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            s = System.Text.RegularExpressions.Regex.Replace(s, @"(?i)(href|src)\s*=\s*(""|')?\s*javascript:[^""'\s>]*", "$1=\"#\"", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            return s;
        }

        private string FormButton(string op, int id, string label, string css, string confirm = null, string extraName = null, string extraValue = null)
        {
            var sb = new StringBuilder("<form method='post' action='/Admin/MailCenter.aspx' style='display:inline'>");
            sb.Append(CsrfField()).Append("<input type='hidden' name='op' value='").Append(Attr(op)).Append("'/>");
            if (id > 0) sb.Append("<input type='hidden' name='id' value='").Append(id).Append("'/>");
            if (!string.IsNullOrEmpty(extraName))
                sb.Append("<input type='hidden' name='").Append(Attr(extraName)).Append("' value='").Append(Attr(extraValue)).Append("'/>");
            sb.Append("<button class='").Append(Attr(css)).Append("' type='submit'")
              .Append(string.IsNullOrEmpty(confirm) ? "" : " data-confirm='" + Attr(confirm) + "'").Append(">")
              .Append(E(label)).Append("</button></form>");
            return sb.ToString();
        }

        private void RequireAdmin()
        {
            if (!IsAdmin) throw new Exception("Only an administrator can change mail accounts or institution settings.");
        }

        private static string Trim(string s) { return (s ?? "").Trim(); }
        private static int ParseInt(string s, int fallback = 0) { int n; return int.TryParse(s, out n) ? n : fallback; }
        private static bool FormBool(string name) { return HttpContext.Current.Request.Form[name] == "1"; }
        private static string Cap(string s) { return string.IsNullOrEmpty(s) ? s : char.ToUpperInvariant(s[0]) + s.Substring(1); }
    }
}

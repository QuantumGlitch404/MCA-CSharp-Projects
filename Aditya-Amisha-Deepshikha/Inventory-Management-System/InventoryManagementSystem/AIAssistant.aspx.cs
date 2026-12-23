using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InventoryManagementSystem
{
    public partial class AIAssistant : Page
    {
        private DataTable ChatHistory
        {
            get
            {
                if (ViewState["AIChatHistory"] == null)
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("UserPrompt", typeof(string));
                    dt.Columns.Add("AssistantResponse", typeof(string));
                    dt.Columns.Add("Timestamp", typeof(DateTime));
                    ViewState["AIChatHistory"] = dt;
                }
                return (DataTable)ViewState["AIChatHistory"];
            }
            set
            {
                ViewState["AIChatHistory"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] == null || Session["UserID"] == null)
            {
                Response.Redirect("~/Login.aspx?msg=unauthorized");
                return;
            }

            if (!IsPostBack)
            {
                // Pre-populate with initial comprehensive summary on first visit
                ExecuteAIQuery("Provide a comprehensive inventory health summary");
            }
        }

        protected void BtnAsk_Click(object sender, EventArgs e)
        {
            string query = txtQuery.Text.Trim();
            if (!string.IsNullOrEmpty(query))
            {
                ExecuteAIQuery(query);
                txtQuery.Text = string.Empty;
            }
        }

        protected void BtnPromptChip_Click(object sender, EventArgs e)
        {
            LinkButton btn = sender as LinkButton;
            if (btn != null)
            {
                string prompt = btn.CommandArgument;
                ExecuteAIQuery(prompt);
            }
        }

        protected void BtnClearChat_Click(object sender, EventArgs e)
        {
            DataTable history = ChatHistory;
            history.Rows.Clear();
            ChatHistory = history;

            rptChatHistory.DataSource = history;
            rptChatHistory.DataBind();
        }

        private void ExecuteAIQuery(string userQuery)
        {
            try
            {
                string responseMarkdown = AIAssistantService.ProcessUserQuery(userQuery);

                DataTable history = ChatHistory;
                DataRow newRow = history.NewRow();
                newRow["UserPrompt"] = userQuery;
                newRow["AssistantResponse"] = responseMarkdown;
                newRow["Timestamp"] = DateTime.Now;
                history.Rows.Add(newRow);
                ChatHistory = history;

                rptChatHistory.DataSource = history;
                rptChatHistory.DataBind();

                // Re-trigger client-side markdown parse
                ScriptManager.RegisterStartupScript(this, GetType(), "renderMd", "if (typeof renderMarkdownBubbles === 'function') { setTimeout(renderMarkdownBubbles, 50); }", true);
            }
            catch (Exception ex)
            {
                DataTable history = ChatHistory;
                DataRow newRow = history.NewRow();
                newRow["UserPrompt"] = userQuery;
                newRow["AssistantResponse"] = "An error occurred while analyzing inventory metrics: " + ex.Message;
                newRow["Timestamp"] = DateTime.Now;
                history.Rows.Add(newRow);
                ChatHistory = history;

                rptChatHistory.DataSource = history;
                rptChatHistory.DataBind();
            }
        }
    }
}

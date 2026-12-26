using System;
using System.Web;
public partial class AiAssistant:PortalPage
{
    protected void Page_Load(object sender,EventArgs e)
    {litMode.Text=ExternalIntegrations.AiReady ? "<span class='chip'>OpenAI Connected</span>" : "<span class='chip'>Offline Help Mode</span>";}
    protected void btnAsk_Click(object sender,EventArgs e)
    {
        try{lblAnswer.Text="<p class='notice'>"+HttpUtility.HtmlEncode(AiService.Answer(txtQuestion.Text))+"</p>";}
        catch(ArgumentException ex){Input.Message(lblAnswer,ex.Message,true);}
        catch(Exception){Input.Message(lblAnswer,"The online AI provider is unavailable. Try again later.",true);}
    }
}

using System;
using OnlinePizza.Data;

/// <summary>Admin reads customer feedback, newest first (US-19).</summary>
public partial class Admin_FeedbackPage : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var list = new FeedbackRepository().GetAll();
        pnlEmpty.Visible = list.Count == 0;
        rptFeedback.DataSource = list;
        rptFeedback.DataBind();
    }
}

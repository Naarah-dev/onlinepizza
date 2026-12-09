using System;
using OnlinePizza.Data;

/// <summary>Customer writes feedback to the admin (US-18).</summary>
public partial class FeedbackPage : CustomerPage
{
    protected void btnSend_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        var message = txtMessage.Text.Trim();
        if (message.Length == 0 || message.Length > 1000) return;
        var subject = txtSubject.Text.Trim();
        if (subject.Length > 150) subject = subject.Substring(0, 150);

        new FeedbackRepository().Add(CustomerId, subject, message);
        txtSubject.Text = "";
        txtMessage.Text = "";
        pnlSent.Visible = true;
    }
}

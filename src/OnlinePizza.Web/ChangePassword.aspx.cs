using System;
using OnlinePizza.Data;

/// <summary>Change password after verifying the current one (US-20).</summary>
public partial class ChangePasswordPage : CustomerPage
{
    protected void btnChange_Click(object sender, EventArgs e)
    {
        pnlDone.Visible = false;
        lblError.Visible = false;
        if (!Page.IsValid) return;
        if (!OnlinePizza.Data.Validators.IsStrongPassword(txtNew.Text)) { ShowError("New password: " + OnlinePizza.Data.Validators.PasswordRuleText); return; }
        if (txtNew.Text != txtConfirm.Text) { ShowError("Passwords do not match."); return; }
        if (txtNew.Text == txtCurrent.Text) { ShowError("The new password must be different from the current one."); return; }

        if (!new AccountRepository().ChangePassword(CustomerId, txtCurrent.Text, txtNew.Text))
        {
            ShowError("Your current password is incorrect.");
            return;
        }
        pnlDone.Visible = true;
    }

    private void ShowError(string message)
    {
        lblError.Text = Server.HtmlEncode(message);
        lblError.Visible = true;
    }
}

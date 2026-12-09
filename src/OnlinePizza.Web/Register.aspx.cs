using System;
using OnlinePizza.Data;

/// <summary>Customer registration (US-01).</summary>
public partial class Register : System.Web.UI.Page
{
    protected void btnRegister_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;

        // Server-side checks repeat the client rules (never trust the browser)
        if (!OnlinePizza.Data.Validators.IsUsername(txtUsername.Text)) { ShowError("Username must be 4–30 letters, numbers or underscore."); return; }
        if (!OnlinePizza.Data.Validators.IsEmail(txtEmail.Text)) { ShowError("Please enter a valid email address."); return; }
        if (!OnlinePizza.Data.Validators.IsPhone(txtPhone.Text)) { ShowError("Phone: " + OnlinePizza.Data.Validators.PhoneRuleText); return; }
        if (!OnlinePizza.Data.Validators.IsStrongPassword(txtPassword.Text)) { ShowError("Password: " + OnlinePizza.Data.Validators.PasswordRuleText); return; }
        if (txtPassword.Text != txtConfirm.Text) { ShowError("Passwords do not match."); return; }

        var repo = new AccountRepository();
        if (repo.UsernameExists(txtUsername.Text)) { ShowError("This username is already taken."); return; }
        if (repo.EmailExists(txtEmail.Text)) { ShowError("An account with this email already exists."); return; }

        repo.RegisterCustomer(new Customer
        {
            FullName = txtFullName.Text,
            Username = txtUsername.Text,
            Email = txtEmail.Text,
            Phone = txtPhone.Text,
            Address = txtAddress.Text
        }, txtPassword.Text);

        AppSession.Flash = "Registration successful. Please log in with your new account.";
        Response.Redirect("~/Login.aspx");
    }

    private void ShowError(string message)
    {
        lblError.Text = Server.HtmlEncode(message);
        lblError.Visible = true;
    }
}

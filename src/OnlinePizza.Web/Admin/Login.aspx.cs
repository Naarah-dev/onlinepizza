using System;
using OnlinePizza.Data;

/// <summary>Separate admin login (US-13).</summary>
public partial class Admin_LoginPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack && AppSession.IsAdmin) Response.Redirect("~/Admin/Default.aspx");
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        var admin = new AccountRepository().AuthenticateAdmin(txtUsername.Text, txtPassword.Text);
        if (admin == null)
        {
            lblError.Text = "Invalid username or password.";
            lblError.Visible = true;
            return;
        }
        AppSession.SignInAdmin(admin);
        Response.Redirect(Ui.SafeReturnUrl(Request.QueryString["returnUrl"], "~/Admin/Default.aspx"));
    }
}

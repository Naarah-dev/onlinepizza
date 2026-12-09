using System;
using OnlinePizza.Data;

/// <summary>Customer login (US-02). The error message does not reveal which field was wrong.</summary>
public partial class LoginPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack && AppSession.IsCustomer) Response.Redirect("~/Default.aspx");
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        var customer = new AccountRepository().AuthenticateCustomer(txtUsername.Text, txtPassword.Text);
        if (customer == null)
        {
            lblError.Text = "Invalid username or password.";
            lblError.Visible = true;
            return;
        }
        AppSession.SignInCustomer(customer);
        Response.Redirect(Ui.SafeReturnUrl(Request.QueryString["returnUrl"], "~/Default.aspx"));
    }
}

using System;

/// <summary>Ends the customer session (US-02) or the admin session (?who=admin).</summary>
public partial class Logout : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["who"] == "admin")
        {
            AppSession.SignOutAdmin();
            Response.Redirect("~/Admin/Login.aspx");
        }
        else
        {
            AppSession.SignOutCustomer();
            Response.Redirect("~/Default.aspx");
        }
    }
}

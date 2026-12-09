using System;
using System.Web;
using System.Web.UI;

/// <summary>Base page for customer-only pages: redirects to login when no customer is signed in (US-02).</summary>
public class CustomerPage : Page
{
    protected override void OnInit(EventArgs e)
    {
        if (!AppSession.IsCustomer)
            Response.Redirect("~/Login.aspx?returnUrl=" + HttpUtility.UrlEncode(Request.RawUrl), true);
        base.OnInit(e);
    }

    protected int CustomerId { get { return AppSession.CustomerId.Value; } }
}

/// <summary>Base page for the admin area: only a signed-in administrator may open it (US-13).</summary>
public class AdminPage : Page
{
    protected override void OnInit(EventArgs e)
    {
        if (!AppSession.IsAdmin)
            Response.Redirect("~/Admin/Login.aspx?returnUrl=" + HttpUtility.UrlEncode(Request.RawUrl), true);
        base.OnInit(e);
    }
}

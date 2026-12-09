using System;
using System.Web;

public partial class SiteMaster : System.Web.UI.MasterPage
{
    protected void Page_PreRender(object sender, EventArgs e)
    {
        phAnon.Visible = !AppSession.IsCustomer && !AppSession.IsAdmin;
        phCustomer.Visible = AppSession.IsCustomer;
        phAdmin.Visible = AppSession.IsAdmin;
        litCartCount.Text = AppSession.CartCount.ToString();
        litCustomerName.Text = HttpUtility.HtmlEncode(AppSession.CustomerName ?? "");
        litAdminName.Text = HttpUtility.HtmlEncode(AppSession.AdminName ?? "");

        var flash = AppSession.TakeFlash();
        pnlFlash.Visible = !string.IsNullOrEmpty(flash);
        litFlash.Text = HttpUtility.HtmlEncode(flash ?? "");
    }
}

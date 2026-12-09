using System;
using OnlinePizza.Data;

/// <summary>Homepage (US-03): after login the customer sees all pizzas with images.</summary>
public partial class _Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var loggedIn = AppSession.IsCustomer;
        pnlGuest.Visible = !loggedIn;
        pnlHome.Visible = loggedIn;
        if (loggedIn && !IsPostBack)
        {
            litName.Text = Server.HtmlEncode(AppSession.CustomerName);
            rptPizzas.DataSource = new CatalogRepository().GetActivePizzas();
            rptPizzas.DataBind();
        }
    }
}

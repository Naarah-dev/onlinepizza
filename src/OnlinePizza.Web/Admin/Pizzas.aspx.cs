using System;
using System.Web.UI.WebControls;
using OnlinePizza.Data;

/// <summary>Admin view/delete pizzas (US-15).</summary>
public partial class Admin_Pizzas : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) Bind();
    }

    protected void rptPizzas_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int id;
        if (e.CommandName != "DeletePizza" || !int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;
        var deleted = new CatalogRepository().DeleteOrDeactivatePizza(id);
        lblMessage.Text = deleted
            ? "Pizza deleted."
            : "This pizza appears in past orders, so it was deactivated instead of deleted (order history is kept).";
        lblMessage.Visible = true;
        Bind();
    }

    private void Bind()
    {
        rptPizzas.DataSource = new CatalogRepository().GetAllPizzas();
        rptPizzas.DataBind();
    }
}

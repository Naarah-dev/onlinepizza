using System;
using System.Web.UI.WebControls;
using OnlinePizza.Data;

/// <summary>Menu by veg/non-veg category with ingredients and prices (US-04).</summary>
public partial class MenuPage : CustomerPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;
        var repo = new CatalogRepository();
        ddlCategory.Items.Add(new ListItem("All categories", "0"));
        foreach (var c in repo.GetCategories())
            ddlCategory.Items.Add(new ListItem(c.Name, c.CategoryId.ToString()));
        var cat = Request.QueryString["cat"];
        if (cat != null && ddlCategory.Items.FindByValue(cat) != null) ddlCategory.SelectedValue = cat;

        rptToppings.DataSource = repo.GetAllToppings();
        rptToppings.DataBind();
        BindPizzas();
    }

    protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindPizzas();
    }

    private void BindPizzas()
    {
        int categoryId;
        int.TryParse(ddlCategory.SelectedValue, out categoryId);
        var pizzas = new CatalogRepository().GetActivePizzas(categoryId);
        rptPizzas.DataSource = pizzas;
        rptPizzas.DataBind();
        lblEmpty.Visible = pizzas.Count == 0;
    }
}

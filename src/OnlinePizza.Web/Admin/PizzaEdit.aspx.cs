using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.UI.WebControls;
using OnlinePizza.Data;

/// <summary>Admin add pizza in veg/non-veg category with image and toppings (US-14) and edit pizza (US-15).</summary>
public partial class Admin_PizzaEdit : AdminPage
{
    private int PizzaId
    {
        get
        {
            int id;
            return int.TryParse(Request.QueryString["id"], out id) ? id : 0;
        }
    }

    private string CurrentImage
    {
        get { return ViewState["Image"] as string; }
        set { ViewState["Image"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        litHeading.Text = PizzaId > 0 ? "Edit pizza" : "Add pizza";
        if (IsPostBack) return;

        var repo = new CatalogRepository();
        ddlCategory.Items.Add(new ListItem("-- choose --", ""));
        foreach (var c in repo.GetCategories()) ddlCategory.Items.Add(new ListItem(c.Name, c.CategoryId.ToString()));
        foreach (var t in repo.GetAllToppings(false))
            cblToppings.Items.Add(new ListItem(t.Name + " (+" + Ui.Money(t.Price) + ")", t.ToppingId.ToString()));

        if (PizzaId > 0)
        {
            var p = repo.GetPizza(PizzaId);
            if (p == null)
            {
                pnlForm.Visible = false;
                pnlNotFound.Visible = true;
                return;
            }
            txtName.Text = p.Name;
            ddlCategory.SelectedValue = p.CategoryId.ToString();
            txtIngredients.Text = p.Ingredients;
            txtDescription.Text = p.Description;
            txtPrice.Text = p.Price.ToString("0", CultureInfo.InvariantCulture);
            chkActive.Checked = p.IsActive;
            CurrentImage = p.ImagePath;
            var selected = repo.GetToppingIds(PizzaId);
            foreach (ListItem li in cblToppings.Items) li.Selected = selected.Contains(int.Parse(li.Value));
        }
        else
        {
            chkActive.Checked = true;
        }
        imgCurrent.ImageUrl = Ui.Img(CurrentImage);
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;

        int price, categoryId;
        if (!WebRules.TryParsePrice(txtPrice.Text, out price))
        { ShowError("Price must be a whole number between 1,000 and 10,000,000 VND."); return; }
        if (!int.TryParse(ddlCategory.SelectedValue, out categoryId)) { ShowError("Choose a category."); return; }

        var imagePath = CurrentImage;
        if (fuImage.HasFile)
        {
            var imageError = WebRules.CheckImage(fuImage.FileName, fuImage.PostedFile.ContentLength, fuImage.PostedFile.ContentType);
            if (imageError != null) { ShowError(imageError); return; }
            var ext = Path.GetExtension(fuImage.FileName).ToLowerInvariant();
            var folder = Server.MapPath("~/Images/uploads/");
            Directory.CreateDirectory(folder);
            var fileName = Guid.NewGuid().ToString("N") + ext;
            fuImage.SaveAs(Path.Combine(folder, fileName));
            imagePath = "~/Images/uploads/" + fileName;
        }

        var toppingIds = new List<int>();
        foreach (ListItem li in cblToppings.Items)
            if (li.Selected) toppingIds.Add(int.Parse(li.Value));

        var pizza = new Pizza
        {
            PizzaId = PizzaId,
            CategoryId = categoryId,
            Name = txtName.Text.Trim(),
            Ingredients = txtIngredients.Text.Trim(),
            Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim(),
            Price = price,
            ImagePath = imagePath,
            IsActive = chkActive.Checked
        };

        var repo = new CatalogRepository();
        if (PizzaId > 0) repo.UpdatePizza(pizza, toppingIds);
        else repo.InsertPizza(pizza, toppingIds);

        AppSession.Flash = "Pizza \"" + pizza.Name + "\" saved.";
        Response.Redirect("~/Admin/Pizzas.aspx");
    }

    private void ShowError(string message)
    {
        lblError.Text = Server.HtmlEncode(message);
        lblError.Visible = true;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using OnlinePizza.Data;

/// <summary>Pizza details (US-05), extra toppings and quantity with live price (US-06), Add to Cart (US-07) and Buy Now (US-08).</summary>
public partial class PizzaDetail : CustomerPage
{
    private Pizza _pizza;
    private List<Topping> _toppings = new List<Topping>();

    protected void Page_Load(object sender, EventArgs e)
    {
        int id;
        var repo = new CatalogRepository();
        if (int.TryParse(Request.QueryString["id"], out id)) _pizza = repo.GetPizza(id);
        if (_pizza == null || !_pizza.IsActive)
        {
            pnlNotFound.Visible = true;
            pnlPizza.Visible = false;
            _pizza = null;
            return;
        }

        _toppings = repo.GetToppingsForPizza(_pizza.PizzaId);
        Title = _pizza.Name;

        if (!IsPostBack)
        {
            imgPizza.ImageUrl = Ui.Img(_pizza.ImagePath);
            imgPizza.AlternateText = _pizza.Name;
            litName.Text = Server.HtmlEncode(_pizza.Name);
            lblCategory.Text = Server.HtmlEncode(_pizza.CategoryName);
            lblCategory.CssClass = Ui.CategoryCss(_pizza.CategoryName);
            litDescription.Text = Server.HtmlEncode(_pizza.Description ?? "");
            litIngredients.Text = Server.HtmlEncode(_pizza.Ingredients);
            litBasePrice.Text = Ui.Money(_pizza.Price);
            foreach (var t in _toppings)
                cblToppings.Items.Add(new ListItem(t.Name + " (+" + Ui.Money(t.Price) + ")", t.ToppingId.ToString()));
            lblNoToppings.Visible = _toppings.Count == 0;
            txtQty.Text = "1";
        }
        UpdateTotals();
    }

    protected void Options_Changed(object sender, EventArgs e)
    {
        pnlAdded.Visible = false;
        UpdateTotals();
    }

    protected void btnAddToCart_Click(object sender, EventArgs e)
    {
        if (_pizza == null || !Page.IsValid) return;
        var item = BuildItem();
        if (item == null) { ShowError("Quantity must be between 1 and 20."); return; }
        var notCapped = AppSession.AddToCart(item);
        litAdded.Text = notCapped
            ? Server.HtmlEncode(item.Quantity + " × " + item.PizzaName + " added to your cart.")
            : "This pizza is already in your cart; the quantity was limited to 20.";
        pnlAdded.Visible = true;
    }

    protected void btnBuyNow_Click(object sender, EventArgs e)
    {
        if (_pizza == null || !Page.IsValid) return;
        var item = BuildItem();
        if (item == null) { ShowError("Quantity must be between 1 and 20."); return; }
        AppSession.BuyNow = item; // the cart is not changed by Buy Now
        Response.Redirect("~/Checkout.aspx?mode=buynow");
    }

    private int ReadQuantity()
    {
        int q;
        return int.TryParse(txtQty.Text, out q) ? q : 0;
    }

    private List<Topping> SelectedToppings()
    {
        var ids = new HashSet<int>();
        foreach (ListItem li in cblToppings.Items)
        {
            int tid;
            if (li.Selected && int.TryParse(li.Value, out tid)) ids.Add(tid);
        }
        return _toppings.Where(t => ids.Contains(t.ToppingId)).ToList();
    }

    private void UpdateTotals()
    {
        var unit = PriceCalculator.UnitPrice(_pizza.Price, SelectedToppings().Select(t => t.Price));
        var qty = ReadQuantity();
        litUnit.Text = Ui.Money(unit);
        litTotal.Text = PriceCalculator.IsValidQuantity(qty) ? Ui.Money(unit * qty) : "–";
    }

    private CartItem BuildItem()
    {
        var qty = ReadQuantity();
        if (!PriceCalculator.IsValidQuantity(qty)) return null;
        return new CartItem
        {
            PizzaId = _pizza.PizzaId,
            PizzaName = _pizza.Name,
            ImagePath = _pizza.ImagePath,
            BasePrice = _pizza.Price,
            Quantity = qty,
            Toppings = SelectedToppings()
        };
    }

    private void ShowError(string message)
    {
        lblError.Text = Server.HtmlEncode(message);
        lblError.Visible = true;
    }
}

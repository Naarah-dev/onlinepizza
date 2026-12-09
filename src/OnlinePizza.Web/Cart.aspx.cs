using System;
using System.Linq;
using System.Web.UI.WebControls;
using OnlinePizza.Data;

/// <summary>Cart with update quantity, remove and subtotal (US-07).</summary>
public partial class CartPage : CustomerPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) BindCart();
    }

    protected void rptCart_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        var cart = AppSession.Cart;
        int index;
        if (!int.TryParse(Convert.ToString(e.CommandArgument), out index) || index < 0 || index >= cart.Count) { BindCart(); return; }

        if (e.CommandName == "RemoveLine")
        {
            cart.RemoveAt(index);
        }
        else if (e.CommandName == "UpdateQty")
        {
            var box = (TextBox)e.Item.FindControl("txtQty");
            int qty;
            if (box != null && int.TryParse(box.Text, out qty) && PriceCalculator.IsValidQuantity(qty))
                cart[index].Quantity = qty;
            else
            {
                lblError.Text = "Quantity must be a whole number between 1 and 20.";
                lblError.Visible = true;
            }
        }
        BindCart();
    }

    protected void btnCheckout_Click(object sender, EventArgs e)
    {
        if (AppSession.Cart.Count == 0) { BindCart(); return; }
        Response.Redirect("~/Checkout.aspx");
    }

    private void BindCart()
    {
        var cart = AppSession.Cart;
        pnlEmpty.Visible = cart.Count == 0;
        pnlCart.Visible = cart.Count > 0;
        rptCart.DataSource = cart;
        rptCart.DataBind();
        var subtotal = cart.Sum(i => i.LineTotal);
        var fee = cart.Count > 0 ? Ui.DeliveryFee : 0m;
        litSubtotal.Text = Ui.Money(subtotal);
        litFee.Text = Ui.Money(fee);
        litTotal.Text = Ui.Money(subtotal + fee);
    }
}

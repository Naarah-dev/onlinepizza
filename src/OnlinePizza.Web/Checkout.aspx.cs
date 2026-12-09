using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using OnlinePizza.Data;

/// <summary>Checkout with delivery details (US-09), payment method COD / simulated online (US-10) and order placement (US-11).</summary>
public partial class Checkout : CustomerPage
{
    private List<CartItem> _items;

    private bool IsBuyNow
    {
        get { return Request.QueryString["mode"] == "buynow" && AppSession.BuyNow != null; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        _items = IsBuyNow ? new List<CartItem> { AppSession.BuyNow } : AppSession.Cart;
        if (_items.Count == 0)
        {
            Response.Redirect("~/Cart.aspx");
            return;
        }

        lblMode.Text = IsBuyNow ? "Buy now: only this pizza is ordered; your cart stays unchanged." : "Ordering everything in your cart.";

        if (!IsPostBack)
        {
            var customer = new AccountRepository().GetCustomer(CustomerId);
            if (customer != null)
            {
                txtName.Text = customer.FullName;
                txtPhone.Text = customer.Phone;
                txtAddress.Text = customer.Address;
            }
            foreach (var m in PaymentMethods.All)
                rblPayment.Items.Add(new ListItem(PaymentMethods.Display(m), m));
            rblPayment.SelectedValue = PaymentMethods.Cod;
        }
        BindSummary();
    }

    protected void btnPlaceOrder_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        if (!OnlinePizza.Data.Validators.IsPhone(txtPhone.Text)) { ShowError("Phone: " + OnlinePizza.Data.Validators.PhoneRuleText); return; }
        if (string.IsNullOrEmpty(rblPayment.SelectedValue)) { ShowError("Please choose a payment method."); return; }

        var delivery = new DeliveryInfo
        {
            RecipientName = txtName.Text,
            Phone = txtPhone.Text,
            Address = txtAddress.Text,
            Note = txtNote.Text.Length > 500 ? txtNote.Text.Substring(0, 500) : txtNote.Text
        };

        int orderId;
        try
        {
            orderId = new OrderRepository().PlaceOrder(CustomerId, delivery, _items, rblPayment.SelectedValue, Ui.DeliveryFee);
        }
        catch (OrderException ex)
        {
            ShowError(ex.Message);
            return;
        }

        if (IsBuyNow) AppSession.BuyNow = null;
        else AppSession.Cart.Clear();
        Response.Redirect("~/OrderConfirmation.aspx?id=" + orderId);
    }

    private void BindSummary()
    {
        rptSummary.DataSource = _items;
        rptSummary.DataBind();
        var subtotal = _items.Sum(i => i.LineTotal);
        litSubtotal.Text = Ui.Money(subtotal);
        litFee.Text = Ui.Money(Ui.DeliveryFee);
        litTotal.Text = Ui.Money(subtotal + Ui.DeliveryFee);
    }

    private void ShowError(string message)
    {
        lblError.Text = Server.HtmlEncode(message);
        lblError.Visible = true;
    }
}

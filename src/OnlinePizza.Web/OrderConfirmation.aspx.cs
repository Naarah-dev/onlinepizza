using System;
using OnlinePizza.Data;

/// <summary>Confirmation page showing the unique Order ID (US-11).</summary>
public partial class OrderConfirmation : CustomerPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        int id;
        Order order = null;
        var repo = new OrderRepository();
        if (int.TryParse(Request.QueryString["id"], out id)) order = repo.GetOrderForCustomer(id, CustomerId);
        if (order == null)
        {
            pnlNotFound.Visible = true;
            pnlOrder.Visible = false;
            return;
        }
        litCode.Text = order.OrderCode;
        litDate.Text = Ui.DateTimeText(order.CreatedAt);
        lblStatus.Text = Server.HtmlEncode(order.Status);
        lblStatus.CssClass = Ui.StatusCss(order.Status);
        litPayment.Text = Server.HtmlEncode(order.PaymentMethodText + " – " + order.PaymentStatus);
        litDelivery.Text = Server.HtmlEncode(order.RecipientName + ", " + order.Phone) + "<br />" + Server.HtmlEncode(order.Address);
        litSubtotal.Text = Ui.Money(order.Subtotal);
        litFee.Text = Ui.Money(order.DeliveryFee);
        litTotal.Text = Ui.Money(order.Total);
        lnkTrack.NavigateUrl = "~/TrackOrder.aspx?id=" + order.OrderId;
        rptItems.DataSource = repo.GetItems(order.OrderId);
        rptItems.DataBind();
    }
}

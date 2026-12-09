using System;
using System.Collections.Generic;
using OnlinePizza.Data;

/// <summary>Track order status by Order ID (US-12). Customers can only see their own orders.</summary>
public partial class TrackOrder : CustomerPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack && !string.IsNullOrEmpty(Request.QueryString["id"]))
        {
            txtOrderId.Text = Request.QueryString["id"];
            Show(txtOrderId.Text);
        }
    }

    protected void btnTrack_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        Show(txtOrderId.Text);
    }

    private void Show(string input)
    {
        pnlResult.Visible = false;
        lblError.Visible = false;
        int orderId;
        Order order = null;
        var repo = new OrderRepository();
        if (Ui.TryParseOrderId(input, out orderId)) order = repo.GetOrderForCustomer(orderId, CustomerId);
        if (order == null)
        {
            lblError.Text = "No order with this ID was found in your account. Please check the Order ID on your confirmation page.";
            lblError.Visible = true;
            return;
        }

        var cancelled = order.Status == OrderStatus.Cancelled;
        var current = Array.IndexOf(OrderStatus.Flow, order.Status);
        var steps = new List<object>();
        for (var i = 0; i < OrderStatus.Flow.Length; i++)
        {
            var css = cancelled ? "" : (i < current ? "done" : (i == current ? "current" : ""));
            steps.Add(new { Name = OrderStatus.Flow[i], Css = css });
        }
        rptSteps.DataSource = steps;
        rptSteps.DataBind();

        pnlCancelled.Visible = cancelled;
        litCode.Text = order.OrderCode;
        litPlaced.Text = Ui.DateTimeText(order.CreatedAt);
        litUpdated.Text = Ui.DateTimeText(order.UpdatedAt);
        lblStatus.Text = Server.HtmlEncode(order.Status);
        lblStatus.CssClass = Ui.StatusCss(order.Status);
        litPayment.Text = Server.HtmlEncode(order.PaymentMethodText + " – " + order.PaymentStatus);
        litTotal.Text = Ui.Money(order.Total);
        rptItems.DataSource = repo.GetItems(order.OrderId);
        rptItems.DataBind();
        pnlResult.Visible = true;
    }
}

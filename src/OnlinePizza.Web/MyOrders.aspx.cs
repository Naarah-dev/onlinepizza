using System;
using OnlinePizza.Data;

/// <summary>Order history of the signed-in customer (supports US-12).</summary>
public partial class MyOrders : CustomerPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var orders = new OrderRepository().GetOrdersForCustomer(CustomerId);
        pnlEmpty.Visible = orders.Count == 0;
        pnlList.Visible = orders.Count > 0;
        rptOrders.DataSource = orders;
        rptOrders.DataBind();
    }
}

using System;
using OnlinePizza.Data;

/// <summary>Admin dashboard with today's key figures.</summary>
public partial class Admin_Dashboard : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var s = new OrderRepository().GetDashboard();
        litToday.Text = DateTime.Today.ToString("dd/MM/yyyy");
        litOrdersToday.Text = s.OrdersToday.ToString();
        litRevenueToday.Text = Ui.Money(s.RevenueToday);
        litPending.Text = s.PendingOrders.ToString();
        litPizzas.Text = s.ActivePizzas.ToString();
        litCustomers.Text = s.Customers.ToString();
        litFeedback.Text = s.FeedbackCount.ToString();
    }
}

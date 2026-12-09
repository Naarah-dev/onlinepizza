using System;
using System.Globalization;
using OnlinePizza.Data;

/// <summary>Sales between any two selected dates with invalid-range handling (US-17).</summary>
public partial class Admin_SalesReport : AdminPage
{
    private const string DateFormat = "yyyy-MM-dd";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;
        var today = DateTime.Today;
        txtFrom.Text = new DateTime(today.Year, today.Month, 1).ToString(DateFormat, CultureInfo.InvariantCulture);
        txtTo.Text = today.ToString(DateFormat, CultureInfo.InvariantCulture);
        Run();
    }

    protected void btnRun_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        Run();
    }

    private void Run()
    {
        pnlReport.Visible = false;
        lblError.Visible = false;
        DateTime from, to;
        if (!DateTime.TryParseExact(txtFrom.Text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out from) ||
            !DateTime.TryParseExact(txtTo.Text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out to))
        {
            ShowError("Please choose valid dates.");
            return;
        }
        if (from > to)
        {
            ShowError("'From' date must be on or before 'To' date.");
            return;
        }

        var report = new OrderRepository().GetSales(from, to);
        litOrders.Text = report.OrderCount.ToString();
        litPizzas.Text = report.PizzaCount.ToString();
        litRevenue.Text = Ui.Money(report.Revenue);
        litAverage.Text = Ui.Money(report.AverageOrderValue);
        lblNoSales.Visible = report.OrderCount == 0;
        rptOrders.DataSource = report.Orders;
        rptOrders.DataBind();
        pnlReport.Visible = true;
    }

    private void ShowError(string message)
    {
        lblError.Text = Server.HtmlEncode(message);
        lblError.Visible = true;
    }
}

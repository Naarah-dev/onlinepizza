using System;
using System.Web.UI.WebControls;
using OnlinePizza.Data;

/// <summary>Admin view of all orders with status filter (US-16).</summary>
public partial class Admin_Orders : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;
        ddlStatus.Items.Add(new ListItem("All statuses", ""));
        foreach (var s in OrderStatus.All) ddlStatus.Items.Add(new ListItem(s, s));
        var q = Request.QueryString["status"];
        if (q != null && ddlStatus.Items.FindByValue(q) != null) ddlStatus.SelectedValue = q;
        Bind();
    }

    protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        Bind();
    }

    private void Bind()
    {
        var orders = new OrderRepository().GetAllOrders(ddlStatus.SelectedValue);
        rptOrders.DataSource = orders;
        rptOrders.DataBind();
        litCount.Text = orders.Count + " order(s)";
    }
}

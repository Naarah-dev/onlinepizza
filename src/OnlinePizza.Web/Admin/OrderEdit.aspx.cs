using System;
using System.Web.UI.WebControls;
using OnlinePizza.Data;

/// <summary>Admin updates order status and delivery details (US-16); changes are visible on Track Order.</summary>
public partial class Admin_OrderEdit : AdminPage
{
    private int OrderId
    {
        get
        {
            int id;
            return int.TryParse(Request.QueryString["id"], out id) ? id : 0;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        var repo = new OrderRepository();
        var order = OrderId > 0 ? repo.GetOrder(OrderId) : null;
        if (order == null)
        {
            pnlNotFound.Visible = true;
            pnlOrder.Visible = false;
            return;
        }

        litCode.Text = order.OrderCode;
        litPlaced.Text = Ui.DateTimeText(order.CreatedAt);
        litCustomer.Text = Server.HtmlEncode(order.CustomerName);
        litPayment.Text = Server.HtmlEncode(order.PaymentMethodText + " – " + order.PaymentStatus);
        litSubtotal.Text = Ui.Money(order.Subtotal);
        litFee.Text = Ui.Money(order.DeliveryFee);
        litTotal.Text = Ui.Money(order.Total);
        rptItems.DataSource = repo.GetItems(order.OrderId);
        rptItems.DataBind();

        if (!IsPostBack)
        {
            foreach (var s in OrderStatus.All) if (OrderStatus.CanChange(order.Status, s)) ddlStatus.Items.Add(new ListItem(s, s));
            ddlStatus.SelectedValue = order.Status;
            txtName.Text = order.RecipientName;
            txtPhone.Text = order.Phone;
            txtAddress.Text = order.Address;
            txtNote.Text = order.Note;
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        if (!OnlinePizza.Data.Validators.IsPhone(txtPhone.Text))
        {
            lblError.Text = "Phone must be 10 digits starting with 0.";
            lblError.Visible = true;
            return;
        }
        try
        {
            new OrderRepository().UpdateOrder(OrderId, ddlStatus.SelectedValue, new DeliveryInfo
            {
                RecipientName = txtName.Text,
                Phone = txtPhone.Text,
                Address = txtAddress.Text,
                Note = txtNote.Text.Length > 500 ? txtNote.Text.Substring(0, 500) : txtNote.Text
            });
        }
        catch (OrderException ex)
        {
            lblError.Text = Server.HtmlEncode(ex.Message);
            lblError.Visible = true;
            return;
        }
        AppSession.Flash = "Order " + Order.FormatCode(OrderId) + " updated to \"" + ddlStatus.SelectedValue + "\".";
        Response.Redirect("~/Admin/Orders.aspx");
    }
}

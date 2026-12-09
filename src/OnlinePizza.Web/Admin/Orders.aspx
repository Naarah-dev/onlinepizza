<%@ Page Title="Orders" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Orders.aspx.cs" Inherits="Admin_Orders" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Orders</h1>
    <div class="filter-bar">
        <div class="form-row">
            <label for="<%= ddlStatus.ClientID %>">Status</label>
            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="input" AutoPostBack="true" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" />
        </div>
        <span class="muted"><asp:Literal ID="litCount" runat="server" /></span>
    </div>
    <table class="table">
        <tr><th>Order ID</th><th>Placed</th><th>Customer</th><th>Phone</th><th class="num">Pizzas</th><th class="num">Total</th><th>Payment</th><th>Status</th><th></th></tr>
        <asp:Repeater ID="rptOrders" runat="server">
            <ItemTemplate>
                <tr>
                    <td><strong><%# Eval("OrderCode") %></strong></td>
                    <td><%# Ui.DateTimeText(Eval("CreatedAt")) %></td>
                    <td><%#: Eval("RecipientName") %></td>
                    <td><%#: Eval("Phone") %></td>
                    <td class="num"><%# Eval("ItemCount") %></td>
                    <td class="num"><%# Ui.Money(Eval("Total")) %></td>
                    <td><%#: Eval("PaymentMethodText") %><br /><span class="small muted"><%#: Eval("PaymentStatus") %></span></td>
                    <td><span class='<%# Ui.StatusCss(Eval("Status")) %>'><%#: Eval("Status") %></span></td>
                    <td><a class="btn btn-secondary btn-small" href='<%# "OrderEdit.aspx?id=" + Eval("OrderId") %>'>Manage</a></td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </table>
</asp:Content>

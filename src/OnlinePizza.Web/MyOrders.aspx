<%@ Page Title="My orders" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="MyOrders.aspx.cs" Inherits="MyOrders" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1>My orders</h1>
    <asp:Panel ID="pnlEmpty" runat="server" CssClass="alert alert-info">You have no orders yet. <a href="Menu.aspx">Order your first pizza</a></asp:Panel>
    <asp:Panel ID="pnlList" runat="server">
        <table class="table">
            <tr><th>Order ID</th><th>Placed</th><th class="num">Pizzas</th><th class="num">Total</th><th>Payment</th><th>Status</th><th></th></tr>
            <asp:Repeater ID="rptOrders" runat="server">
                <ItemTemplate>
                    <tr>
                        <td><strong><%# Eval("OrderCode") %></strong></td>
                        <td><%# Ui.DateTimeText(Eval("CreatedAt")) %></td>
                        <td class="num"><%# Eval("ItemCount") %></td>
                        <td class="num"><%# Ui.Money(Eval("Total")) %></td>
                        <td><%#: Eval("PaymentMethodText") %></td>
                        <td><span class='<%# Ui.StatusCss(Eval("Status")) %>'><%#: Eval("Status") %></span></td>
                        <td><a href='<%# "TrackOrder.aspx?id=" + Eval("OrderId") %>'>Track</a></td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
    </asp:Panel>
</asp:Content>

<%@ Page Title="Order confirmed" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="OrderConfirmation.aspx.cs" Inherits="OrderConfirmation" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="pnlNotFound" runat="server" CssClass="alert alert-error" Visible="false">Order not found. <a href="MyOrders.aspx">See your orders</a></asp:Panel>
    <asp:Panel ID="pnlOrder" runat="server">
        <div class="alert alert-success">
            <strong>Thank you! Your order has been placed.</strong><br />
            Your Order ID is <strong style="font-size:20px"><asp:Literal ID="litCode" runat="server" /></strong> – keep it to track your pizza.
        </div>
        <div class="two-col">
            <div class="panel">
                <h2 style="margin-top:0">Items</h2>
                <table class="table">
                    <tr><th>Pizza</th><th class="num">Qty</th><th class="num">Line total</th></tr>
                    <asp:Repeater ID="rptItems" runat="server">
                        <ItemTemplate>
                            <tr><td><%#: Eval("PizzaName") %><br /><span class="small muted"><%#: Eval("ToppingsText") %></span></td><td class="num"><%# Eval("Quantity") %></td><td class="num"><%# Ui.Money(Eval("LineTotal")) %></td></tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </table>
            </div>
            <div class="panel">
                <h2 style="margin-top:0">Summary</h2>
                <div class="summary-line"><span>Placed at</span><span><asp:Literal ID="litDate" runat="server" /></span></div>
                <div class="summary-line"><span>Status</span><asp:Label ID="lblStatus" runat="server" /></div>
                <div class="summary-line"><span>Payment</span><span><asp:Literal ID="litPayment" runat="server" /></span></div>
                <div class="summary-line"><span>Deliver to</span><span style="text-align:right"><asp:Literal ID="litDelivery" runat="server" /></span></div>
                <div class="summary-line"><span>Subtotal</span><span><asp:Literal ID="litSubtotal" runat="server" /></span></div>
                <div class="summary-line"><span>Delivery fee</span><span><asp:Literal ID="litFee" runat="server" /></span></div>
                <div class="summary-line total"><span>Total</span><span><asp:Literal ID="litTotal" runat="server" /></span></div>
                <div class="actions">
                    <asp:HyperLink ID="lnkTrack" runat="server" CssClass="btn">Track this order</asp:HyperLink>
                    <a href="Menu.aspx">Order more</a>
                </div>
            </div>
        </div>
    </asp:Panel>
</asp:Content>

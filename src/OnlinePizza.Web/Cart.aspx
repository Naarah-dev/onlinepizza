<%@ Page Title="Cart" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Cart.aspx.cs" Inherits="CartPage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Your cart</h1>
    <asp:Label ID="lblError" runat="server" CssClass="alert alert-error" Visible="false" style="display:block" />
    <asp:Panel ID="pnlEmpty" runat="server" CssClass="alert alert-info">
        Your cart is empty. <a href="Menu.aspx">Browse the menu</a>
    </asp:Panel>
    <asp:Panel ID="pnlCart" runat="server">
        <table class="table">
            <tr><th></th><th>Pizza</th><th class="num">Price each</th><th>Quantity</th><th class="num">Line total</th><th></th></tr>
            <asp:Repeater ID="rptCart" runat="server" OnItemCommand="rptCart_ItemCommand">
                <ItemTemplate>
                    <tr>
                        <td><img class="thumb" src='<%# ResolveUrl(Ui.Img(Eval("ImagePath"))) %>' alt="" /></td>
                        <td><strong><%#: Eval("PizzaName") %></strong><br /><span class="small muted"><%#: Eval("ToppingsText") %></span></td>
                        <td class="num"><%# Ui.Money(Eval("UnitPrice")) %></td>
                        <td>
                            <asp:TextBox ID="txtQty" runat="server" Text='<%# Eval("Quantity") %>' TextMode="Number" CssClass="inline-input" />
                            <asp:LinkButton runat="server" CommandName="UpdateQty" CommandArgument='<%# Container.ItemIndex %>' CausesValidation="false" CssClass="btn btn-secondary btn-small">Update</asp:LinkButton>
                        </td>
                        <td class="num"><%# Ui.Money(Eval("LineTotal")) %></td>
                        <td><asp:LinkButton runat="server" CommandName="RemoveLine" CommandArgument='<%# Container.ItemIndex %>' CausesValidation="false" CssClass="btn btn-small">Remove</asp:LinkButton></td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
        <div class="panel" style="max-width:380px; margin-left:auto; margin-top:16px">
            <div class="summary-line"><span>Subtotal</span><span><asp:Literal ID="litSubtotal" runat="server" /></span></div>
            <div class="summary-line"><span>Delivery fee</span><span><asp:Literal ID="litFee" runat="server" /></span></div>
            <div class="summary-line total"><span>Total</span><span><asp:Literal ID="litTotal" runat="server" /></span></div>
            <div class="actions">
                <asp:Button ID="btnCheckout" runat="server" Text="Checkout" CssClass="btn" OnClick="btnCheckout_Click" CausesValidation="false" />
                <a href="Menu.aspx">Continue shopping</a>
            </div>
        </div>
    </asp:Panel>
</asp:Content>

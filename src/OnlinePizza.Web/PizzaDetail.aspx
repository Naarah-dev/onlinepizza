<%@ Page Title="Pizza" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="PizzaDetail.aspx.cs" Inherits="PizzaDetail" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="pnlNotFound" runat="server" CssClass="alert alert-error" Visible="false">
        This pizza is not available. <a href="Menu.aspx">Back to the menu</a>
    </asp:Panel>

    <asp:Panel ID="pnlPizza" runat="server" CssClass="detail">
        <div>
            <asp:Image ID="imgPizza" runat="server" CssClass="big" />
        </div>
        <div class="panel">
            <h1><asp:Literal ID="litName" runat="server" /></h1>
            <asp:Label ID="lblCategory" runat="server" />
            <p><asp:Literal ID="litDescription" runat="server" /></p>
            <p class="small"><strong>Ingredients:</strong> <asp:Literal ID="litIngredients" runat="server" /></p>
            <p class="price">Base price: <asp:Literal ID="litBasePrice" runat="server" /></p>

            <h3 style="margin-top:18px">Extra toppings</h3>
            <asp:CheckBoxList ID="cblToppings" runat="server" RepeatLayout="UnorderedList" CssClass="topping-list"
                AutoPostBack="true" OnSelectedIndexChanged="Options_Changed" />
            <asp:Label ID="lblNoToppings" runat="server" CssClass="muted small" Visible="false" Text="No extra toppings for this pizza." />

            <div class="form-row" style="margin-top:14px; max-width:160px">
                <label for="<%= txtQty.ClientID %>">Quantity (1–20)</label>
                <asp:TextBox ID="txtQty" runat="server" TextMode="Number" CssClass="input" AutoPostBack="true" OnTextChanged="Options_Changed" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtQty" ErrorMessage="Enter a quantity." CssClass="field-error" Display="Dynamic" ValidationGroup="order" />
                <asp:RangeValidator runat="server" ControlToValidate="txtQty" Type="Integer" MinimumValue="1" MaximumValue="20" ErrorMessage="Quantity must be 1–20." CssClass="field-error" Display="Dynamic" ValidationGroup="order" />
            </div>

            <div class="totals">
                <div>Price per pizza (with toppings): <strong><asp:Literal ID="litUnit" runat="server" /></strong></div>
                <div>Total: <span class="big"><asp:Literal ID="litTotal" runat="server" /></span></div>
            </div>
            <div class="actions">
                <asp:Button ID="btnAddToCart" runat="server" Text="Add to cart" CssClass="btn" OnClick="btnAddToCart_Click" ValidationGroup="order" />
                <asp:Button ID="btnBuyNow" runat="server" Text="Buy now" CssClass="btn btn-secondary" OnClick="btnBuyNow_Click" ValidationGroup="order" />
                <a href="Menu.aspx" class="muted">Back to menu</a>
            </div>
            <asp:Panel ID="pnlAdded" runat="server" CssClass="alert alert-success" Visible="false" style="margin-top:14px">
                <asp:Literal ID="litAdded" runat="server" /> <a href="Cart.aspx">View cart</a> &middot; <a href="Menu.aspx">Continue shopping</a>
            </asp:Panel>
            <asp:Label ID="lblError" runat="server" CssClass="alert alert-error" Visible="false" style="display:block; margin-top:14px" />
        </div>
    </asp:Panel>
</asp:Content>

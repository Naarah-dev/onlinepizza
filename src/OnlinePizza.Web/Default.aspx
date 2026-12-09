<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="pnlGuest" runat="server" CssClass="hero">
        <h1>Hot pizza, ordered online.</h1>
        <p>Browse our veg and non-veg pizzas, add extra toppings, pay cash on delivery and track your order with your Order ID.</p>
        <div class="actions">
            <asp:HyperLink ID="lnkLogin" runat="server" NavigateUrl="~/Login.aspx" CssClass="btn">Log in to order</asp:HyperLink>
            <asp:HyperLink ID="lnkRegister" runat="server" NavigateUrl="~/Register.aspx" CssClass="btn btn-secondary">Create an account</asp:HyperLink>
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlHome" runat="server">
        <h1>Welcome, <asp:Literal ID="litName" runat="server" />!</h1>
        <p class="muted">Pick a pizza to see its details, choose extra toppings and quantity, then add it to your cart or buy it now.</p>
        <div class="grid">
            <asp:Repeater ID="rptPizzas" runat="server">
                <ItemTemplate>
                    <div class="card">
                        <a href='<%# "PizzaDetail.aspx?id=" + Eval("PizzaId") %>'>
                            <img src='<%# ResolveUrl(Ui.Img(Eval("ImagePath"))) %>' alt='<%#: Eval("Name") %>' />
                        </a>
                        <div class="card-body">
                            <h3><%#: Eval("Name") %></h3>
                            <div><span class='<%# Ui.CategoryCss(Eval("CategoryName")) %>'><%#: Eval("CategoryName") %></span></div>
                            <p class="price"><%# Ui.Money(Eval("Price")) %></p>
                            <a class="btn" href='<%# "PizzaDetail.aspx?id=" + Eval("PizzaId") %>'>View &amp; order</a>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </asp:Panel>
</asp:Content>

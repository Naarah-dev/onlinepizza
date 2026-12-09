<%@ Page Title="Menu" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Menu.aspx.cs" Inherits="MenuPage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Our menu</h1>
    <p class="muted">Every pizza with its category, ingredients and price. Extra toppings and their prices are listed below.</p>
    <div class="filter-bar">
        <div class="form-row">
            <label for="<%= ddlCategory.ClientID %>">Category</label>
            <asp:DropDownList ID="ddlCategory" runat="server" CssClass="input" AutoPostBack="true" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged" />
        </div>
    </div>
    <asp:Label ID="lblEmpty" runat="server" CssClass="alert alert-info" Visible="false" style="display:block" Text="No pizzas in this category yet." />
    <div class="grid">
        <asp:Repeater ID="rptPizzas" runat="server">
            <ItemTemplate>
                <div class="card">
                    <a href='<%# "PizzaDetail.aspx?id=" + Eval("PizzaId") %>'><img src='<%# ResolveUrl(Ui.Img(Eval("ImagePath"))) %>' alt='<%#: Eval("Name") %>' /></a>
                    <div class="card-body">
                        <h3><%#: Eval("Name") %></h3>
                        <div><span class='<%# Ui.CategoryCss(Eval("CategoryName")) %>'><%#: Eval("CategoryName") %></span></div>
                        <div class="small muted"><strong>Ingredients:</strong> <%#: Eval("Ingredients") %></div>
                        <p class="price"><%# Ui.Money(Eval("Price")) %></p>
                        <a class="btn" href='<%# "PizzaDetail.aspx?id=" + Eval("PizzaId") %>'>Customize &amp; order</a>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <h2>Extra toppings</h2>
    <table class="table" style="max-width:520px">
        <tr><th>Topping</th><th class="num">Price</th></tr>
        <asp:Repeater ID="rptToppings" runat="server">
            <ItemTemplate>
                <tr><td><%#: Eval("Name") %></td><td class="num">+ <%# Ui.Money(Eval("Price")) %></td></tr>
            </ItemTemplate>
        </asp:Repeater>
    </table>
</asp:Content>

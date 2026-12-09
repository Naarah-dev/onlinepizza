<%@ Page Title="Manage pizzas" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Pizzas.aspx.cs" Inherits="Admin_Pizzas" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="actions" style="justify-content:space-between">
        <h1 style="margin:0">Pizzas</h1>
        <a class="btn" href="PizzaEdit.aspx">+ Add pizza</a>
    </div>
    <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-info" Visible="false" style="display:block; margin-top:14px" />
    <table class="table" style="margin-top:14px">
        <tr><th></th><th>Name</th><th>Category</th><th class="num">Price</th><th>Status</th><th></th></tr>
        <asp:Repeater ID="rptPizzas" runat="server" OnItemCommand="rptPizzas_ItemCommand">
            <ItemTemplate>
                <tr>
                    <td><img class="thumb" src='<%# ResolveUrl(Ui.Img(Eval("ImagePath"))) %>' alt="" /></td>
                    <td><strong><%#: Eval("Name") %></strong><br /><span class="small muted"><%#: Eval("Ingredients") %></span></td>
                    <td><span class='<%# Ui.CategoryCss(Eval("CategoryName")) %>'><%#: Eval("CategoryName") %></span></td>
                    <td class="num"><%# Ui.Money(Eval("Price")) %></td>
                    <td><%# (bool)Eval("IsActive") ? "<span class='badge badge-green'>Active</span>" : "<span class='badge badge-grey'>Inactive</span>" %></td>
                    <td style="white-space:nowrap">
                        <a class="btn btn-secondary btn-small" href='<%# "PizzaEdit.aspx?id=" + Eval("PizzaId") %>'>Edit</a>
                        <asp:LinkButton runat="server" CommandName="DeletePizza" CommandArgument='<%# Eval("PizzaId") %>' CssClass="btn btn-small"
                            OnClientClick="return confirm('Delete this pizza? Pizzas that appear in past orders are deactivated instead.');">Delete</asp:LinkButton>
                    </td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </table>
</asp:Content>

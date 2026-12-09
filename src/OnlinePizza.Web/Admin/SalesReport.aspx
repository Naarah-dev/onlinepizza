<%@ Page Title="Sales report" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="SalesReport.aspx.cs" Inherits="Admin_SalesReport" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Sales report</h1>
    <p class="muted">Sales between two selected dates (both included). Cancelled orders are excluded.</p>
    <asp:Panel ID="pnlFilter" runat="server" CssClass="filter-bar" DefaultButton="btnRun">
        <div class="form-row">
            <label for="<%= txtFrom.ClientID %>">From</label>
            <asp:TextBox ID="txtFrom" runat="server" TextMode="Date" CssClass="input" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtFrom" ErrorMessage="Choose a start date." CssClass="field-error" Display="Dynamic" />
        </div>
        <div class="form-row">
            <label for="<%= txtTo.ClientID %>">To</label>
            <asp:TextBox ID="txtTo" runat="server" TextMode="Date" CssClass="input" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTo" ErrorMessage="Choose an end date." CssClass="field-error" Display="Dynamic" />
        </div>
        <asp:Button ID="btnRun" runat="server" Text="Show report" CssClass="btn" OnClick="btnRun_Click" />
    </asp:Panel>
    <asp:Label ID="lblError" runat="server" CssClass="alert alert-error" Visible="false" style="display:block" />

    <asp:Panel ID="pnlReport" runat="server" Visible="false">
        <div class="stats">
            <div class="stat"><div class="value"><asp:Literal ID="litOrders" runat="server" /></div><div class="label">Orders</div></div>
            <div class="stat"><div class="value"><asp:Literal ID="litPizzas" runat="server" /></div><div class="label">Pizzas sold</div></div>
            <div class="stat"><div class="value"><asp:Literal ID="litRevenue" runat="server" /></div><div class="label">Revenue</div></div>
            <div class="stat"><div class="value"><asp:Literal ID="litAverage" runat="server" /></div><div class="label">Average order value</div></div>
        </div>
        <asp:Label ID="lblNoSales" runat="server" CssClass="alert alert-info" Visible="false" style="display:block; margin-top:16px" Text="No sales in this period." />
        <table class="table" style="margin-top:16px">
            <tr><th>Order ID</th><th>Date</th><th>Customer</th><th class="num">Pizzas</th><th>Payment</th><th>Status</th><th class="num">Total</th></tr>
            <asp:Repeater ID="rptOrders" runat="server">
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("OrderCode") %></td>
                        <td><%# Ui.DateTimeText(Eval("CreatedAt")) %></td>
                        <td><%#: Eval("CustomerName") %></td>
                        <td class="num"><%# Eval("ItemCount") %></td>
                        <td><%#: Eval("PaymentMethodText") %></td>
                        <td><span class='<%# Ui.StatusCss(Eval("Status")) %>'><%#: Eval("Status") %></span></td>
                        <td class="num"><%# Ui.Money(Eval("Total")) %></td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
    </asp:Panel>
</asp:Content>

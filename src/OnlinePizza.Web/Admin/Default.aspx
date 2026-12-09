<%@ Page Title="Admin dashboard" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="Admin_Dashboard" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Dashboard</h1>
    <p class="muted">Today: <asp:Literal ID="litToday" runat="server" /></p>
    <div class="stats">
        <div class="stat"><div class="value"><asp:Literal ID="litOrdersToday" runat="server" /></div><div class="label">Orders today</div></div>
        <div class="stat"><div class="value"><asp:Literal ID="litRevenueToday" runat="server" /></div><div class="label">Revenue today (excl. cancelled)</div></div>
        <div class="stat"><div class="value"><asp:Literal ID="litPending" runat="server" /></div><div class="label">Pending orders</div></div>
        <div class="stat"><div class="value"><asp:Literal ID="litPizzas" runat="server" /></div><div class="label">Active pizzas</div></div>
        <div class="stat"><div class="value"><asp:Literal ID="litCustomers" runat="server" /></div><div class="label">Registered customers</div></div>
        <div class="stat"><div class="value"><asp:Literal ID="litFeedback" runat="server" /></div><div class="label">Feedback messages</div></div>
    </div>
    <div class="actions" style="margin-top:22px">
        <a class="btn" href="Orders.aspx?status=Pending">Handle pending orders</a>
        <a class="btn btn-secondary" href="PizzaEdit.aspx">Add a pizza</a>
        <a class="btn btn-secondary" href="SalesReport.aspx">Sales report</a>
        <a class="btn btn-secondary" href="Feedback.aspx">Read feedback</a>
    </div>
</asp:Content>

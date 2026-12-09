<%@ Page Title="Track order" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="TrackOrder.aspx.cs" Inherits="TrackOrder" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Track your order</h1>
    <asp:Panel ID="pnlSearch" runat="server" CssClass="panel form" DefaultButton="btnTrack">
        <div class="form-row">
            <label for="<%= txtOrderId.ClientID %>">Order ID</label>
            <asp:TextBox ID="txtOrderId" runat="server" MaxLength="12" placeholder="e.g. #000005" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtOrderId" ErrorMessage="Enter your Order ID." CssClass="field-error" Display="Dynamic" />
        </div>
        <asp:Button ID="btnTrack" runat="server" Text="Track" CssClass="btn" OnClick="btnTrack_Click" />
    </asp:Panel>
    <asp:Label ID="lblError" runat="server" CssClass="alert alert-error" Visible="false" style="display:block" />

    <asp:Panel ID="pnlResult" runat="server" CssClass="panel" Visible="false">
        <h2 style="margin-top:0">Order <asp:Literal ID="litCode" runat="server" /></h2>
        <p class="muted">Placed <asp:Literal ID="litPlaced" runat="server" /> &middot; last update <asp:Literal ID="litUpdated" runat="server" /></p>
        <asp:Panel ID="pnlCancelled" runat="server" CssClass="alert alert-error" Visible="false">This order was cancelled.</asp:Panel>
        <ul class="steps">
            <asp:Repeater ID="rptSteps" runat="server">
                <ItemTemplate><li class='<%# Eval("Css") %>'><%#: Eval("Name") %></li></ItemTemplate>
            </asp:Repeater>
        </ul>
        <div class="summary-line"><span>Current status</span><asp:Label ID="lblStatus" runat="server" /></div>
        <div class="summary-line"><span>Payment</span><span><asp:Literal ID="litPayment" runat="server" /></span></div>
        <div class="summary-line total"><span>Total</span><span><asp:Literal ID="litTotal" runat="server" /></span></div>
        <h3 style="margin-top:16px">Items</h3>
        <asp:Repeater ID="rptItems" runat="server">
            <ItemTemplate><div class="summary-line"><span><%# Eval("Quantity") %> × <%#: Eval("PizzaName") %> <span class="small muted">(<%#: Eval("ToppingsText") %>)</span></span><span><%# Ui.Money(Eval("LineTotal")) %></span></div></ItemTemplate>
        </asp:Repeater>
    </asp:Panel>
</asp:Content>

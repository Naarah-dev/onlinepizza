<%@ Page Title="Manage order" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="OrderEdit.aspx.cs" Inherits="Admin_OrderEdit" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <p><a href="Orders.aspx">&larr; All orders</a></p>
    <asp:Panel ID="pnlNotFound" runat="server" CssClass="alert alert-error" Visible="false">Order not found.</asp:Panel>
    <asp:Panel ID="pnlOrder" runat="server">
        <h1>Order <asp:Literal ID="litCode" runat="server" /></h1>
        <p class="muted">Placed <asp:Literal ID="litPlaced" runat="server" /> by <asp:Literal ID="litCustomer" runat="server" /> &middot; <asp:Literal ID="litPayment" runat="server" /></p>
        <asp:Label ID="lblError" runat="server" CssClass="alert alert-error" Visible="false" style="display:block" />
        <div class="two-col">
            <div class="panel form" style="max-width:none">
                <h2 style="margin-top:0">Status and delivery details</h2>
                <div class="form-row">
                    <label for="<%= ddlStatus.ClientID %>">Status</label>
                    <asp:DropDownList ID="ddlStatus" runat="server" />
                </div>
                <div class="form-row">
                    <label for="<%= txtName.ClientID %>">Recipient name</label>
                    <asp:TextBox ID="txtName" runat="server" MaxLength="100" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" ErrorMessage="Recipient name is required." CssClass="field-error" Display="Dynamic" />
                </div>
                <div class="form-row">
                    <label for="<%= txtPhone.ClientID %>">Phone</label>
                    <asp:TextBox ID="txtPhone" runat="server" MaxLength="10" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPhone" ErrorMessage="Phone is required." CssClass="field-error" Display="Dynamic" />
                    <asp:RegularExpressionValidator runat="server" ControlToValidate="txtPhone" ValidationExpression="^0\d{9}$" ErrorMessage="Phone must be 10 digits starting with 0." CssClass="field-error" Display="Dynamic" />
                </div>
                <div class="form-row">
                    <label for="<%= txtAddress.ClientID %>">Address</label>
                    <asp:TextBox ID="txtAddress" runat="server" MaxLength="255" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtAddress" ErrorMessage="Address is required." CssClass="field-error" Display="Dynamic" />
                </div>
                <div class="form-row">
                    <label for="<%= txtNote.ClientID %>">Note</label>
                    <asp:TextBox ID="txtNote" runat="server" TextMode="MultiLine" Rows="3" MaxLength="500" />
                </div>
                <asp:Button ID="btnSave" runat="server" Text="Save changes" CssClass="btn" OnClick="btnSave_Click" />
            </div>
            <div class="panel">
                <h2 style="margin-top:0">Items</h2>
                <asp:Repeater ID="rptItems" runat="server">
                    <ItemTemplate>
                        <div class="summary-line"><span><%# Eval("Quantity") %> × <%#: Eval("PizzaName") %><br /><span class="small muted"><%#: Eval("ToppingsText") %> &middot; <%# Ui.Money(Eval("UnitPrice")) %> each</span></span><span><%# Ui.Money(Eval("LineTotal")) %></span></div>
                    </ItemTemplate>
                </asp:Repeater>
                <div class="summary-line"><span>Subtotal</span><span><asp:Literal ID="litSubtotal" runat="server" /></span></div>
                <div class="summary-line"><span>Delivery fee</span><span><asp:Literal ID="litFee" runat="server" /></span></div>
                <div class="summary-line total"><span>Total</span><span><asp:Literal ID="litTotal" runat="server" /></span></div>
            </div>
        </div>
    </asp:Panel>
</asp:Content>

<%@ Page Title="Checkout" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Checkout.aspx.cs" Inherits="Checkout" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Checkout</h1>
    <asp:Label ID="lblMode" runat="server" CssClass="muted" />
    <asp:Label ID="lblError" runat="server" CssClass="alert alert-error" Visible="false" style="display:block; margin-top:12px" />
    <div class="two-col" style="margin-top:14px">
        <div class="panel form" style="max-width:none">
            <h2 style="margin-top:0">Delivery details</h2>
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
                <label for="<%= txtAddress.ClientID %>">Delivery address</label>
                <asp:TextBox ID="txtAddress" runat="server" MaxLength="255" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtAddress" ErrorMessage="Address is required." CssClass="field-error" Display="Dynamic" />
            </div>
            <div class="form-row">
                <label for="<%= txtNote.ClientID %>">Note for the store (optional)</label>
                <asp:TextBox ID="txtNote" runat="server" TextMode="MultiLine" Rows="3" MaxLength="500" />
            </div>
            <h2>Payment method</h2>
            <asp:RadioButtonList ID="rblPayment" runat="server" RepeatLayout="UnorderedList" CssClass="topping-list" />
            <p class="hint">Online methods are simulated for this project: the payment is recorded as “Paid (simulated)” and no real money is charged. Cash on delivery is paid to the driver.</p>
        </div>
        <div>
            <div class="panel">
                <h2 style="margin-top:0">Order summary</h2>
                <asp:Repeater ID="rptSummary" runat="server">
                    <ItemTemplate>
                        <div class="summary-line">
                            <span><%# Eval("Quantity") %> × <%#: Eval("PizzaName") %><br /><span class="small muted"><%#: Eval("ToppingsText") %></span></span>
                            <span><%# Ui.Money(Eval("LineTotal")) %></span>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <div class="summary-line"><span>Subtotal</span><span><asp:Literal ID="litSubtotal" runat="server" /></span></div>
                <div class="summary-line"><span>Delivery fee</span><span><asp:Literal ID="litFee" runat="server" /></span></div>
                <div class="summary-line total"><span>Total</span><span><asp:Literal ID="litTotal" runat="server" /></span></div>
                <div class="actions">
                    <asp:Button ID="btnPlaceOrder" runat="server" Text="Place order" CssClass="btn" OnClick="btnPlaceOrder_Click" />
                    <a href="Cart.aspx">Back to cart</a>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<%@ Page Title="Register" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Register.aspx.cs" Inherits="Register" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="panel form">
        <h1>Create your account</h1>
        <p class="muted">Register once with your basic details, then log in to order.</p>
        <asp:Label ID="lblError" runat="server" CssClass="alert alert-error" Visible="false" style="display:block" />

        <div class="form-row">
            <label for="<%= txtFullName.ClientID %>">Full name</label>
            <asp:TextBox ID="txtFullName" runat="server" MaxLength="100" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtFullName" ErrorMessage="Full name is required." CssClass="field-error" Display="Dynamic" />
        </div>
        <div class="form-row">
            <label for="<%= txtUsername.ClientID %>">Username</label>
            <asp:TextBox ID="txtUsername" runat="server" MaxLength="30" />
            <span class="hint">4–30 letters, numbers or underscore.</span>
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtUsername" ErrorMessage="Username is required." CssClass="field-error" Display="Dynamic" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtUsername" ValidationExpression="^[A-Za-z0-9_]{4,30}$" ErrorMessage="Use 4–30 letters, numbers or underscore." CssClass="field-error" Display="Dynamic" />
        </div>
        <div class="form-row">
            <label for="<%= txtEmail.ClientID %>">Email</label>
            <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" MaxLength="100" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" ErrorMessage="Email is required." CssClass="field-error" Display="Dynamic" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail" ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" ErrorMessage="Enter a valid email address." CssClass="field-error" Display="Dynamic" />
        </div>
        <div class="form-row">
            <label for="<%= txtPhone.ClientID %>">Phone</label>
            <asp:TextBox ID="txtPhone" runat="server" MaxLength="10" />
            <span class="hint">10 digits starting with 0.</span>
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPhone" ErrorMessage="Phone is required." CssClass="field-error" Display="Dynamic" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtPhone" ValidationExpression="^0\d{9}$" ErrorMessage="Phone must be 10 digits starting with 0." CssClass="field-error" Display="Dynamic" />
        </div>
        <div class="form-row">
            <label for="<%= txtAddress.ClientID %>">Delivery address</label>
            <asp:TextBox ID="txtAddress" runat="server" MaxLength="255" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtAddress" ErrorMessage="Address is required." CssClass="field-error" Display="Dynamic" />
        </div>
        <div class="form-row">
            <label for="<%= txtPassword.ClientID %>">Password</label>
            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" MaxLength="100" />
            <span class="hint">At least 8 characters, including letters and numbers.</span>
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" ErrorMessage="Password is required." CssClass="field-error" Display="Dynamic" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtPassword" ValidationExpression="^(?=.*[A-Za-z])(?=.*\d).{8,}$" ErrorMessage="At least 8 characters with letters and numbers." CssClass="field-error" Display="Dynamic" />
        </div>
        <div class="form-row">
            <label for="<%= txtConfirm.ClientID %>">Confirm password</label>
            <asp:TextBox ID="txtConfirm" runat="server" TextMode="Password" MaxLength="100" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtConfirm" ErrorMessage="Please confirm the password." CssClass="field-error" Display="Dynamic" />
            <asp:CompareValidator runat="server" ControlToValidate="txtConfirm" ControlToCompare="txtPassword" ErrorMessage="Passwords do not match." CssClass="field-error" Display="Dynamic" />
        </div>
        <div class="actions">
            <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="btn" OnClick="btnRegister_Click" />
            <span class="muted">Already registered? <a href="Login.aspx">Log in</a></span>
        </div>
    </div>
</asp:Content>

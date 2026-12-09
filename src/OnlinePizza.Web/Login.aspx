<%@ Page Title="Login" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="LoginPage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="panel form">
        <h1>Log in</h1>
        <asp:Label ID="lblError" runat="server" CssClass="alert alert-error" Visible="false" style="display:block" />
        <asp:Panel ID="pnlForm" runat="server" DefaultButton="btnLogin">
            <div class="form-row">
                <label for="<%= txtUsername.ClientID %>">Username</label>
                <asp:TextBox ID="txtUsername" runat="server" MaxLength="30" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtUsername" ErrorMessage="Username is required." CssClass="field-error" Display="Dynamic" />
            </div>
            <div class="form-row">
                <label for="<%= txtPassword.ClientID %>">Password</label>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" MaxLength="100" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" ErrorMessage="Password is required." CssClass="field-error" Display="Dynamic" />
            </div>
            <div class="actions">
                <asp:Button ID="btnLogin" runat="server" Text="Log in" CssClass="btn" OnClick="btnLogin_Click" />
                <span class="muted">New customer? <a href="Register.aspx">Create an account</a></span>
            </div>
        </asp:Panel>
        <p class="hint" style="margin-top:16px">Demo account: customer1 / Customer@123</p>
    </div>
</asp:Content>

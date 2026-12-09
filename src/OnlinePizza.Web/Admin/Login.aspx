<%@ Page Title="Admin login" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Admin_LoginPage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="panel form">
        <h1>Administrator login</h1>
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
            <asp:Button ID="btnLogin" runat="server" Text="Log in" CssClass="btn" OnClick="btnLogin_Click" />
        </asp:Panel>
        <p class="hint" style="margin-top:16px">Demo account: admin / Admin@123 – change it before any real use.</p>
    </div>
</asp:Content>

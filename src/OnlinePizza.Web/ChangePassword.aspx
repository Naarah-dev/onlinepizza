<%@ Page Title="Change password" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="ChangePassword.aspx.cs" Inherits="ChangePasswordPage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="panel form">
        <h1>Change password</h1>
        <asp:Panel ID="pnlDone" runat="server" CssClass="alert alert-success" Visible="false">Your password has been changed.</asp:Panel>
        <asp:Label ID="lblError" runat="server" CssClass="alert alert-error" Visible="false" style="display:block" />
        <div class="form-row">
            <label for="<%= txtCurrent.ClientID %>">Current password</label>
            <asp:TextBox ID="txtCurrent" runat="server" TextMode="Password" MaxLength="100" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCurrent" ErrorMessage="Enter your current password." CssClass="field-error" Display="Dynamic" />
        </div>
        <div class="form-row">
            <label for="<%= txtNew.ClientID %>">New password</label>
            <asp:TextBox ID="txtNew" runat="server" TextMode="Password" MaxLength="100" />
            <span class="hint">At least 8 characters, including letters and numbers.</span>
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNew" ErrorMessage="Enter a new password." CssClass="field-error" Display="Dynamic" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtNew" ValidationExpression="^(?=.*[A-Za-z])(?=.*\d).{8,}$" ErrorMessage="At least 8 characters with letters and numbers." CssClass="field-error" Display="Dynamic" />
        </div>
        <div class="form-row">
            <label for="<%= txtConfirm.ClientID %>">Confirm new password</label>
            <asp:TextBox ID="txtConfirm" runat="server" TextMode="Password" MaxLength="100" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtConfirm" ErrorMessage="Confirm the new password." CssClass="field-error" Display="Dynamic" />
            <asp:CompareValidator runat="server" ControlToValidate="txtConfirm" ControlToCompare="txtNew" ErrorMessage="Passwords do not match." CssClass="field-error" Display="Dynamic" />
        </div>
        <asp:Button ID="btnChange" runat="server" Text="Change password" CssClass="btn" OnClick="btnChange_Click" />
    </div>
</asp:Content>

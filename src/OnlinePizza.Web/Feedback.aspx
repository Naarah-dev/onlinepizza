<%@ Page Title="Feedback" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Feedback.aspx.cs" Inherits="FeedbackPage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="panel form">
        <h1>Send feedback</h1>
        <p class="muted">Tell the store what went well or what we should improve.</p>
        <asp:Panel ID="pnlSent" runat="server" CssClass="alert alert-success" Visible="false">Thank you! Your feedback was sent to the store.</asp:Panel>
        <div class="form-row">
            <label for="<%= txtSubject.ClientID %>">Subject (optional)</label>
            <asp:TextBox ID="txtSubject" runat="server" MaxLength="150" />
        </div>
        <div class="form-row">
            <label for="<%= txtMessage.ClientID %>">Message</label>
            <asp:TextBox ID="txtMessage" runat="server" TextMode="MultiLine" Rows="6" MaxLength="1000" />
            <span class="hint">Maximum 1000 characters.</span>
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtMessage" ErrorMessage="Please write a message." CssClass="field-error" Display="Dynamic" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtMessage" ValidationExpression="^[\s\S]{1,1000}$" ErrorMessage="Message is too long (max 1000 characters)." CssClass="field-error" Display="Dynamic" />
        </div>
        <asp:Button ID="btnSend" runat="server" Text="Send feedback" CssClass="btn" OnClick="btnSend_Click" />
    </div>
</asp:Content>

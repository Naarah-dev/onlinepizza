<%@ Page Title="Customer feedback" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Feedback.aspx.cs" Inherits="Admin_FeedbackPage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Customer feedback</h1>
    <asp:Panel ID="pnlEmpty" runat="server" CssClass="alert alert-info">No feedback yet.</asp:Panel>
    <asp:Repeater ID="rptFeedback" runat="server">
        <ItemTemplate>
            <div class="feedback-item">
                <strong><%#: Eval("Subject") ?? "(no subject)" %></strong>
                <div class="small muted"><%#: Eval("CustomerName") %> &middot; <%# Ui.DateTimeText(Eval("CreatedAt")) %></div>
                <p style="margin:8px 0 0; white-space:pre-wrap"><%#: Eval("Message") %></p>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</asp:Content>

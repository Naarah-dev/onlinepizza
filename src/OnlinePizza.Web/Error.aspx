<%@ Page Title="Something went wrong" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="panel">
        <h1>Sorry, something went wrong.</h1>
        <p class="muted">Please try again. If the problem continues, check that the MySQL server (XAMPP) is running and the connection string in Web.config is correct.</p>
        <a class="btn" href="Default.aspx">Back to home</a>
    </div>
</asp:Content>

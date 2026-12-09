<%@ Page Title="Edit pizza" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="PizzaEdit.aspx.cs" Inherits="Admin_PizzaEdit" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1><asp:Literal ID="litHeading" runat="server" /></h1>
    <asp:Label ID="lblError" runat="server" CssClass="alert alert-error" Visible="false" style="display:block" />
    <asp:Panel ID="pnlNotFound" runat="server" CssClass="alert alert-error" Visible="false">Pizza not found. <a href="Pizzas.aspx">Back to list</a></asp:Panel>
    <asp:Panel ID="pnlForm" runat="server" CssClass="two-col">
        <div class="panel form" style="max-width:none">
            <div class="form-row">
                <label for="<%= txtName.ClientID %>">Name</label>
                <asp:TextBox ID="txtName" runat="server" MaxLength="100" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" ErrorMessage="Name is required." CssClass="field-error" Display="Dynamic" />
            </div>
            <div class="form-row">
                <label for="<%= ddlCategory.ClientID %>">Category</label>
                <asp:DropDownList ID="ddlCategory" runat="server" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlCategory" InitialValue="" ErrorMessage="Choose veg or non-veg." CssClass="field-error" Display="Dynamic" />
            </div>
            <div class="form-row">
                <label for="<%= txtIngredients.ClientID %>">Ingredients (shown on the menu)</label>
                <asp:TextBox ID="txtIngredients" runat="server" MaxLength="500" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtIngredients" ErrorMessage="Ingredients are required." CssClass="field-error" Display="Dynamic" />
            </div>
            <div class="form-row">
                <label for="<%= txtDescription.ClientID %>">Description (optional)</label>
                <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="3" MaxLength="500" />
            </div>
            <div class="form-row">
                <label for="<%= txtPrice.ClientID %>">Price (VND)</label>
                <asp:TextBox ID="txtPrice" runat="server" MaxLength="9" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPrice" ErrorMessage="Price is required." CssClass="field-error" Display="Dynamic" />
                <asp:RangeValidator runat="server" ControlToValidate="txtPrice" Type="Integer" MinimumValue="1000" MaximumValue="10000000" ErrorMessage="Enter a whole number between 1,000 and 10,000,000." CssClass="field-error" Display="Dynamic" />
            </div>
            <div class="form-row">
                <label for="<%= fuImage.ClientID %>">Image (JPG or PNG, max 2 MB)</label>
                <asp:FileUpload ID="fuImage" runat="server" accept=".jpg,.jpeg,.png" />
            </div>
            <div class="form-row">
                <asp:CheckBox ID="chkActive" runat="server" Text=" Active (visible on the menu)" />
            </div>
            <div class="actions">
                <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn" OnClick="btnSave_Click" />
                <a href="Pizzas.aspx">Cancel</a>
            </div>
        </div>
        <div>
            <div class="panel">
                <h3>Current image</h3>
                <asp:Image ID="imgCurrent" runat="server" CssClass="big" style="width:100%; border-radius:12px" />
            </div>
            <div class="panel">
                <h3>Extra toppings customers may add</h3>
                <asp:CheckBoxList ID="cblToppings" runat="server" RepeatLayout="UnorderedList" CssClass="topping-list" />
            </div>
        </div>
    </asp:Panel>
</asp:Content>

<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddEditContact.aspx.cs" Inherits="AddEditContact" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Add/Edit Contact - Legacy WSP</title>
    <link href="Styles/site.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <main class="legacy-shell">
            <header class="legacy-header">
                <div>
                    <p class="eyebrow">Execstoredproc - ASC / AddEditContact.wsp</p>
                    <h1><asp:Literal ID="PageTitleLiteral" runat="server" /></h1>
                </div>
                <asp:HyperLink ID="BackLink" runat="server" NavigateUrl="Contacts.aspx" CssClass="text-link">Back to contacts</asp:HyperLink>
            </header>

            <asp:HiddenField ID="ContactIdHidden" runat="server" />

            <section class="legacy-form">
                <label>Description<asp:TextBox ID="DescriptionTextBox" runat="server" MaxLength="40" /></label>
                <label>Name<asp:TextBox ID="NameTextBox" runat="server" MaxLength="60" /></label>
                <label>Company<asp:TextBox ID="CompanyTextBox" runat="server" MaxLength="60" /></label>
                <label>Email<asp:TextBox ID="EmailTextBox" runat="server" MaxLength="80" TextMode="Email" /></label>
                <label>Phone<asp:TextBox ID="PhoneTextBox" runat="server" MaxLength="20" /></label>
                <label>
                    Contact type
                    <asp:DropDownList ID="ContactTypeDropDown" runat="server">
                        <asp:ListItem>Agency</asp:ListItem>
                        <asp:ListItem>Billing</asp:ListItem>
                        <asp:ListItem>Policy Chain</asp:ListItem>
                        <asp:ListItem>Producer</asp:ListItem>
                    </asp:DropDownList>
                </label>
                <label>
                    Status
                    <asp:DropDownList ID="StatusDropDown" runat="server">
                        <asp:ListItem>Active</asp:ListItem>
                        <asp:ListItem>Locked</asp:ListItem>
                        <asp:ListItem>Inactive</asp:ListItem>
                    </asp:DropDownList>
                </label>
                <label class="check-row"><asp:CheckBox ID="IsEditableCheckBox" runat="server" Checked="true" /> Editable in legacy page</label>
                <asp:Label ID="ValidationLabel" runat="server" CssClass="message" />
                <div class="form-actions">
                    <asp:Button ID="SaveButton" runat="server" Text="Save contact" OnClick="SaveButton_Click" />
                    <asp:HyperLink ID="CancelLink" runat="server" NavigateUrl="Contacts.aspx" CssClass="text-link">Cancel</asp:HyperLink>
                </div>
            </section>
        </main>
    </form>
</body>
</html>

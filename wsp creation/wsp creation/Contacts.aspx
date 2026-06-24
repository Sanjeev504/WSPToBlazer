<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Contacts.aspx.cs" Inherits="Contacts" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Contacts Add/Edit - Legacy WSP</title>
    <link href="Styles/site.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <main class="legacy-shell">
            <header class="legacy-header">
                <div>
                    <p class="eyebrow">Execstoredproc - ASC / contacts.wsp</p>
                    <h1>Contacts Add/Edit</h1>
                </div>
                <asp:HyperLink ID="AddContactLink" runat="server" NavigateUrl="AddEditContact.aspx" CssClass="button-link">Add contact</asp:HyperLink>
            </header>

            <asp:Label ID="MessageLabel" runat="server" CssClass="message" />

            <section class="legacy-note">
                This page intentionally renders contact rows from server-generated HTML to mirror the legacy WSP stored procedure pattern.
            </section>

            <section class="table-wrap" aria-label="Contact list">
                <table class="legacy-grid">
                    <thead>
                        <tr>
                            <th>Description</th>
                            <th>Name</th>
                            <th>Company</th>
                            <th>Email</th>
                            <th>Phone</th>
                            <th>Type</th>
                            <th>Status</th>
                            <th>Updated</th>
                            <th>Action</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Literal ID="ContactsHtmlLiteral" runat="server" />
                    </tbody>
                </table>
            </section>
        </main>
    </form>
</body>
</html>

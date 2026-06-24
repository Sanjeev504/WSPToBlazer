using System;
using System.Linq;
using System.Text;
using System.Web;

public partial class Contacts : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["deleteContactId"] != null)
        {
            DeleteContact();
        }

        MessageLabel.Text = Request.QueryString["message"] ?? string.Empty;
        ContactsHtmlLiteral.Text = BuildLegacyContactRows();
    }

    private void DeleteContact()
    {
        int contactId;
        if (!int.TryParse(Request.QueryString["deleteContactId"], out contactId))
        {
            return;
        }

        var contacts = LegacyContactStore.GetContacts(Session);
        var contact = contacts.FirstOrDefault(item => item.Id == contactId);
        if (contact != null && contact.IsEditable)
        {
            contacts.Remove(contact);
            Response.Redirect("Contacts.aspx?message=Contact%20deleted", true);
        }
    }

    private string BuildLegacyContactRows()
    {
        var rows = new StringBuilder();
        foreach (var contact in LegacyContactStore.GetContacts(Session).OrderBy(item => item.Description))
        {
            var editLink = contact.IsEditable
                ? string.Format("<a href=\"AddEditContact.aspx?contactId={0}\">Edit</a>", contact.Id)
                : "<span class=\"muted\">Locked</span>";
            var deleteLink = contact.IsEditable
                ? string.Format("<a href=\"Contacts.aspx?deleteContactId={0}\" onclick=\"return confirm('Delete contact?');\">Delete</a>", contact.Id)
                : string.Empty;

            rows.AppendFormat(
                "<tr><td>{0}</td><td>{1}</td><td>{2}</td><td><a href=\"mailto:{3}\">{3}</a></td><td>{4}</td><td>{5}</td><td><span class=\"status\">{6}</span></td><td>{7:MM/dd/yyyy}</td><td class=\"row-actions\">{8}{9}</td></tr>",
                Server.HtmlEncode(contact.Description),
                Server.HtmlEncode(contact.Name),
                Server.HtmlEncode(contact.Company),
                Server.HtmlEncode(contact.Email),
                Server.HtmlEncode(contact.Phone),
                Server.HtmlEncode(contact.ContactType),
                Server.HtmlEncode(contact.Status),
                contact.LastUpdated,
                editLink,
                deleteLink);
        }

        return rows.ToString();
    }
}

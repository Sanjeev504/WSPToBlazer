using System;
using System.Linq;

public partial class AddEditContact : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadContact();
        }
    }

    protected void SaveButton_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(DescriptionTextBox.Text) || string.IsNullOrWhiteSpace(NameTextBox.Text) || string.IsNullOrWhiteSpace(EmailTextBox.Text))
        {
            ValidationLabel.Text = "Description, name, and email are required.";
            return;
        }

        var contacts = LegacyContactStore.GetContacts(Session);
        int contactId;
        int.TryParse(ContactIdHidden.Value, out contactId);
        var existing = contacts.FirstOrDefault(item => item.Id == contactId);

        if (existing == null)
        {
            existing = new Contact { Id = contacts.Count == 0 ? 1 : contacts.Max(item => item.Id) + 1 };
            contacts.Add(existing);
        }

        existing.Description = DescriptionTextBox.Text.Trim();
        existing.Name = NameTextBox.Text.Trim();
        existing.Company = CompanyTextBox.Text.Trim();
        existing.Email = EmailTextBox.Text.Trim();
        existing.Phone = PhoneTextBox.Text.Trim();
        existing.ContactType = ContactTypeDropDown.SelectedValue;
        existing.Status = StatusDropDown.SelectedValue;
        existing.IsEditable = IsEditableCheckBox.Checked;
        existing.LastUpdated = DateTime.Today;

        Response.Redirect("Contacts.aspx?message=Contact%20saved", true);
    }

    private void LoadContact()
    {
        int contactId;
        int.TryParse(Request.QueryString["contactId"], out contactId);
        var contact = LegacyContactStore.GetContacts(Session).FirstOrDefault(item => item.Id == contactId);

        PageTitleLiteral.Text = contact == null ? "Add Contact" : "Edit Contact";
        ContactIdHidden.Value = contact == null ? "0" : contact.Id.ToString();

        if (contact == null)
        {
            return;
        }

        DescriptionTextBox.Text = contact.Description;
        NameTextBox.Text = contact.Name;
        CompanyTextBox.Text = contact.Company;
        EmailTextBox.Text = contact.Email;
        PhoneTextBox.Text = contact.Phone;
        ContactTypeDropDown.SelectedValue = contact.ContactType;
        StatusDropDown.SelectedValue = contact.Status;
        IsEditableCheckBox.Checked = contact.IsEditable;
    }
}

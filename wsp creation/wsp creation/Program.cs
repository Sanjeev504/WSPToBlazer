using System.Text;
using Microsoft.AspNetCore.Mvc;
using WspCreation;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseStaticFiles();

var contacts = ContactRepository.Seed();

app.MapGet("/", () => Results.Redirect("/Contacts.aspx"));
app.MapGet("/Default.aspx", () => Results.Redirect("/Contacts.aspx"));
app.MapGet("/Contacts.aspx", () => Results.Content(RenderContactsList(contacts), "text/html"));
app.MapGet("/AddEditContact.aspx", ([FromQuery] int? contactId) =>
{
    var contact = contactId.HasValue
        ? contacts.FirstOrDefault(item => item.Id == contactId.Value)
        : null;

    return Results.Content(RenderAddEditContact(contact), "text/html");
});

app.MapPost("/contacts/save", async (HttpRequest request) =>
{
    var form = await request.ReadFormAsync();
    var id = int.TryParse(form["ContactId"], out var parsedId) ? parsedId : 0;
    var existingIndex = contacts.FindIndex(item => item.Id == id);
    var isEditable = form["IsEditable"].ToString().Equals("on", StringComparison.OrdinalIgnoreCase);

    if (existingIndex >= 0)
    {
        var current = contacts[existingIndex];
        contacts[existingIndex] = current with
        {
            Name = form["Name"].ToString().Trim(),
            Description = form["Description"].ToString().Trim(),
            Company = form["Company"].ToString().Trim(),
            Email = form["Email"].ToString().Trim(),
            Phone = form["Phone"].ToString().Trim(),
            ContactType = form["ContactType"].ToString().Trim(),
            Status = form["Status"].ToString().Trim(),
            IsEditable = isEditable,
            LastUpdated = DateTime.Today
        };
    }
    else
    {
        var nextId = contacts.Count == 0 ? 1 : contacts.Max(item => item.Id) + 1;
        contacts.Add(new Contact(
            nextId,
            form["Name"].ToString().Trim(),
            form["Description"].ToString().Trim(),
            form["Company"].ToString().Trim(),
            form["Email"].ToString().Trim(),
            form["Phone"].ToString().Trim(),
            form["ContactType"].ToString().Trim(),
            form["Status"].ToString().Trim(),
            isEditable,
            DateTime.Today));
    }

    return Results.Redirect("/Contacts.aspx?message=Contact%20saved");
});

app.MapGet("/contacts/delete", ([FromQuery] int contactId) =>
{
    var contact = contacts.FirstOrDefault(item => item.Id == contactId);
    if (contact is { IsEditable: true })
    {
        contacts.Remove(contact);
        return Results.Redirect("/Contacts.aspx?message=Contact%20deleted");
    }

    return Results.Redirect("/Contacts.aspx?message=Contact%20cannot%20be%20deleted");
});

app.MapGet("/api/legacy/contact-html", () => Results.Text(BuildLegacyTableRows(contacts), "text/html"));
app.MapGet("/api/contacts", () => Results.Ok(contacts));

app.Run();

static string RenderContactsList(IReadOnlyCollection<Contact> contacts)
{
    return $$"""
        <!doctype html>
        <html lang="en">
        <head>
          <meta charset="utf-8">
          <meta name="viewport" content="width=device-width, initial-scale=1">
          <title>Contacts - Legacy WSP</title>
          <link rel="stylesheet" href="/css/site.css">
        </head>
        <body>
          <form method="post" class="legacy-shell">
            <header class="legacy-header">
              <div>
                <p class="eyebrow">Execstoredproc - ASC / contacts.wsp</p>
                <h1>Contacts Add/Edit</h1>
              </div>
              <a class="button-link" href="/AddEditContact.aspx">Add contact</a>
            </header>

            <section class="legacy-note">
              This runnable page mirrors a WSP page whose stored procedure returns pre-built HTML rows.
              The raw generated fragment is available at <a href="/api/legacy/contact-html">/api/legacy/contact-html</a>.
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
                  {{BuildLegacyTableRows(contacts)}}
                </tbody>
              </table>
            </section>
          </form>
        </body>
        </html>
        """;
}

static string RenderAddEditContact(Contact? contact)
{
    var title = contact is null ? "Add Contact" : "Edit Contact";
    var isChecked = contact?.IsEditable is false ? string.Empty : "checked";

    return $$"""
        <!doctype html>
        <html lang="en">
        <head>
          <meta charset="utf-8">
          <meta name="viewport" content="width=device-width, initial-scale=1">
          <title>{{title}} - Legacy WSP</title>
          <link rel="stylesheet" href="/css/site.css">
        </head>
        <body>
          <main class="legacy-shell">
            <header class="legacy-header">
              <div>
                <p class="eyebrow">Execstoredproc - ASC / AddEditContact.wsp</p>
                <h1>{{title}}</h1>
              </div>
              <a class="text-link" href="/Contacts.aspx">Back to contacts</a>
            </header>

            <form class="legacy-form" method="post" action="/contacts/save">
              <input type="hidden" name="ContactId" value="{{contact?.Id ?? 0}}">
              <label>Description<input name="Description" maxlength="40" value="{{Html(contact?.Description ?? string.Empty)}}" required></label>
              <label>Name<input name="Name" maxlength="60" value="{{Html(contact?.Name ?? string.Empty)}}" required></label>
              <label>Company<input name="Company" maxlength="60" value="{{Html(contact?.Company ?? string.Empty)}}"></label>
              <label>Email<input name="Email" type="email" maxlength="80" value="{{Html(contact?.Email ?? string.Empty)}}" required></label>
              <label>Phone<input name="Phone" maxlength="20" value="{{Html(contact?.Phone ?? string.Empty)}}"></label>
              <label>Contact type
                <select name="ContactType">
                  {{Option("Agency", contact?.ContactType)}}
                  {{Option("Billing", contact?.ContactType)}}
                  {{Option("Policy Chain", contact?.ContactType)}}
                  {{Option("Producer", contact?.ContactType)}}
                </select>
              </label>
              <label>Status
                <select name="Status">
                  {{Option("Active", contact?.Status)}}
                  {{Option("Locked", contact?.Status)}}
                  {{Option("Inactive", contact?.Status)}}
                </select>
              </label>
              <label class="check-row"><input type="checkbox" name="IsEditable" {{isChecked}}> Editable in legacy page</label>
              <div class="form-actions">
                <button type="submit">Save contact</button>
                <a class="text-link" href="/Contacts.aspx">Cancel</a>
              </div>
            </form>
          </main>
        </body>
        </html>
        """;
}

static string BuildLegacyTableRows(IEnumerable<Contact> contacts)
{
    var rows = new StringBuilder();

    foreach (var contact in contacts.OrderBy(item => item.Description))
    {
        var editLink = contact.IsEditable
            ? $"""<a href="/AddEditContact.aspx?contactId={contact.Id}">Edit</a>"""
            : """<span class="muted">Locked</span>""";
        var deleteLink = contact.IsEditable
            ? $"""<a href="/contacts/delete?contactId={contact.Id}" onclick="return confirm('Delete contact?');">Delete</a>"""
            : string.Empty;

        rows.AppendLine($"""
              <tr>
                <td>{Html(contact.Description)}</td>
                <td>{Html(contact.Name)}</td>
                <td>{Html(contact.Company)}</td>
                <td><a href="mailto:{Html(contact.Email)}">{Html(contact.Email)}</a></td>
                <td>{Html(contact.Phone)}</td>
                <td>{Html(contact.ContactType)}</td>
                <td><span class="status">{Html(contact.Status)}</span></td>
                <td>{contact.LastUpdated:MM/dd/yyyy}</td>
                <td class="row-actions">{editLink}{deleteLink}</td>
              </tr>
            """);
    }

    return rows.ToString();
}

static string Option(string value, string? selectedValue)
{
    var selected = string.Equals(value, selectedValue, StringComparison.OrdinalIgnoreCase) ? " selected" : string.Empty;
    return $"""<option{selected}>{Html(value)}</option>""";
}

static string Html(string value) => System.Net.WebUtility.HtmlEncode(value);

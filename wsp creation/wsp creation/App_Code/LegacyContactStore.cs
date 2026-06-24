using System;
using System.Collections.Generic;
using System.Web.SessionState;

public static class LegacyContactStore
{
    private const string ContactsSessionKey = "LegacyContacts";

    public static List<Contact> GetContacts(HttpSessionState session)
    {
        var contacts = session[ContactsSessionKey] as List<Contact>;
        if (contacts != null)
        {
            return contacts;
        }

        contacts = new List<Contact>
        {
            new Contact { Id = 1, Description = "Primary agency contact", Name = "Avery Johnson", Company = "Northwind Traders", Email = "avery.johnson@example.com", Phone = "+1 555 0101", ContactType = "Agency", Status = "Active", IsEditable = true, LastUpdated = new DateTime(2026, 6, 1) },
            new Contact { Id = 2, Description = "Billing escalation contact", Name = "Maya Patel", Company = "Contoso Retail", Email = "maya.patel@example.com", Phone = "+1 555 0102", ContactType = "Billing", Status = "Active", IsEditable = true, LastUpdated = new DateTime(2026, 6, 4) },
            new Contact { Id = 3, Description = "Policy chain contact", Name = "Daniel Kim", Company = "Fabrikam Health", Email = "daniel.kim@example.com", Phone = "+1 555 0103", ContactType = "Policy Chain", Status = "Locked", IsEditable = false, LastUpdated = new DateTime(2026, 6, 7) },
            new Contact { Id = 4, Description = "Producer support contact", Name = "Sofia Garcia", Company = "Adventure Works", Email = "sofia.garcia@example.com", Phone = "+1 555 0104", ContactType = "Producer", Status = "Active", IsEditable = true, LastUpdated = new DateTime(2026, 6, 10) }
        };

        session[ContactsSessionKey] = contacts;
        return contacts;
    }
}

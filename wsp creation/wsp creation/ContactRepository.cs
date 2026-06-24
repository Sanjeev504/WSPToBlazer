namespace WspCreation;

public static class ContactRepository
{
    public static List<Contact> Seed() =>
    [
        new(1, "Avery Johnson", "Primary agency contact", "Northwind Traders", "avery.johnson@example.com", "+1 555 0101", "Agency", "Active", true, new DateTime(2026, 6, 1)),
        new(2, "Maya Patel", "Billing escalation contact", "Contoso Retail", "maya.patel@example.com", "+1 555 0102", "Billing", "Active", true, new DateTime(2026, 6, 4)),
        new(3, "Daniel Kim", "Policy chain contact", "Fabrikam Health", "daniel.kim@example.com", "+1 555 0103", "Policy Chain", "Locked", false, new DateTime(2026, 6, 7)),
        new(4, "Sofia Garcia", "Producer support contact", "Adventure Works", "sofia.garcia@example.com", "+1 555 0104", "Producer", "Active", true, new DateTime(2026, 6, 10))
    ];
}

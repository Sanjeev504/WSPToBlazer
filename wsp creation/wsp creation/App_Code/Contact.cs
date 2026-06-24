using System;

public class Contact
{
    public int Id { get; set; }
    public string Description { get; set; }
    public string Name { get; set; }
    public string Company { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string ContactType { get; set; }
    public string Status { get; set; }
    public bool IsEditable { get; set; }
    public DateTime LastUpdated { get; set; }
}

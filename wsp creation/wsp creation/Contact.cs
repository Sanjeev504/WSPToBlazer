namespace WspCreation;

public record Contact(
    int Id,
    string Name,
    string Description,
    string Company,
    string Email,
    string Phone,
    string ContactType,
    string Status,
    bool IsEditable,
    DateTime LastUpdated);

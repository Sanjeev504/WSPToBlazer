# WSP Creation - Legacy Contacts Application

This folder is a runnable legacy-style contacts application prepared as migration input for a future Blazor UI and .NET Core API conversion.

## Legacy WSP Templates

The WSP files are under a reference-like path:

```text
Templates/WSP/Execstoredproc - ASC/pirs/storedProcs/templates/contacts/
```

Files:

- `contacts.wsp`
- `AddEditContact.wsp`
- `pickagencycontact.wsp`
- `pickpolicychaincontact.wsp`

These templates intentionally include legacy sections such as `[DESCRIPTION]`, `[HISTORY]`, `[SPECS]`, `[GETSECTION]`, `[LIST_HTML]`, `[SAVESECTION]`, `[FIELD]`, and `[PARAMETER]`.

## Legacy Web Forms Source

Files:

- `Default.aspx`
- `Contacts.aspx`
- `Contacts.aspx.cs`
- `AddEditContact.aspx`
- `AddEditContact.aspx.cs`
- `App_Code/Contact.cs`
- `App_Code/LegacyContactStore.cs`
- `web.config`

The Web Forms pages simulate legacy postback behavior and server-generated contact-table HTML.

## Runnable Local Preview

The `.NET 8` host exists only to run the legacy behavior locally without IIS/Delphi infrastructure.

```powershell
C:\dotnet\dotnet-sdk\dotnet.exe run --project "wsp creation.csproj" --urls "http://127.0.0.1:5095"
```

Open:

```text
http://127.0.0.1:5095/Contacts.aspx
http://127.0.0.1:5095/AddEditContact.aspx
http://127.0.0.1:5095/api/legacy/contact-html
```

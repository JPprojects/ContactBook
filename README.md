# Contact Book — Epicor Frontend Technical Test

A small Blazor WebAssembly app that loads the supplied `contacts.json`,
displays it as a searchable/sortable card grid, and lets a user edit,
add, or delete records in the browser.


## Running it

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet restore
dotnet run
```

Then open the URL printed in the console (typically `https://localhost:5001` or `http://localhost:5000`).

## What it does

- **Loads** `wwwroot/data/contacts.json` (the exact file supplied) on startup.
- **Displays** each record as a card with a generated colour-coded avatar
  (initials, deterministic colour per name).
- **Search** filters live across name, email, and street.
- **Sort** by name, age, or street.
- **Edit** any record inline, the form uses `DataAnnotationsValidator`
  against the `Contact` model, so name/email/phone/age are validated
  before save (required fields, email format, phone format, age range).
- **Add** creates a blank card straight into edit mode; cancelling an
  unsaved new contact discards it rather than leaving an empty card behind.
- **Delete** removes a record with one click.
- **Export** downloads the current in-memory state back out as
  `contacts.json`, so edits aren't just trapped in the tab, you can see
  the shape of your changes as data, not just as UI state.
- A toast confirms save/delete/export actions.

## Project layout

```
ContactsEditor/
├── Models/Contact.cs          # data model + validation attributes
├── Services/ContactService.cs # loads & holds the in-memory contact list
├── Pages/Home.razor           # the whole UI: grid, search, sort, inline edit
├── Layout/MainLayout.razor
├── wwwroot/
│   ├── data/contacts.json     # the supplied data file, used as-is
│   ├── css/app.css
│   └── index.html             # includes a tiny JS interop for file download
├── App.razor / Program.cs / _Imports.razor
└── ContactsEditor.csproj
```
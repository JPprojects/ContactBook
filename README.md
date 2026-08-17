# Contact Book — Epicor Frontend Technical Test

A small Blazor WebAssembly app that loads the supplied `contacts.json`,
displays it as a searchable/sortable card grid, and lets a user edit,
add, or delete records in the browser — all in C#, no JS framework.

## Why Blazor WASM

The brief asked for a **C# frontend**. Blazor WebAssembly compiles C# to
run directly in the browser via WASM, so the whole app — model, validation,
UI, event handling — is written in one language with no JS build step,
which felt like the most honest reading of "do this in C#" for a *frontend*
deliverable. (A React/TS SPA calling an ASP.NET Core API would also satisfy
"C# backend + editable frontend" — happy to talk through that alternative
too, it's a five-minute conversation given the API layer is already
sketched out in `Services/ContactService.cs`.)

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
- **Edit** any record inline — the form uses `DataAnnotationsValidator`
  against the `Contact` model, so name/email/phone/age are validated
  before save (required fields, email format, phone format, age range).
- **Add** creates a blank card straight into edit mode; cancelling an
  unsaved new contact discards it rather than leaving an empty card behind.
- **Delete** removes a record with one click.
- **Export** downloads the current in-memory state back out as
  `contacts.json`, so edits aren't just trapped in the tab — you can see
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

## Design notes / trade-offs (given the 90-minute scope)

- **State is client-side and in-memory**, deliberately — there's no backend
  in the brief, so persistence is handled via the Export button rather than
  inventing an API. In a real product this would obviously post back to a
  server; `ContactService` is where that HTTP call would go, and it's
  already isolated behind an interface-shaped seam for that reason.
- **Validation** is intentionally opinionated on phone format (matches the
  `(123) 456-7890` shape already in the data) rather than accepting
  anything — worth a conversation on how strict real-world contact data
  should be.
- **No router/multi-page complexity** — one page does the job the brief
  asked for, so I didn't add navigation scaffolding that isn't earned yet.
- Given more time next: unit tests around the `Contact` validation rules,
  a proper "unsaved changes" indicator, and undo for delete.

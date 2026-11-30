# Digital Notes Manager

A Windows desktop application for managing personal notes, built with **C# Windows Forms on .NET 9** and **Entity Framework Core with SQL Server**.

## Features

- User registration and login
- Create, edit, view and delete notes, each with a title, content, category, creation date and reminder date
- Notes shown as cards on a main window that uses a multiple-document interface (MDI)
- Category management (add and select categories)
- Rich-text note editor with save-to-file support
- Reminder date stored per note

## Tech stack

| Area | Technology |
|---|---|
| UI | Windows Forms (`net9.0-windows`) |
| Data access | Entity Framework Core 9 (SQL Server provider), code-first migrations |
| Startup and configuration | Generic Host with dependency injection, `appsettings.json` |

## Project structure

```text
Context/      MyContext (DbContext) and a design-time factory for EF tools
Model/        User, Note, Category
Data/         SeedData
Migrations/   EF Core migrations
*Form.cs      LoginForm, RegisterForm, MainForm, Form1 (note editor), Categoryform, AddCategory, CategorySelector, NoteCard
Program.cs    Builds the host, registers MyContext and the forms, applies migrations at startup
```

## Getting started

Requirements: Windows, .NET 9 SDK, SQL Server (a local instance or LocalDB).

```bash
git clone https://github.com/jodx19/DigitalNotesManager.git
cd DigitalNotesManager
dotnet restore
dotnet run
```

On startup the app applies the EF Core migrations and creates the `DigitalNotesDb` database if it does not exist.

### Configuration

The connection string is `ConnectionStrings:DefaultConnection` in `appsettings.json`. The default targets a local SQL Server (`Server=.`) with Windows authentication. Change it to match your machine.

To manage migrations by hand:

```bash
dotnet ef migrations add <Name>
dotnet ef database update
```

## Known limitations

- Passwords are stored as plain text in the `Users` table. Hash them (for example with PBKDF2 or Argon2) before using the app with real data.
- The data layer lives in the same project as the UI. There are no automated tests.

## License

No license file is included in this repository yet.

## Author

Mahmoud El Safi

# Assignment 3 — Guestbook

An ASP.NET Core MVC application with a guestbook backed by a SQLite database using Entity Framework Core. Users can register, log in, and leave guestbook entries.

## What it does

- View all guestbook entries on the index page
- Add a new entry with a name, title (5–50 characters), and message (20–200 characters)
- Server-side and client-side validation on all fields
- User authentication via ASP.NET Core Identity

## Prerequisites

- [.NET 6 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/6.0)

## How to run

```bash
cd assignments/solutions/assignment_3
dotnet run
```

Then open your browser at [http://localhost:5133](http://localhost:5133).

The database (`app.db`) is created automatically on first run. It is excluded from version control via `.gitignore`.

## Project structure

```
Controllers/
  GuestbookController.cs    # Index (list) and Add (GET + POST) actions
Data/
  ApplicationDbContext.cs   # EF Core database context
  ApplicationDbInitializer.cs
Models/
  GuestbookEntry.cs         # Guestbook entry model with validation
Views/
  Guestbook/
    Index.cshtml            # List of all entries
    Add.cshtml              # Add new entry form
```

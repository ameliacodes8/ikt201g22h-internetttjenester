# Assignment 4 — Blog

An ASP.NET Core MVC blog application with user authentication, authorization, and ownership-based post editing. Built on top of Assignment 3 with Entity Framework Core migrations and ASP.NET Identity.

## What it does

- Anyone can view all blog posts, ordered newest first
- Registered users can write new blog posts (title, summary, content)
- Users can only edit their own posts — editing another user's post is blocked
- Each post displays the author's nickname and the date it was written
- Posts are rendered using a reusable partial view (`_PostPartial`)
- Registration requires a nickname in addition to standard fields

## Prerequisites

- [.NET 6 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/6.0)

## How to run

```bash
cd assignments/solutions/assignment_4
dotnet run
```

Then open your browser at [http://localhost:5173](http://localhost:5173).

The database (`app.db`) is created automatically on first run. It is excluded from version control via `.gitignore`.

## Project structure

```
Controllers/
  BlogController.cs             # Index, Add, and Edit actions
Data/
  ApplicationDbContext.cs       # EF Core database context
  Migrations/                   # EF Core migration files
Models/
  BlogPost.cs                   # Blog post model
  ApplicationUser.cs            # Extended Identity user with Nickname
Areas/
  Identity/Pages/Account/
    Register.cshtml             # Registration page (includes Nickname field)
Views/
  Blog/
    Index.cshtml                # List of all posts
    Add.cshtml                  # Create new post form
    Edit.cshtml                 # Edit existing post form
  Shared/
    _PostPartial.cshtml         # Reusable partial view for a single post
```

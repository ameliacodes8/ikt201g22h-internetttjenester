# Assignment 1 — About Page

An ASP.NET Core MVC web application featuring a personal about page with Bootstrap styling and custom CSS.

## What it does

- A personal "About" page with a photo, bio, Q&A section, course list, and teacher table
- Custom CSS with both a class-based and an id-based style rule
- Bootstrap layout with navigation bar

## Prerequisites

- [.NET 6 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/6.0)

## How to run

```bash
cd assignments/solutions/assignment_1
dotnet run
```

Then open your browser at [http://localhost:5121](http://localhost:5121) and navigate to the **About** page using the navbar.

## Project structure

```
Controllers/
  AboutController.cs    # Serves the About page
  HomeController.cs     # Default home page
Views/
  About/
    Index.cshtml        # The about page content
  Shared/
    _Layout.cshtml      # Shared layout with navbar
wwwroot/
  css/
    custom.css          # Custom styles (class + id based)
  helga.jpg             # Profile photo
```

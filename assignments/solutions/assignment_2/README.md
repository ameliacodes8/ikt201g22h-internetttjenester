# Assignment 2 — Calculator

A browser-based calculator built with HTML, CSS (Bootstrap), and JavaScript. All calculation logic runs in the browser — no server-side code is involved.

## What it does

- Number buttons (0–9) and operator buttons (+, -, *, /)
- Display showing the current expression and result
- **C** button resets the calculator entirely
- **CE** button clears the last entered number
- Handles input errors (e.g. pressing `5++5` corrects to `5+5`)
- Supports chaining calculations using the previous result

## Prerequisites

- [.NET 6 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/6.0)

## How to run

```bash
cd assignments/solutions/assignment_2
dotnet run
```

Then open your browser at [http://localhost:5112](http://localhost:5112) and navigate to the **Calculator** page.

## Project structure

```
Controllers/
  CalculatorController.cs   # Simply serves the calculator view
Views/
  Calculator/
    Index.cshtml            # Calculator HTML layout
wwwroot/
  css/
    calculator.css          # Calculator styles
  js/
    calculator.js           # All calculator logic
```

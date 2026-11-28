# Shelfwise — Library Management System

ASP.NET Core Razor Pages app for catalog, circulation, members, fines, and reports. Business rules live in a VB.NET class library; the web app and tests are C#.

## Architecture

```
Library.sln
├── Library.Web      (C#)  Razor Pages UI, EF Core + SQLite, Identity, services
├── Library.Rules    (VB)  DueDateCalculator, FineCalculator, BookValidator
└── Library.Tests    (C#)  xUnit tests for VB rules + checkout/return
```

**How it fits together**

- `Library.Web` owns the UI, database, and Identity (Librarian / Member roles).
- Checkout and return go through `LoanService`, which calls the VB rules for due dates and fines.
- Book create/edit/CSV import use `BookValidator` from VB.
- Reports run raw SQL against SQLite (`ReportService`).
- Members can search the catalog and see their own loans. Librarians get the full desk (members, loan desk, overdue, reports, CSV import).

**Database (SQLite `library.db`)**

| Table   | Fields |
|---------|--------|
| Books   | Id, Title, Author, ISBN, CopiesTotal, CopiesAvailable |
| Members | Id, Name, Email, IdentityUserId |
| Loans   | Id, BookId, MemberId, CheckoutDate, DueDate, ReturnDate |
| Fines   | Id, LoanId, Amount |

Identity tables (`AspNetUsers`, `AspNetRoles`, …) live in the same file.

## Prerequisites

- [.NET 7 SDK](https://dotnet.microsoft.com/download/dotnet/7.0)

## Run the app

```bash
cd "Library management"   # or your clone path
dotnet restore Library.sln
dotnet run --project Library.Web
```

Open the URL shown in the terminal (usually `http://localhost:5082`).

On first start the app creates `Library.Web/library.db` and seeds books, members, loans, roles, and test users.

### Test accounts

| Role       | Email                 | Password   |
|------------|-----------------------|------------|
| Librarian  | `test@librarian.com`  | `Test123`  |
| Member     | `test@member.com`     | `Member123`|

New users can **Sign up** on the home page (creates a Member account).

To reset sample data, stop the app and delete `Library.Web/library.db` (and any `-wal` / `-shm` files), then run again.

## Run the tests

```bash
dotnet test Library.sln
```

Covers:

- VB `DueDateCalculator`, `FineCalculator`, `BookValidator`
- C# `LoanService` checkout / return (in-memory SQLite)

## Main features

- Sign in / sign up → role-based dashboard
- Catalog search; librarians add/edit books and import CSV
- Members list; loan desk checkout & return
- Overdue list; reports (overdue, most borrowed, fines per member)
- Role checks: members stay on catalog + their loans

## UI automation (Selenium)

See **`Shelfwise.Selenium/`** — Java + Selenium + TestNG with an object map, page objects, and HTML reports under `reports/` (steps + embedded screenshot).

```bash
dotnet run --project Library.Web          # terminal 1
cd Shelfwise.Selenium && mvn clean test   # terminal 2 — Chrome opens
open ../reports                           # open the generated .html files
```

## CI

GitHub Actions builds the solution and runs `dotnet test` on every push and pull request (see `.github/workflows/ci.yml`).


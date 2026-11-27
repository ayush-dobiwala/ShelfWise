# Shelfwise — Code Walkthrough (study like you built it)

Use this to explain the project in an interview: what each part is, why it exists, and how requests flow.

---

## 1. What I built (elevator pitch)

I built a **library management system** called Shelfwise as a .NET solution with **three projects**:

1. **Library.Web (C#)** — Razor Pages website, SQLite database, Identity login, services
2. **Library.Rules (VB.NET)** — business rules (due dates, fines, book validation)
3. **Library.Tests (C#)** — xUnit tests for the VB rules and checkout/return logic

The C# app **references** the VB library, so checkout/return and book validation call VB code. That’s intentional mixed-language design.

---

## 2. Solution structure

```
Library.sln
├── Library.Web/          ← website + DB + Identity
├── Library.Rules/        ← VB business rules
├── Library.Tests/        ← xUnit tests
├── README.md
├── UAT-CHECKLIST.md
├── CODE-WALKTHROUGH.md
├── sample-books.csv
└── .github/workflows/ci.yml
```

**References**
- `Library.Web` → `Library.Rules`
- `Library.Tests` → both Web and Rules

---

## 3. How a request flows (mental model)

```
Browser
  → Razor Page (.cshtml + PageModel .cs)
    → Service (LoanService / ReportService / BookCsvImporter)  [when needed]
      → Library.Rules (VB)  [due date / fine / validate]
      → LibraryDbContext (EF Core)
        → SQLite library.db
```

**Identity** sits in the pipeline: `UseAuthentication` → `UseAuthorization` → page `[Authorize]` / roles.

---

## 4. Startup — `Program.cs`

This is the app entry point. I wire up:

| Line of work | Why |
|--------------|-----|
| `AddRazorPages()` | UI is Razor Pages |
| `AddDbContext` + SQLite | DB access |
| `AddDefaultIdentity` + roles | Login, signup, Librarian/Member |
| `AddScoped<LoanService>()` etc. | One service instance per HTTP request |
| `DbSeeder.SeedAsync` | Create DB + sample data on startup |
| `UseAuthentication` / `UseAuthorization` | Must be in that order |
| `MapRazorPages()` | Route pages |

Password rules are relaxed (`RequireNonAlphanumeric = false`, length 6) so test passwords like `Test123` work.

---

## 5. Data layer

### Models (`Library.Web/Models/`)

| File | Meaning |
|------|---------|
| `Book.cs` | Catalog title + copy counts |
| `Member.cs` | Borrower; `IdentityUserId` links to login |
| `Loan.cs` | One checkout; `ReturnDate` null = still out |
| `Fine.cs` | Late fee for one loan |

### `LibraryDbContext.cs`

- Inherits **`IdentityDbContext<IdentityUser>`** so library tables + AspNet* tables share one SQLite file
- `DbSet<>` for Books, Members, Loans, Fines
- Configures Fine ↔ Loan as one-to-one and money precision

### `AppRoles.cs`

Constants: `"Librarian"` and `"Member"` — used in `[Authorize(Roles = ...)]` and seeding.

### `DbSeeder.cs`

On first run:
- `EnsureCreated` (create schema)
- Seed roles
- Seed books, members, sample loans/fines
- Create users: `test@librarian.com` / `Test123`, `test@member.com` / `Member123`
- Link member user to the Member row via `IdentityUserId`

If books already exist, it skips re-seeding library data (so delete `library.db` to reset).

### `appsettings.json`

Connection string: `"Data Source=library.db"`.

---

## 6. VB rules (`Library.Rules`) — what to say in interviews

I put rules in VB so the web layer stays thin and I can show C# ↔ VB interop.

### `DueDateCalculator.vb`
- `CalculateDueDate(checkout)` → `checkout.Date.AddDays(14)`
- Used on every checkout

### `FineCalculator.vb`
- Days late = return date − due date
- If ≤ 0 → `$0`
- Else `days × 0.50`, capped at `$20`

### `BookValidator.vb`
- Title required
- ISBN length 10 or 13 (dashes/spaces stripped)
- Copies not negative; available ≤ total
- Returns a **list of error strings** (empty = OK)

From C#: `using Library.Rules;` then `DueDateCalculator.CalculateDueDate(...)`.

---

## 7. Services (`Library.Web/Services/`)

### `LoanService.cs` — core circulation

**Checkout**
1. Find book + member
2. Fail if no copies
3. Due date from VB
4. Create Loan, decrement `CopiesAvailable`, save

**Return**
1. Find open loan
2. Set `ReturnDate`, increment copies
3. Fine from VB; if > 0, insert Fine
4. Save

Returns `LoanResult` (Success, Message, Loan, Fine) so pages/tests get a clear outcome.

### `BookCsvImporter.cs`
- Reads CSV line by line (`Title,Author,ISBN,CopiesTotal`)
- Skips header
- Runs `BookValidator` per row
- Collects row errors; only valid rows are saved

### `ReportService.cs`
- Opens ADO connection from EF
- Runs raw SQL for:
  - overdue loans
  - most-borrowed books
  - total fines per member
- Maps rows into simple DTO classes

---

## 8. Auth pages (`Areas/Identity/Pages/Account/`)

Custom Identity pages so UX matches Shelfwise.

| File | What it does |
|------|----------------|
| `Login.cshtml(.cs)` | Email/password sign-in → redirect home (dashboard) |
| `Register.cshtml(.cs)` | New **Member** only: create Identity user, add Member role, create/link `Member` row, sign in |
| `Logout.cshtml(.cs)` | Sign out → home |
| `_ViewStart.cshtml` | Identity pages use the same `_Layout` |

**Why register is Member-only:** librarians are seeded; public signup shouldn’t create admins.

---

## 9. App pages (`Library.Web/Pages/`)

Razor Pages pattern: `Something.cshtml` (HTML) + `Something.cshtml.cs` (PageModel logic).

### Shell
| File | Role |
|------|------|
| `_Layout.cshtml` | Nav, brand, footer, CSS/JS |
| `_LoginPartial.cshtml` | Top-right: Sign up/in OR role + email + Sign out |
| `wwwroot/css/site.css` | Shelfwise design system |
| `wwwroot/js/site.js` | Mobile nav toggle |

### Home / dashboard — `Index`
- **Guest:** hero + Sign in / Create account
- **Librarian:** stats + quick actions + catalog preview
- **Member:** their open/overdue counts + catalog preview

### Books (catalog)
| Page | Who | Does |
|------|-----|------|
| `Books/Index` | Both | Search title/author/ISBN |
| `Books/Create` | Librarian | Add book; VB validate |
| `Books/Edit` | Librarian | Update book; VB validate |
| `Books/Import` | Librarian | CSV upload via `BookCsvImporter` |

### Members
| Page | Who | Does |
|------|-----|------|
| `Members/Index` | Librarian | List members |
| `Members/Create` | Librarian | Add member record |

### Loans
| Page | Who | Does |
|------|-----|------|
| `Loans/Desk` | Librarian | Checkout/return via `LoanService` |
| `Loans/Overdue` | Librarian | Open loans past due |
| `Loans/MyLoans` | Both | Member = own loans; Librarian = all |

### Reports
| Page | Who | Does |
|------|-----|------|
| `Reports/Index` | Librarian | Three raw-SQL reports |

**Authorization pattern I used:**
`[Authorize(Roles = AppRoles.Librarian)]` or combined roles on PageModel classes. Nav only shows links the role can use.

---

## 10. Tests (`Library.Tests`)

| File | Covers |
|------|--------|
| `Rules/DueDateCalculatorTests.cs` | +14 days, ignores time |
| `Rules/FineCalculatorTests.cs` | on time, late, $20 cap |
| `Rules/BookValidatorTests.cs` | title/ISBN/copies edge cases |
| `Services/LoanServiceTests.cs` | checkout, no copies, late fine, double return |

Loan tests use **SQLite in-memory** (`DataSource=:memory:`) so they don’t touch the real `library.db`. Connection stays open for the test lifetime.

Run: `dotnet test Library.sln`

---

## 11. Docs / CI / extras

| File | Purpose |
|------|---------|
| `README.md` | Architecture, run/test, accounts |
| `UAT-CHECKLIST.md` | Manual acceptance checklist |
| `CODE-WALKTHROUGH.md` | This file — code structure study guide |
| `.github/workflows/ci.yml` | Restore → build → test on push/PR |
| `.gitignore` | bin/obj/db/IDE junk |
| `sample-books.csv` | Demo CSV (includes bad rows for validation) |

---

## 12. Features map (what the system “does”)

1. Sign up / sign in with roles
2. Role-based dashboards and nav
3. Search catalog
4. Add/edit books + CSV import with row errors
5. Add members
6. Checkout (14-day due) / return (fines if late)
7. Overdue list
8. SQL reports
9. Members only see own loans
10. Seeded data for demos
11. Automated tests + GitHub Actions

---

## 13. Interview talking points (sound like you wrote it)

**“Why three projects?”**
Separation of concerns: UI/data in Web, pure rules in VB, tests in their own project. Shows I can structure a solution and do C#/VB interop.

**“Why VB for rules?”**
Assignment requirement + clean place for due date / fine / validation so the C# pages don’t hardcode magic numbers.

**“Why LoanService?”**
So checkout/return logic isn’t copied across pages, and tests can call the same code the UI uses.

**“How do roles work?”**
Identity roles + `[Authorize]` + nav checks. Register assigns Member; librarian is seeded.

**“How is data stored?”**
EF Core maps C# models to SQLite. Identity shares the same DbContext/file.

**“How do I know it works?”**
xUnit for rules + LoanService; UAT checklist for manual demo; CI runs tests on GitHub.

---

## 14. Commands you should know cold

```bash
dotnet restore Library.sln
dotnet build Library.sln
dotnet run --project Library.Web
dotnet test Library.sln
```

Reset DB: stop app → delete `Library.Web/library.db*` → run again.

**Accounts**
- Librarian: `test@librarian.com` / `Test123`
- Member: `test@member.com` / `Member123`

---

## 15. Quick “I built this” story (30 seconds)

I created a .NET solution for a library system. The web app is Razor Pages with EF Core and SQLite. Login uses Identity with Librarian and Member roles. Business rules—loan period, late fines, book validation—live in a VB.NET class library that the C# app calls. Checkout and return go through a LoanService. I also added CSV import, overdue tracking, SQL reports, xUnit tests, and a GitHub Actions workflow.

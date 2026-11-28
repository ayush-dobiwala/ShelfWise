# UAT Checklist — Shelfwise Library Management System

Use this when walking through the app for acceptance / interview demo. Check each item that passes.

**Environment**

- [ ] .NET 7 SDK installed
- [ ] `dotnet run --project Library.Web` starts without errors
- [ ] Home page loads (Shelfwise branding, Sign in / Create account)

---

## Authentication

- [ ] **Sign up** creates a new member and lands on the member dashboard
- [ ] **Sign in** as librarian (`test@librarian.com` / `Test123`) shows librarian dashboard
- [ ] **Sign in** as member (`test@member.com` / `Member123`) shows member dashboard
- [ ] Wrong password shows an error and does not sign in
- [ ] **Sign out** returns to the public home page
- [ ] Top-right shows role chip + email when signed in

---

## Roles / navigation

**Librarian**

- [ ] Sees: Dashboard, Catalog, My loans, Members, Loan desk, Overdue, Reports
- [ ] Can open each of those pages

**Member**

- [ ] Sees: Dashboard, Catalog, My loans only
- [ ] Cannot open `/Members`, `/Loans/Desk`, `/Loans/Overdue`, `/Reports` (redirect / access denied)

---

## Catalog (books)

- [ ] Catalog lists seeded books
- [ ] Search by title / author / ISBN filters results
- [ ] Clear search restores the full list
- [ ] Librarian can **Add book** with valid data
- [ ] Invalid book (empty title, bad ISBN, negative copies) shows validation errors
- [ ] Librarian can **Edit** an existing book
- [ ] Librarian can **Import CSV**; good rows import, bad rows listed with row errors
- [ ] Member can search but does not see Add / Edit / Import

---

## Members

- [ ] Members page lists seeded patrons
- [ ] Librarian can add a new member (name + email)
- [ ] Duplicate email is rejected

---

## Circulation (loan desk)

- [ ] Checkout reduces available copies by 1
- [ ] Due date is checkout + 14 days
- [ ] Return restores available copies
- [ ] On-time return creates no fine
- [ ] Late return creates a fine ($0.50/day, max $20)
- [ ] Returning the same loan twice fails with a clear message
- [ ] Checkout with 0 copies available fails

---

## Overdue & my loans

- [ ] Overdue page lists open loans past due date
- [ ] Member **My loans** shows only that member’s loans
- [ ] Librarian **My loans** shows all loans

---

## Reports

- [ ] Overdue loans report loads
- [ ] Most-borrowed books report loads
- [ ] Fines per member report loads
- [ ] Numbers look consistent with loan desk / overdue data

---

## Dashboard

- [ ] Librarian dashboard shows title count, member count, open/overdue
- [ ] Member dashboard shows catalog size + their open/overdue counts
- [ ] Quick actions navigate to the right pages

---

## Regression / quality

- [ ] `dotnet build Library.sln` succeeds
- [ ] `dotnet test Library.sln` — all tests pass
- [ ] App usable on a narrow browser window (nav / forms readable)

---

## Sign-off

| Role | Name | Date | Pass? |
|------|------|------|-------|
| Tester |  |  |  |
| Reviewer |  |  |  |

**Notes / defects**

-
-
-

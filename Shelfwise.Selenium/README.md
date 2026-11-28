# Shelfwise.Selenium

UI automation for the Shelfwise library app — **Java · Selenium WebDriver · TestNG**.

Mirrors a co-op style setup: **object map** (XPath/CSS) → **page objects** → **one script per flow**, with a **polished HTML report** (steps + embedded screenshot) under `/reports`.

## Before you run

1. Start the app (visible site under test):

```bash
cd "/Users/ayushdobiwala/Documents/Library management"
dotnet run --project Library.Web
```

2. Confirm it opens at `http://localhost:5082` (or update `src/test/resources/config.properties`).

## Run all UI tests (Chrome opens on screen)

```bash
cd Shelfwise.Selenium
mvn clean test
```

Override URL if needed:

```bash
mvn clean test -DbaseUrl=http://localhost:5082
```

## Reports

After each test, an HTML file is written to:

```text
../reports/<TestName>_yyyyMMdd-HHmmss.html
```

Open that file in a browser. You get:

- Pass/Fail banner and timing
- Step-by-step table (what clicked / typed)
- **Final screenshot embedded in the HTML** (no separate screenshot folder)

## Layout

```text
Shelfwise.Selenium/
├── pom.xml
├── testng.xml
├── src/test/java/com/shelfwise/selenium/
│   ├── config/Config.java
│   ├── objectmap/ObjectMap.java      ← locators
│   ├── pages/                        ← actions
│   ├── utils/                        ← driver + HTML reporter
│   └── tests/                        ← one flow per class
└── src/test/resources/config.properties
```

## Seeded accounts

| Role | Email | Password |
|------|-------|----------|
| Member | `test@member.com` | `Member123` |
| Librarian | `test@librarian.com` | `Test123` |

## Interview talking points

- Object map keeps XPath/CSS in one place (stable locators).
- Page objects wrap clicks/typing; tests only describe the business flow.
- Visible Chrome for demos; HTML report shows every step + last page state.
- Separate from `Library.Tests` (xUnit unit tests) — this suite is E2E UI.

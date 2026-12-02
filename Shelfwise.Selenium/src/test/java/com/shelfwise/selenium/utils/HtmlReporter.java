package com.shelfwise.selenium.utils;

import com.shelfwise.selenium.config.Config;
import org.openqa.selenium.OutputType;
import org.openqa.selenium.TakesScreenshot;
import org.openqa.selenium.WebDriver;

import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Base64;
import java.util.Comparator;
import java.util.List;
import java.util.Locale;
import java.util.stream.Stream;

/**
 * One polished HTML file per test under /reports.
 * 12-hour date/time on the report; index.html lists runs with newest on top.
 */
public class HtmlReporter {

    // e.g. Nov 30, 2026 6:53:45 PM
    private static final DateTimeFormatter DISPLAY_TIME =
            DateTimeFormatter.ofPattern("MMM d, yyyy h:mm:ss a", Locale.US);

    // filename stamp so files sort by time; still readable
    // e.g. 2026-11-30_06-53-45-PM
    private static final DateTimeFormatter FILE_STAMP =
            DateTimeFormatter.ofPattern("yyyy-MM-dd_hh-mm-ss-a", Locale.US);

    private final String testName;
    private final String description;
    private final LocalDateTime startedAt = LocalDateTime.now();
    private final List<Step> steps = new ArrayList<>();
    private String finalScreenshotBase64;
    private boolean passed = true;
    private String failureMessage;

    public HtmlReporter(String testName, String description) {
        this.testName = testName;
        this.description = description;
    }

    public void step(String message) {
        steps.add(new Step(message, true, null));
    }

    public void stepFail(String message, String detail) {
        passed = false;
        failureMessage = detail != null ? detail : message;
        steps.add(new Step(message, false, detail));
    }

    public void captureFinalScreenshot(WebDriver driver) {
        try {
            byte[] bytes = ((TakesScreenshot) driver).getScreenshotAs(OutputType.BYTES);
            finalScreenshotBase64 = Base64.getEncoder().encodeToString(bytes);
        } catch (Exception e) {
            finalScreenshotBase64 = null;
            steps.add(new Step("Could not capture final screenshot: " + e.getMessage(), false, null));
        }
    }

    public void markFailed(String message) {
        passed = false;
        if (failureMessage == null) {
            failureMessage = message;
        }
    }

    public Path write() {
        try {
            Path dir = Config.reportsDir();
            Files.createDirectories(dir);

            LocalDateTime endedAt = LocalDateTime.now();
            String stamp = startedAt.format(FILE_STAMP).replace(' ', '-');
            String safeName = testName.replaceAll("[^a-zA-Z0-9-_]", "_");
            // time first → easy to scan; newest still easiest via index.html
            Path file = dir.resolve(stamp + "__" + safeName + ".html");
            Files.writeString(file, buildHtml(endedAt), StandardCharsets.UTF_8);

            writeIndex(dir);
            return file;
        } catch (Exception e) {
            throw new RuntimeException("Failed to write HTML report", e);
        }
    }

    private String buildHtml(LocalDateTime endedAt) {
        String status = passed ? "PASS" : "FAIL";
        String statusColor = passed ? "rgba(31,111,102,.95)" : "rgba(155,59,59,.95)";
        String started = startedAt.format(DISPLAY_TIME);
        String ended = endedAt.format(DISPLAY_TIME);

        StringBuilder rows = new StringBuilder();
        int n = 1;
        for (Step s : steps) {
            String badgeClass = s.ok ? "ok" : "bad";
            String badge = s.ok ? "PASS" : "FAIL";
            rows.append("<tr class=\"").append(badgeClass).append("\">")
                    .append("<td class=\"num\">").append(n++).append("</td>")
                    .append("<td>").append(esc(s.message)).append("</td>")
                    .append("<td><span class=\"badge ").append(badgeClass).append("\">").append(badge).append("</span></td>")
                    .append("</tr>\n");
            if (s.detail != null && !s.detail.isBlank()) {
                rows.append("<tr class=\"detail\"><td></td><td colspan=\"2\"><code>")
                        .append(esc(s.detail)).append("</code></td></tr>\n");
            }
        }

        String failBanner = "";
        if (!passed && failureMessage != null) {
            failBanner = "<div class=\"banner fail\">Failure: " + esc(failureMessage) + "</div>\n";
        }

        String shot;
        if (finalScreenshotBase64 != null && !finalScreenshotBase64.isBlank()) {
            shot = "<h2>Final screenshot</h2>\n"
                    + "<p class=\"muted\">Embedded in this HTML (pass or fail) — no separate image files.</p>\n"
                    + "<img alt=\"Final screenshot\" src=\"data:image/png;base64,"
                    + finalScreenshotBase64 + "\"/>\n";
        } else {
            shot = "<h2>Final screenshot</h2><p class=\"muted\">No screenshot available.</p>\n";
        }

        return """
                <!DOCTYPE html>
                <html lang="en">
                <head>
                  <meta charset="utf-8"/>
                  <meta name="viewport" content="width=device-width, initial-scale=1"/>
                  <title>%s — %s</title>
                  <style>
                    :root { --ink:#14222b; --mist:#eef3f6; --ok:#1f6f66; --bad:#9b3b3b; --line:rgba(20,34,43,.12); }
                    * { box-sizing: border-box; }
                    body { margin:0; font-family:"Segoe UI",system-ui,sans-serif; color:var(--ink);
                           background:linear-gradient(180deg,var(--mist),#f7fafb); }
                    .wrap { max-width:960px; margin:0 auto; padding:2rem 1.25rem 3rem; }
                    .hero { background:#14222b; color:#fff; border-radius:16px; padding:1.5rem 1.6rem; margin-bottom:1.25rem; }
                    .hero h1 { margin:0 0 .35rem; font-size:1.6rem; }
                    .hero p { margin:0; opacity:.85; }
                    .meta { display:flex; flex-wrap:wrap; gap:.75rem; margin-top:1rem; }
                    .pill { background:rgba(255,255,255,.12); border:1px solid rgba(255,255,255,.2);
                            border-radius:999px; padding:.35rem .8rem; font-size:.85rem; }
                    .pill.status { background:%s; border-color:transparent; font-weight:700; }
                    .card { background:#fff; border:1px solid var(--line); border-radius:14px;
                            padding:1.1rem 1.2rem; margin-bottom:1.1rem;
                            box-shadow:0 12px 30px rgba(20,34,43,.06); }
                    h2 { margin:0 0 .8rem; font-size:1.15rem; }
                    table { width:100%%; border-collapse:collapse; }
                    th,td { text-align:left; padding:.7rem .55rem; border-bottom:1px solid var(--line); vertical-align:top; }
                    th { font-size:.72rem; letter-spacing:.06em; text-transform:uppercase; color:#3a4a55; }
                    td.num { width:3rem; color:#3a4a55; }
                    .badge { display:inline-block; font-size:.72rem; font-weight:700; letter-spacing:.04em;
                             padding:.2rem .5rem; border-radius:6px; }
                    .badge.ok { background:#d7ebe8; color:var(--ok); }
                    .badge.bad { background:#f3d6d6; color:var(--bad); }
                    tr.bad td { background:rgba(155,59,59,.04); }
                    tr.detail td { background:#fafbfc; font-size:.9rem; }
                    code { white-space:pre-wrap; word-break:break-word; }
                    .banner.fail { background:#f3d6d6; color:var(--bad); border-radius:10px;
                                   padding:.85rem 1rem; margin-bottom:1rem; font-weight:600; }
                    img { width:100%%; border-radius:12px; border:1px solid var(--line); display:block; }
                    .muted { color:#3a4a55; margin-top:0; }
                    footer { margin-top:1.5rem; color:#3a4a55; font-size:.85rem; }
                    a.back { color:#9ad4cc; }
                  </style>
                </head>
                <body>
                  <div class="wrap">
                    <header class="hero">
                      <h1>%s</h1>
                      <p>%s</p>
                      <div class="meta">
                        <span class="pill status">%s</span>
                        <span class="pill">Started %s</span>
                        <span class="pill">Finished %s</span>
                        <span class="pill">Steps %d</span>
                      </div>
                      <p style="margin:.9rem 0 0;"><a class="back" href="index.html">← All runs (newest on top)</a></p>
                    </header>
                    %s
                    <section class="card">
                      <h2>Execution steps</h2>
                      <table>
                        <thead><tr><th>#</th><th>Step</th><th>Result</th></tr></thead>
                        <tbody>
                        %s
                        </tbody>
                      </table>
                    </section>
                    <section class="card">
                      %s
                    </section>
                    <footer>Shelfwise Selenium · 12-hour date/time · screenshot embedded in this file</footer>
                  </div>
                </body>
                </html>
                """.formatted(
                esc(testName), status,
                statusColor,
                esc(testName), esc(description),
                status, started, ended, steps.size(),
                failBanner,
                rows,
                shot
        );
    }

    /** Rebuild index.html — newest report first so the run you just did is on top. */
    private static void writeIndex(Path dir) throws Exception {
        List<Path> reports;
        try (Stream<Path> stream = Files.list(dir)) {
            reports = stream
                    .filter(p -> {
                        String name = p.getFileName().toString();
                        return name.endsWith(".html") && !name.equals("index.html");
                    })
                    .sorted(Comparator.comparingLong((Path p) -> p.toFile().lastModified()).reversed())
                    .toList();
        }

        String generated = LocalDateTime.now().format(DISPLAY_TIME);
        StringBuilder rows = new StringBuilder();
        int rank = 1;
        for (Path p : reports) {
            String fileName = p.getFileName().toString();
            String status = guessStatus(p);
            String statusClass = "PASS".equals(status) ? "ok" : ("FAIL".equals(status) ? "bad" : "");
            String when = LocalDateTime.ofInstant(
                            java.time.Instant.ofEpochMilli(p.toFile().lastModified()),
                            java.time.ZoneId.systemDefault())
                    .format(DISPLAY_TIME);
            String label = humanLabel(fileName);
            String newest = rank == 1 ? " <span class=\"new\">JUST NOW / NEWEST</span>" : "";

            rows.append("<tr>")
                    .append("<td>").append(rank++).append("</td>")
                    .append("<td><a href=\"").append(esc(fileName)).append("\">")
                    .append(esc(label)).append("</a>").append(newest).append("</td>")
                    .append("<td>").append(esc(when)).append("</td>")
                    .append("<td><span class=\"badge ").append(statusClass).append("\">")
                    .append(esc(status.isEmpty() ? "—" : status)).append("</span></td>")
                    .append("</tr>\n");
        }

        if (reports.isEmpty()) {
            rows.append("<tr><td colspan=\"4\">No reports yet. Run a test first.</td></tr>\n");
        }

        String html = """
                <!DOCTYPE html>
                <html lang="en">
                <head>
                  <meta charset="utf-8"/>
                  <meta name="viewport" content="width=device-width, initial-scale=1"/>
                  <title>Shelfwise Selenium — All runs</title>
                  <style>
                    :root { --ink:#14222b; --mist:#eef3f6; --ok:#1f6f66; --bad:#9b3b3b; --line:rgba(20,34,43,.12); }
                    body { margin:0; font-family:"Segoe UI",system-ui,sans-serif; color:var(--ink);
                           background:linear-gradient(180deg,var(--mist),#f7fafb); }
                    .wrap { max-width:960px; margin:0 auto; padding:2rem 1.25rem 3rem; }
                    .hero { background:#14222b; color:#fff; border-radius:16px; padding:1.5rem 1.6rem; margin-bottom:1.25rem; }
                    .hero h1 { margin:0 0 .35rem; font-size:1.6rem; }
                    .hero p { margin:0; opacity:.85; }
                    .card { background:#fff; border:1px solid var(--line); border-radius:14px; padding:1.1rem 1.2rem;
                            box-shadow:0 12px 30px rgba(20,34,43,.06); }
                    table { width:100%%; border-collapse:collapse; }
                    th,td { text-align:left; padding:.75rem .55rem; border-bottom:1px solid var(--line); }
                    th { font-size:.72rem; letter-spacing:.06em; text-transform:uppercase; color:#3a4a55; }
                    a { color:var(--ok); font-weight:600; text-decoration:none; }
                    a:hover { text-decoration:underline; }
                    .badge { display:inline-block; font-size:.72rem; font-weight:700; padding:.2rem .5rem; border-radius:6px; }
                    .badge.ok { background:#d7ebe8; color:var(--ok); }
                    .badge.bad { background:#f3d6d6; color:var(--bad); }
                    .new { margin-left:.4rem; font-size:.7rem; font-weight:700; color:#9a7b4f;
                           background:rgba(154,123,79,.15); padding:.15rem .45rem; border-radius:6px; }
                    .muted { color:#3a4a55; font-size:.9rem; }
                  </style>
                </head>
                <body>
                  <div class="wrap">
                    <header class="hero">
                      <h1>All Selenium runs</h1>
                      <p>Newest on top · times in 12-hour format · updated %s</p>
                    </header>
                    <section class="card">
                      <p class="muted">Open the top row for the test you just ran.</p>
                      <table>
                        <thead>
                          <tr><th>#</th><th>Test</th><th>When</th><th>Result</th></tr>
                        </thead>
                        <tbody>
                        %s
                        </tbody>
                      </table>
                    </section>
                  </div>
                </body>
                </html>
                """.formatted(esc(generated), rows);

        Files.writeString(dir.resolve("index.html"), html, StandardCharsets.UTF_8);
    }

    private static String humanLabel(String fileName) {
        // 2026-11-30_06-53-45-PM__memberCanSignUpAndCreateAccount.html
        String base = fileName.replace(".html", "");
        int sep = base.indexOf("__");
        if (sep > 0 && sep < base.length() - 2) {
            return base.substring(sep + 2);
        }
        // older naming: memberCanSignUp_20261128-134450.html
        return base.replaceAll("_\\d{8}-\\d{6}$", "");
    }

    private static String guessStatus(Path report) {
        try {
            String text = Files.readString(report);
            if (text.contains(">FAIL<") || text.contains("— FAIL")) {
                return "FAIL";
            }
            if (text.contains(">PASS<") || text.contains("— PASS")) {
                return "PASS";
            }
        } catch (Exception ignored) {
            // leave blank
        }
        return "";
    }

    private static String esc(String raw) {
        if (raw == null) {
            return "";
        }
        return raw.replace("&", "&amp;")
                .replace("<", "&lt;")
                .replace(">", "&gt;")
                .replace("\"", "&quot;");
    }

    private record Step(String message, boolean ok, String detail) {
    }
}

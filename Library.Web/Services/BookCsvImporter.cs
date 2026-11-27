using Library.Rules;
using Library.Web.Data;
using Library.Web.Models;

namespace Library.Web.Services;

// csv = Title,Author,ISBN,CopiesTotal — bad rows get listed, good ones get saved
public class BookCsvImporter
{
    private readonly LibraryDbContext _db;

    public BookCsvImporter(LibraryDbContext db)
    {
        _db = db;
    }

    public async Task<BookImportResult> ImportAsync(Stream csvStream)
    {
        var result = new BookImportResult();

        using var reader = new StreamReader(csvStream);
        var lineNumber = 0;
        string? line;

        while ((line = await reader.ReadLineAsync()) is not null)
        {
            lineNumber++;

            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            // skip header if it's there
            if (lineNumber == 1 && line.StartsWith("Title", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var parts = SplitCsvLine(line);
            if (parts.Length < 4)
            {
                result.Errors.Add($"Row {lineNumber}: expected 4 columns (Title,Author,ISBN,CopiesTotal).");
                continue;
            }

            var title = parts[0].Trim();
            var author = parts[1].Trim();
            var isbn = parts[2].Trim();

            if (!int.TryParse(parts[3].Trim(), out var copiesTotal))
            {
                result.Errors.Add($"Row {lineNumber}: CopiesTotal must be a whole number.");
                continue;
            }

            var validationErrors = BookValidator.Validate(title, isbn, copiesTotal, copiesTotal);
            if (validationErrors.Count > 0)
            {
                foreach (var err in validationErrors)
                {
                    result.Errors.Add($"Row {lineNumber}: {err}");
                }
                continue;
            }

            if (string.IsNullOrWhiteSpace(author))
            {
                result.Errors.Add($"Row {lineNumber}: Author is required.");
                continue;
            }

            _db.Books.Add(new Book
            {
                Title = title,
                Author = author,
                ISBN = isbn.Replace("-", "").Replace(" ", ""),
                CopiesTotal = copiesTotal,
                CopiesAvailable = copiesTotal
            });
            result.ImportedCount++;
        }

        if (result.ImportedCount > 0)
        {
            await _db.SaveChangesAsync();
        }

        return result;
    }

    // tiny csv splitter that handles quotes
    private static string[] SplitCsvLine(string line)
    {
        var values = new List<string>();
        var current = new System.Text.StringBuilder();
        var inQuotes = false;

        foreach (var ch in line)
        {
            if (ch == '"')
            {
                inQuotes = !inQuotes;
                continue;
            }

            if (ch == ',' && !inQuotes)
            {
                values.Add(current.ToString());
                current.Clear();
                continue;
            }

            current.Append(ch);
        }

        values.Add(current.ToString());
        return values.ToArray();
    }
}

public class BookImportResult
{
    public int ImportedCount { get; set; }
    public List<string> Errors { get; } = new();
}

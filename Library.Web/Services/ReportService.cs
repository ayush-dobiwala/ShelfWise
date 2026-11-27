using System.Data.Common;
using Library.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.Web.Services;

// raw sql reports for the reports page
public class ReportService
{
    private readonly LibraryDbContext _db;

    public ReportService(LibraryDbContext db)
    {
        _db = db;
    }

    public async Task<List<OverdueLoanRow>> GetOverdueLoansAsync()
    {
        const string sql = @"
SELECT l.Id AS LoanId,
       b.Title AS BookTitle,
       m.Name AS MemberName,
       l.DueDate AS DueDate,
       CAST(julianday('now') - julianday(l.DueDate) AS INTEGER) AS DaysOverdue
FROM Loans l
INNER JOIN Books b ON b.Id = l.BookId
INNER JOIN Members m ON m.Id = l.MemberId
WHERE l.ReturnDate IS NULL
  AND date(l.DueDate) < date('now')
ORDER BY l.DueDate;";

        return await ReadAsync(sql, r => new OverdueLoanRow
        {
            LoanId = r.GetInt32(0),
            BookTitle = r.GetString(1),
            MemberName = r.GetString(2),
            DueDate = r.GetDateTime(3),
            DaysOverdue = r.GetInt32(4)
        });
    }

    public async Task<List<MostBorrowedRow>> GetMostBorrowedBooksAsync()
    {
        const string sql = @"
SELECT b.Title AS BookTitle,
       b.Author AS Author,
       COUNT(l.Id) AS TimesBorrowed
FROM Books b
LEFT JOIN Loans l ON l.BookId = b.Id
GROUP BY b.Id, b.Title, b.Author
ORDER BY TimesBorrowed DESC, b.Title;";

        return await ReadAsync(sql, r => new MostBorrowedRow
        {
            BookTitle = r.GetString(0),
            Author = r.GetString(1),
            TimesBorrowed = r.GetInt32(2)
        });
    }

    public async Task<List<MemberFineRow>> GetFinesPerMemberAsync()
    {
        const string sql = @"
SELECT m.Name AS MemberName,
       m.Email AS Email,
       COALESCE(SUM(f.Amount), 0) AS TotalFines
FROM Members m
LEFT JOIN Loans l ON l.MemberId = m.Id
LEFT JOIN Fines f ON f.LoanId = l.Id
GROUP BY m.Id, m.Name, m.Email
ORDER BY TotalFines DESC, m.Name;";

        return await ReadAsync(sql, r => new MemberFineRow
        {
            MemberName = r.GetString(0),
            Email = r.GetString(1),
            TotalFines = Convert.ToDecimal(r.GetValue(2))
        });
    }

    private async Task<List<T>> ReadAsync<T>(string sql, Func<DbDataReader, T> map)
    {
        var list = new List<T>();
        var connection = _db.Database.GetDbConnection();

        await _db.Database.OpenConnectionAsync();
        try
        {
            await using var command = connection.CreateCommand();
            command.CommandText = sql;

            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(map(reader));
            }
        }
        finally
        {
            await _db.Database.CloseConnectionAsync();
        }

        return list;
    }
}

public class OverdueLoanRow
{
    public int LoanId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public string MemberName { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public int DaysOverdue { get; set; }
}

public class MostBorrowedRow
{
    public string BookTitle { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public int TimesBorrowed { get; set; }
}

public class MemberFineRow
{
    public string MemberName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal TotalFines { get; set; }
}

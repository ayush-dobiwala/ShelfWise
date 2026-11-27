using Library.Rules;
using Library.Web.Data;
using Library.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.Web.Services;

// checkout + return — due dates / fines come from the VB project
public class LoanService
{
    private readonly LibraryDbContext _db;

    public LoanService(LibraryDbContext db)
    {
        _db = db;
    }

    public async Task<LoanResult> CheckoutAsync(int bookId, int memberId, DateTime? checkoutDate = null)
    {
        var book = await _db.Books.FindAsync(bookId);
        if (book is null)
        {
            return LoanResult.Fail("Book not found.");
        }

        if (book.CopiesAvailable <= 0)
        {
            return LoanResult.Fail("No copies available to check out.");
        }

        var member = await _db.Members.FindAsync(memberId);
        if (member is null)
        {
            return LoanResult.Fail("Member not found.");
        }

        var when = (checkoutDate ?? DateTime.Today).Date;
        var dueDate = DueDateCalculator.CalculateDueDate(when);

        var loan = new Loan
        {
            BookId = book.Id,
            MemberId = member.Id,
            CheckoutDate = when,
            DueDate = dueDate,
            ReturnDate = null
        };

        book.CopiesAvailable -= 1;
        _db.Loans.Add(loan);
        await _db.SaveChangesAsync();

        return LoanResult.Ok($"Checked out '{book.Title}' to {member.Name}. Due {dueDate:yyyy-MM-dd}.", loan);
    }

    public async Task<LoanResult> ReturnAsync(int loanId, DateTime? returnDate = null)
    {
        var loan = await _db.Loans
            .Include(l => l.Book)
            .Include(l => l.Fine)
            .FirstOrDefaultAsync(l => l.Id == loanId);

        if (loan is null)
        {
            return LoanResult.Fail("Loan not found.");
        }

        if (loan.ReturnDate is not null)
        {
            return LoanResult.Fail("This loan was already returned.");
        }

        if (loan.Book is null)
        {
            return LoanResult.Fail("Book record missing for this loan.");
        }

        var when = (returnDate ?? DateTime.Today).Date;
        loan.ReturnDate = when;
        loan.Book.CopiesAvailable += 1;

        var amount = FineCalculator.CalculateFine(loan.DueDate, when);
        Fine? fine = null;

        if (amount > 0)
        {
            fine = new Fine { LoanId = loan.Id, Amount = amount };
            _db.Fines.Add(fine);
        }

        await _db.SaveChangesAsync();

        var message = amount > 0
            ? $"Returned '{loan.Book.Title}'. Late fine: {amount:C}."
            : $"Returned '{loan.Book.Title}'. No fine.";

        return LoanResult.Ok(message, loan, fine);
    }
}

public class LoanResult
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
    public Loan? Loan { get; init; }
    public Fine? Fine { get; init; }

    public static LoanResult Ok(string message, Loan? loan = null, Fine? fine = null) =>
        new() { Success = true, Message = message, Loan = loan, Fine = fine };

    public static LoanResult Fail(string message) =>
        new() { Success = false, Message = message };
}

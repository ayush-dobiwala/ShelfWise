using Library.Rules;
using Library.Web.Data;
using Library.Web.Models;
using Library.Web.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Library.Tests.Services;

// loan service tests — in-memory sqlite so we don't touch the real db
public class LoanServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly LibraryDbContext _db;
    private readonly LoanService _sut;

    public LoanServiceTests()
    {
        // keep the connection open or the in-memory db disappears
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new LibraryDbContext(options);
        _db.Database.EnsureCreated();
        _sut = new LoanService(_db);
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task Checkout_SetsDueDateUsingVbRule_AndDecrementsCopies()
    {
        var (book, member) = await SeedBookAndMemberAsync(copies: 2);
        var checkoutDate = new DateTime(2026, 2, 1);

        var result = await _sut.CheckoutAsync(book.Id, member.Id, checkoutDate);

        Assert.True(result.Success);
        Assert.NotNull(result.Loan);
        Assert.Equal(DueDateCalculator.CalculateDueDate(checkoutDate), result.Loan!.DueDate);
        Assert.Null(result.Loan.ReturnDate);

        await _db.Entry(book).ReloadAsync();
        Assert.Equal(1, book.CopiesAvailable);
    }

    [Fact]
    public async Task Checkout_WhenNoCopies_Fails()
    {
        var (book, member) = await SeedBookAndMemberAsync(copies: 0);

        var result = await _sut.CheckoutAsync(book.Id, member.Id);

        Assert.False(result.Success);
        Assert.Contains("available", result.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Checkout_UnknownBook_Fails()
    {
        var member = new Member { Name = "Pat", Email = "pat@test.com" };
        _db.Members.Add(member);
        await _db.SaveChangesAsync();

        var result = await _sut.CheckoutAsync(bookId: 999, member.Id);

        Assert.False(result.Success);
        Assert.Contains("Book not found", result.Message);
    }

    [Fact]
    public async Task Return_OnTime_NoFine_AndRestoresCopy()
    {
        var (book, member) = await SeedBookAndMemberAsync(copies: 1);
        var checkout = new DateTime(2026, 4, 1);
        var checkoutResult = await _sut.CheckoutAsync(book.Id, member.Id, checkout);
        var loanId = checkoutResult.Loan!.Id;

        var returnResult = await _sut.ReturnAsync(loanId, checkout.AddDays(14));

        Assert.True(returnResult.Success);
        Assert.Null(returnResult.Fine);

        await _db.Entry(book).ReloadAsync();
        Assert.Equal(1, book.CopiesAvailable);
        Assert.Empty(_db.Fines);
    }

    [Fact]
    public async Task Return_Late_CreatesFineUsingVbRule()
    {
        var (book, member) = await SeedBookAndMemberAsync(copies: 1);
        var checkout = new DateTime(2026, 5, 1);
        var checkoutResult = await _sut.CheckoutAsync(book.Id, member.Id, checkout);
        var loanId = checkoutResult.Loan!.Id;
        var due = checkoutResult.Loan.DueDate;

        // 10 days late → $5.00
        var returnDate = due.AddDays(10);
        var returnResult = await _sut.ReturnAsync(loanId, returnDate);

        Assert.True(returnResult.Success);
        Assert.NotNull(returnResult.Fine);
        Assert.Equal(FineCalculator.CalculateFine(due, returnDate), returnResult.Fine!.Amount);
        Assert.Equal(5.00m, returnResult.Fine.Amount);
    }

    [Fact]
    public async Task Return_AlreadyReturned_Fails()
    {
        var (book, member) = await SeedBookAndMemberAsync(copies: 1);
        var checkoutResult = await _sut.CheckoutAsync(book.Id, member.Id, new DateTime(2026, 6, 1));
        var loanId = checkoutResult.Loan!.Id;

        await _sut.ReturnAsync(loanId, new DateTime(2026, 6, 5));
        var second = await _sut.ReturnAsync(loanId, new DateTime(2026, 6, 6));

        Assert.False(second.Success);
        Assert.Contains("already returned", second.Message, StringComparison.OrdinalIgnoreCase);
    }

    private async Task<(Book Book, Member Member)> SeedBookAndMemberAsync(int copies)
    {
        var book = new Book
        {
            Title = "Test Book",
            Author = "Test Author",
            ISBN = "9780451524935",
            CopiesTotal = Math.Max(copies, 1),
            CopiesAvailable = copies
        };

        // If copies is 0, still keep CopiesTotal at least 1 for a realistic catalog row.
        if (copies == 0)
        {
            book.CopiesTotal = 1;
            book.CopiesAvailable = 0;
        }

        var member = new Member { Name = "Test Member", Email = $"member-{Guid.NewGuid():N}@test.com" };

        _db.Books.Add(book);
        _db.Members.Add(member);
        await _db.SaveChangesAsync();

        return (book, member);
    }
}

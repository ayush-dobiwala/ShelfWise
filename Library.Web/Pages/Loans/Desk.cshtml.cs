using Library.Web.Data;
using Library.Web.Models;
using Library.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Library.Web.Pages.Loans;

// checkout / return desk
[Authorize(Roles = AppRoles.Librarian)]
public class DeskModel : PageModel
{
    private readonly LibraryDbContext _db;
    private readonly LoanService _loans;

    public DeskModel(LibraryDbContext db, LoanService loans)
    {
        _db = db;
        _loans = loans;
    }

    public SelectList BookOptions { get; set; } = null!;
    public SelectList MemberOptions { get; set; } = null!;
    public List<Loan> OpenLoans { get; set; } = new();

    [BindProperty]
    public int SelectedBookId { get; set; }

    [BindProperty]
    public int SelectedMemberId { get; set; }

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task OnGetAsync()
    {
        await LoadAsync();
    }

    public async Task<IActionResult> OnPostCheckoutAsync()
    {
        var result = await _loans.CheckoutAsync(SelectedBookId, SelectedMemberId);
        StatusMessage = result.Message;
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostReturnAsync(int loanId)
    {
        var result = await _loans.ReturnAsync(loanId);
        StatusMessage = result.Message;
        return RedirectToPage();
    }

    private async Task LoadAsync()
    {
        var books = await _db.Books
            .Where(b => b.CopiesAvailable > 0)
            .OrderBy(b => b.Title)
            .ToListAsync();

        BookOptions = new SelectList(
            books.Select(b => new { b.Id, Label = $"{b.Title} ({b.CopiesAvailable} left)" }),
            "Id", "Label");

        MemberOptions = new SelectList(
            await _db.Members.OrderBy(m => m.Name).ToListAsync(),
            nameof(Member.Id), nameof(Member.Name));

        OpenLoans = await _db.Loans
            .Include(l => l.Book)
            .Include(l => l.Member)
            .Where(l => l.ReturnDate == null)
            .OrderBy(l => l.DueDate)
            .ToListAsync();
    }
}

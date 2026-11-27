using Library.Web.Data;
using Library.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Library.Web.Pages.Loans;

[Authorize(Roles = AppRoles.Librarian)]
public class OverdueModel : PageModel
{
    private readonly LibraryDbContext _db;

    public OverdueModel(LibraryDbContext db)
    {
        _db = db;
    }

    public List<Loan> OverdueLoans { get; set; } = new();

    public async Task OnGetAsync()
    {
        var today = DateTime.Today;
        OverdueLoans = await _db.Loans
            .Include(l => l.Book)
            .Include(l => l.Member)
            .Where(l => l.ReturnDate == null && l.DueDate < today)
            .OrderBy(l => l.DueDate)
            .ToListAsync();
    }
}

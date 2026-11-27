using System.Security.Claims;
using Library.Web.Data;
using Library.Web.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Library.Web.Pages;

public class IndexModel : PageModel
{
    private readonly LibraryDbContext _db;

    public IndexModel(LibraryDbContext db)
    {
        _db = db;
    }

    public int BookCount { get; set; }
    public int MemberCount { get; set; }
    public int OpenLoanCount { get; set; }
    public int OverdueCount { get; set; }
    public List<Book> RecentBooks { get; set; } = new();

    public async Task OnGetAsync()
    {
        // guests just see the landing page — no need to hit the db
        if (User.Identity?.IsAuthenticated != true)
        {
            return;
        }

        BookCount = await _db.Books.CountAsync();
        RecentBooks = await _db.Books.OrderBy(b => b.Title).Take(8).ToListAsync();

        if (User.IsInRole(AppRoles.Librarian))
        {
            MemberCount = await _db.Members.CountAsync();
            OpenLoanCount = await _db.Loans.CountAsync(l => l.ReturnDate == null);
            OverdueCount = await _db.Loans.CountAsync(l => l.ReturnDate == null && l.DueDate < DateTime.Today);
            return;
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var member = await _db.Members.FirstOrDefaultAsync(m => m.IdentityUserId == userId);
        if (member is null)
        {
            return;
        }

        OpenLoanCount = await _db.Loans.CountAsync(l => l.MemberId == member.Id && l.ReturnDate == null);
        OverdueCount = await _db.Loans.CountAsync(l =>
            l.MemberId == member.Id && l.ReturnDate == null && l.DueDate < DateTime.Today);
    }
}

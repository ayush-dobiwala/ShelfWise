using System.Security.Claims;
using Library.Web.Data;
using Library.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Library.Web.Pages.Loans;

// member sees their loans; librarian sees everyone
[Authorize]
public class MyLoansModel : PageModel
{
    private readonly LibraryDbContext _db;

    public MyLoansModel(LibraryDbContext db)
    {
        _db = db;
    }

    public List<Loan> Loans { get; set; } = new();
    public string Heading { get; set; } = "My Loans";

    public async Task OnGetAsync()
    {
        var query = _db.Loans
            .Include(l => l.Book)
            .Include(l => l.Member)
            .Include(l => l.Fine)
            .AsQueryable();

        if (User.IsInRole(AppRoles.Librarian))
        {
            Heading = "All Loans (Librarian view)";
            Loans = await query.OrderByDescending(l => l.CheckoutDate).ToListAsync();
            return;
        }

        // Member: only their own loans, matched via Identity user id.
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var member = await _db.Members.FirstOrDefaultAsync(m => m.IdentityUserId == userId);

        if (member is null)
        {
            Heading = "My Loans (no member record linked)";
            Loans = new List<Loan>();
            return;
        }

        Heading = $"Loans for {member.Name}";
        Loans = await query
            .Where(l => l.MemberId == member.Id)
            .OrderByDescending(l => l.CheckoutDate)
            .ToListAsync();
    }
}

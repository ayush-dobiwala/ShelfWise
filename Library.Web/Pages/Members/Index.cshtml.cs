using Library.Web.Data;
using Library.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Library.Web.Pages.Members;

[Authorize(Roles = AppRoles.Librarian)]
public class IndexModel : PageModel
{
    private readonly LibraryDbContext _db;

    public IndexModel(LibraryDbContext db)
    {
        _db = db;
    }

    public List<Member> Members { get; set; } = new();

    public async Task OnGetAsync()
    {
        Members = await _db.Members.OrderBy(m => m.Name).ToListAsync();
    }
}

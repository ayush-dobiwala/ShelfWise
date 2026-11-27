using Library.Web.Data;
using Library.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Library.Web.Pages.Books;

// catalog search — members + librarians
[Authorize(Roles = $"{AppRoles.Librarian},{AppRoles.Member}")]
public class IndexModel : PageModel
{
    private readonly LibraryDbContext _db;

    public IndexModel(LibraryDbContext db)
    {
        _db = db;
    }

    public List<Book> Books { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public async Task OnGetAsync()
    {
        var query = _db.Books.AsQueryable();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim();
            query = query.Where(b =>
                b.Title.Contains(term) ||
                b.Author.Contains(term) ||
                b.ISBN.Contains(term));
        }

        Books = await query.OrderBy(b => b.Title).ToListAsync();
    }
}

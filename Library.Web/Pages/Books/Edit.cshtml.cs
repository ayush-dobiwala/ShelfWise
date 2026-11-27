using Library.Rules;
using Library.Web.Data;
using Library.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Library.Web.Pages.Books;

[Authorize(Roles = AppRoles.Librarian)]
public class EditModel : PageModel
{
    private readonly LibraryDbContext _db;

    public EditModel(LibraryDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public Book Book { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book is null)
        {
            return NotFound();
        }

        Book = book;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var errors = BookValidator.Validate(Book.Title, Book.ISBN, Book.CopiesTotal, Book.CopiesAvailable);
        foreach (var error in errors)
        {
            ModelState.AddModelError(string.Empty, error);
        }

        if (string.IsNullOrWhiteSpace(Book.Author))
        {
            ModelState.AddModelError(nameof(Book.Author), "Author is required.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var existing = await _db.Books.FirstOrDefaultAsync(b => b.Id == Book.Id);
        if (existing is null)
        {
            return NotFound();
        }

        existing.Title = Book.Title.Trim();
        existing.Author = Book.Author.Trim();
        existing.ISBN = Book.ISBN.Replace("-", "").Replace(" ", "");
        existing.CopiesTotal = Book.CopiesTotal;
        existing.CopiesAvailable = Book.CopiesAvailable;

        await _db.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}

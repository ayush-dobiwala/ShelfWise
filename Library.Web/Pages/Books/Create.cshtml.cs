using Library.Rules;
using Library.Web.Data;
using Library.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.Web.Pages.Books;

[Authorize(Roles = AppRoles.Librarian)]
public class CreateModel : PageModel
{
    private readonly LibraryDbContext _db;

    public CreateModel(LibraryDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public Book Book { get; set; } = new() { CopiesTotal = 1, CopiesAvailable = 1 };

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Keep available in sync with total on create.
        Book.CopiesAvailable = Book.CopiesTotal;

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

        Book.ISBN = Book.ISBN.Replace("-", "").Replace(" ", "");
        _db.Books.Add(Book);
        await _db.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}

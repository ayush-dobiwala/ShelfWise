using Library.Web.Data;
using Library.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Library.Web.Pages.Members;

[Authorize(Roles = AppRoles.Librarian)]
public class CreateModel : PageModel
{
    private readonly LibraryDbContext _db;

    public CreateModel(LibraryDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public Member Member { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Member.Name))
        {
            ModelState.AddModelError(nameof(Member.Name), "Name is required.");
        }

        if (string.IsNullOrWhiteSpace(Member.Email))
        {
            ModelState.AddModelError(nameof(Member.Email), "Email is required.");
        }
        else if (await _db.Members.AnyAsync(m => m.Email == Member.Email.Trim()))
        {
            ModelState.AddModelError(nameof(Member.Email), "A member with this email already exists.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        Member.Name = Member.Name.Trim();
        Member.Email = Member.Email.Trim();
        _db.Members.Add(Member);
        await _db.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}

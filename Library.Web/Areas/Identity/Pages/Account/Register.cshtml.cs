using System.ComponentModel.DataAnnotations;
using Library.Web.Data;
using Library.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Library.Web.Areas.Identity.Pages.Account;

// public signup is for members only — librarians are seeded/admin-made
[AllowAnonymous]
public class RegisterModel : PageModel
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly LibraryDbContext _db;

    public RegisterModel(
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager,
        LibraryDbContext db)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _db = db;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required, Display(Name = "Full name")]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare(nameof(Password), ErrorMessage = "Passwords don't match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var email = Input.Email.Trim();

        if (await _userManager.FindByEmailAsync(email) is not null)
        {
            ModelState.AddModelError(nameof(Input.Email), "That email is already registered.");
            return Page();
        }

        var user = new IdentityUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };

        var create = await _userManager.CreateAsync(user, Input.Password);
        if (!create.Succeeded)
        {
            foreach (var error in create.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return Page();
        }

        await _userManager.AddToRoleAsync(user, AppRoles.Member);

        // reuse a member row if someone typed the same email, otherwise make a new one
        var member = await _db.Members.FirstOrDefaultAsync(m => m.Email == email);
        if (member is null)
        {
            member = new Member
            {
                Name = Input.Name.Trim(),
                Email = email,
                IdentityUserId = user.Id
            };
            _db.Members.Add(member);
        }
        else
        {
            member.Name = Input.Name.Trim();
            member.IdentityUserId = user.Id;
        }

        await _db.SaveChangesAsync();
        await _signInManager.SignInAsync(user, isPersistent: false);

        return LocalRedirect("~/");
    }
}

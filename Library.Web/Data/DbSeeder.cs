using Library.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Library.Web.Data;

// drops in starter data so the app isn't empty on first run
public static class DbSeeder
{
    public const string LibrarianEmail = "test@librarian.com";
    public const string LibrarianPassword = "Test123";
    public const string MemberEmail = "test@member.com";
    public const string MemberPassword = "Member123";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<LibraryDbContext>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        await db.Database.EnsureCreatedAsync();

        await SeedRolesAsync(roleManager);
        await SeedLibraryDataAsync(db);
        await SeedUsersAsync(db, userManager);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in new[] { AppRoles.Librarian, AppRoles.Member })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    private static async Task SeedLibraryDataAsync(LibraryDbContext db)
    {
        if (await db.Books.AnyAsync())
        {
            return;
        }

        var books = new List<Book>
        {
            new() { Title = "The Hobbit", Author = "J.R.R. Tolkien", ISBN = "9780547928227", CopiesTotal = 3, CopiesAvailable = 2 },
            new() { Title = "Pride and Prejudice", Author = "Jane Austen", ISBN = "9780141439518", CopiesTotal = 2, CopiesAvailable = 2 },
            new() { Title = "1984", Author = "George Orwell", ISBN = "9780451524935", CopiesTotal = 4, CopiesAvailable = 3 },
            new() { Title = "To Kill a Mockingbird", Author = "Harper Lee", ISBN = "9780061120084", CopiesTotal = 2, CopiesAvailable = 1 },
            new() { Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", ISBN = "9780743273565", CopiesTotal = 3, CopiesAvailable = 3 },
            new() { Title = "Dune", Author = "Frank Herbert", ISBN = "9780441172719", CopiesTotal = 3, CopiesAvailable = 3 },
            new() { Title = "Beloved", Author = "Toni Morrison", ISBN = "9781400033416", CopiesTotal = 2, CopiesAvailable = 2 },
            new() { Title = "The Catcher in the Rye", Author = "J.D. Salinger", ISBN = "9780316769488", CopiesTotal = 2, CopiesAvailable = 2 },
            new() { Title = "Brave New World", Author = "Aldous Huxley", ISBN = "9780060850524", CopiesTotal = 3, CopiesAvailable = 3 },
            new() { Title = "Jane Eyre", Author = "Charlotte Brontë", ISBN = "9780141441146", CopiesTotal = 2, CopiesAvailable = 2 },
            new() { Title = "The Name of the Wind", Author = "Patrick Rothfuss", ISBN = "9780756404741", CopiesTotal = 2, CopiesAvailable = 2 },
            new() { Title = "Project Hail Mary", Author = "Andy Weir", ISBN = "9780593135204", CopiesTotal = 4, CopiesAvailable = 4 },
            new() { Title = "Educated", Author = "Tara Westover", ISBN = "9780399590504", CopiesTotal = 2, CopiesAvailable = 2 },
            new() { Title = "Sapiens", Author = "Yuval Noah Harari", ISBN = "9780062316097", CopiesTotal = 3, CopiesAvailable = 3 },
            new() { Title = "The Midnight Library", Author = "Matt Haig", ISBN = "9780525559474", CopiesTotal = 2, CopiesAvailable = 1 },
            new() { Title = "Klara and the Sun", Author = "Kazuo Ishiguro", ISBN = "9780593318171", CopiesTotal = 2, CopiesAvailable = 2 },
            new() { Title = "Circe", Author = "Madeline Miller", ISBN = "9780316556345", CopiesTotal = 3, CopiesAvailable = 3 },
            new() { Title = "Atomic Habits", Author = "James Clear", ISBN = "9780735211292", CopiesTotal = 3, CopiesAvailable = 2 },
        };

        // random-ish patrons (only test@member.com gets a login below)
        var members = new List<Member>
        {
            new() { Name = "Jordan Lee", Email = MemberEmail },
            new() { Name = "Sam Rivera", Email = "sam.rivera@mail.test" },
            new() { Name = "Avery Chen", Email = "avery.chen@mail.test" },
            new() { Name = "Morgan Patel", Email = "morgan.patel@mail.test" },
            new() { Name = "Riley Brooks", Email = "riley.brooks@mail.test" },
            new() { Name = "Casey Nguyen", Email = "casey.nguyen@mail.test" },
            new() { Name = "Quinn Morales", Email = "quinn.morales@mail.test" },
            new() { Name = "Taylor Kim", Email = "taylor.kim@mail.test" },
        };

        db.Books.AddRange(books);
        db.Members.AddRange(members);
        await db.SaveChangesAsync();

        var today = DateTime.Today;

        db.Loans.AddRange(
            new Loan
            {
                BookId = books[0].Id,
                MemberId = members[0].Id,
                CheckoutDate = today.AddDays(-21),
                DueDate = today.AddDays(-7),
                ReturnDate = null
            },
            new Loan
            {
                BookId = books[2].Id,
                MemberId = members[1].Id,
                CheckoutDate = today.AddDays(-3),
                DueDate = today.AddDays(11),
                ReturnDate = null
            },
            new Loan
            {
                BookId = books[14].Id,
                MemberId = members[2].Id,
                CheckoutDate = today.AddDays(-10),
                DueDate = today.AddDays(4),
                ReturnDate = null
            },
            new Loan
            {
                BookId = books[17].Id,
                MemberId = members[3].Id,
                CheckoutDate = today.AddDays(-8),
                DueDate = today.AddDays(6),
                ReturnDate = null
            },
            new Loan
            {
                BookId = books[3].Id,
                MemberId = members[4].Id,
                CheckoutDate = today.AddDays(-20),
                DueDate = today.AddDays(-6),
                ReturnDate = today.AddDays(-5)
            });

        await db.SaveChangesAsync();

        var returned = await db.Loans.OrderByDescending(l => l.Id).FirstAsync(l => l.ReturnDate != null);
        db.Fines.Add(new Fine { LoanId = returned.Id, Amount = 0.50m });
        await db.SaveChangesAsync();
    }

    private static async Task SeedUsersAsync(LibraryDbContext db, UserManager<IdentityUser> userManager)
    {
        await EnsureUserAsync(userManager, LibrarianEmail, LibrarianPassword, AppRoles.Librarian);

        var memberUser = await EnsureUserAsync(userManager, MemberEmail, MemberPassword, AppRoles.Member);

        var memberRow = await db.Members.FirstOrDefaultAsync(m => m.Email == MemberEmail);
        if (memberRow is not null && memberRow.IdentityUserId != memberUser.Id)
        {
            memberRow.IdentityUserId = memberUser.Id;
            await db.SaveChangesAsync();
        }
    }

    private static async Task<IdentityUser> EnsureUserAsync(
        UserManager<IdentityUser> userManager,
        string email,
        string password,
        string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var create = await userManager.CreateAsync(user, password);
            if (!create.Succeeded)
            {
                var errors = string.Join("; ", create.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"couldn't create {email}: {errors}");
            }
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            await userManager.AddToRoleAsync(user, role);
        }

        return user;
    }
}

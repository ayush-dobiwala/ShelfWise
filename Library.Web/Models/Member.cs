namespace Library.Web.Models;

// borrower record — IdentityUserId is set when they have a login
public class Member
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? IdentityUserId { get; set; }

    public List<Loan> Loans { get; set; } = new();
}

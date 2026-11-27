namespace Library.Web.Models;

// one title in the catalog
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;

    // how many we own vs how many are on the shelf right now
    public int CopiesTotal { get; set; }
    public int CopiesAvailable { get; set; }

    public List<Loan> Loans { get; set; } = new();
}

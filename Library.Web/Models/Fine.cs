namespace Library.Web.Models;

// late fee tied to one loan
public class Fine
{
    public int Id { get; set; }
    public int LoanId { get; set; }
    public decimal Amount { get; set; }
    public Loan? Loan { get; set; }
}

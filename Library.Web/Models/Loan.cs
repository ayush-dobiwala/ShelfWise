namespace Library.Web.Models;

// a checkout — ReturnDate stays null until they bring it back
public class Loan
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public int MemberId { get; set; }
    public DateTime CheckoutDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }

    public Book? Book { get; set; }
    public Member? Member { get; set; }
    public Fine? Fine { get; set; }
}

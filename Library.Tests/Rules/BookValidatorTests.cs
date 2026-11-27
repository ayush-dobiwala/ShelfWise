using Library.Rules;

namespace Library.Tests.Rules;

public class BookValidatorTests
{
    [Fact]
    public void Validate_ValidBook_ReturnsNoErrors()
    {
        var errors = BookValidator.Validate("The Hobbit", "9780547928227", 3, 2);

        Assert.Empty(errors);
        Assert.True(BookValidator.IsValid("The Hobbit", "9780547928227", 3, 2));
    }

    [Fact]
    public void Validate_AcceptsIsbn10AndDashes()
    {
        var errors = BookValidator.Validate("Old Book", "0-306-40615-2", 1, 1);

        Assert.Empty(errors);
    }

    [Fact]
    public void Validate_MissingTitle_ReturnsError()
    {
        var errors = BookValidator.Validate("  ", "9780547928227", 1, 1);

        Assert.Contains(errors, e => e.Contains("Title", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Validate_BadIsbnLength_ReturnsError()
    {
        var errors = BookValidator.Validate("A Book", "12345", 1, 1);

        Assert.Contains(errors, e => e.Contains("ISBN", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Validate_NegativeCopies_ReturnsErrors()
    {
        var errors = BookValidator.Validate("A Book", "9780547928227", -1, -1);

        Assert.Contains(errors, e => e.Contains("Total copies", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(errors, e => e.Contains("Available copies", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Validate_AvailableGreaterThanTotal_ReturnsError()
    {
        var errors = BookValidator.Validate("A Book", "9780547928227", 1, 5);

        Assert.Contains(errors, e => e.Contains("cannot exceed", StringComparison.OrdinalIgnoreCase));
    }
}

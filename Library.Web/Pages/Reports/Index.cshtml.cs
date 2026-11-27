using Library.Web.Data;
using Library.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.Web.Pages.Reports;

[Authorize(Roles = AppRoles.Librarian)]
public class IndexModel : PageModel
{
    private readonly ReportService _reports;

    public IndexModel(ReportService reports)
    {
        _reports = reports;
    }

    public List<OverdueLoanRow> OverdueLoans { get; set; } = new();
    public List<MostBorrowedRow> MostBorrowed { get; set; } = new();
    public List<MemberFineRow> FinesPerMember { get; set; } = new();

    public async Task OnGetAsync()
    {
        OverdueLoans = await _reports.GetOverdueLoansAsync();
        MostBorrowed = await _reports.GetMostBorrowedBooksAsync();
        FinesPerMember = await _reports.GetFinesPerMemberAsync();
    }
}

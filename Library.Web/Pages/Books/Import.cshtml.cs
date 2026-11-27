using Library.Web.Data;
using Library.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.Web.Pages.Books;

[Authorize(Roles = AppRoles.Librarian)]
public class ImportModel : PageModel
{
    private readonly BookCsvImporter _importer;

    public ImportModel(BookCsvImporter importer)
    {
        _importer = importer;
    }

    [BindProperty]
    public IFormFile? CsvFile { get; set; }

    public BookImportResult? Result { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (CsvFile is null || CsvFile.Length == 0)
        {
            ModelState.AddModelError(nameof(CsvFile), "Please choose a CSV file.");
            return Page();
        }

        await using var stream = CsvFile.OpenReadStream();
        Result = await _importer.ImportAsync(stream);
        return Page();
    }
}

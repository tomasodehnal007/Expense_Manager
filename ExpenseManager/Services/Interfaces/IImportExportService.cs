using ExpenseManager.Models;

namespace ExpenseManager.Services;

public record ImportResult(int Imported, int Duplicates, int Invalid);

public interface IImportExportService
{
    Task<string> ExportToJsonAsync(int userId, TransactionType? typeFilter = null);
    Task<ImportResult> ImportAsync(string json, int userId);
}

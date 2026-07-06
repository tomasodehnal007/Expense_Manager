using System.Text.Json;
using ExpenseManager.Models;

namespace ExpenseManager.Services;

public class ImportExportService(
    ITransactionService transactionService,
    ICategoryService categoryService)
    : IImportExportService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public async Task<string> ExportToJsonAsync(int userId, TransactionType? typeFilter = null)
    {
        IEnumerable<Transaction> transactions = await transactionService.GetForUserAsync(userId);
        if (typeFilter.HasValue)
        {
            transactions = transactions.Where(t => t.Type == typeFilter.Value);
        }

        var dtos = transactions.Select(t => new TransactionDto
        {
            Amount = t.Amount,
            Date = t.Date,
            Description = t.Description,
            Notes = t.Notes,
            CategoryId = t.CategoryId,
            Type = t.Type
        });

        return JsonSerializer.Serialize(dtos, JsonOptions);
    }

    public async Task<ImportResult> ImportAsync(string json, int userId)
    {
        var dtos = JsonSerializer.Deserialize<List<TransactionDto>>(json) ?? [];
        var categories = (await categoryService.GetForUserAsync(userId)).ToList();
        var fallbackCategoryId = categories.FirstOrDefault()?.Id ?? 0;

        var existing = (await transactionService.GetForUserAsync(userId))
            .Select(t => (t.Amount, t.Date, t.Description, t.Type))
            .ToHashSet();

        var validDtos = dtos
            .Where(dto =>
                dto.Amount > 0 &&
                !string.IsNullOrWhiteSpace(dto.Description) &&
                Enum.IsDefined(typeof(TransactionType), dto.Type))
            .ToList();

        var newDtos = validDtos
            .Where(dto => !existing.Contains((dto.Amount, dto.Date, dto.Description, dto.Type)))
            .ToList();

        foreach (var dto in newDtos)
        {
            var categoryExists = categories.Any(c => c.Id == dto.CategoryId);
            await transactionService.CreateAsync(new Transaction
            {
                UserId = userId,
                Amount = dto.Amount,
                Date = dto.Date,
                Description = dto.Description,
                Notes = dto.Notes ?? string.Empty,
                CategoryId = categoryExists ? dto.CategoryId : fallbackCategoryId,
                Type = dto.Type
            });
        }

        return new ImportResult(newDtos.Count, validDtos.Count - newDtos.Count, dtos.Count - validDtos.Count);
    }
}

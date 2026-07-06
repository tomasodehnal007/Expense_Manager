namespace ExpenseManager.Services;

public interface IJsonFileService
{
    Task<string?> PickJsonAsync();
    Task<bool> SaveJsonAsync(string fileName, string json, CancellationToken cancellationToken);
}


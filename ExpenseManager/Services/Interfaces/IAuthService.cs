using ExpenseManager.Models;

namespace ExpenseManager.Services;

public interface IAuthService
{
    Task<User?> LoginAsync(string email, string password);
    Task<User> RegisterAsync(string username, string email, string password, string? phoneNumber = null);
}
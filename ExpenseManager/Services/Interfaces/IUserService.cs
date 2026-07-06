using ExpenseManager.Models;

namespace ExpenseManager.Services;

public interface IUserService
{
    Task<User> ChangeUsernameAsync(int userId, string newUsername);
    Task<User> ChangeEmailAsync(int userId, string newEmail);
    Task ChangePasswordAsync(int userId, string currentPassword, string newPassword);
    Task<User> ChangePhoneAsync(int userId, string? newPhone);
    Task DeleteAccountAsync(int userId);
}

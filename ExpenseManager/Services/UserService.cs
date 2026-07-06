using ExpenseManager.Database;
using ExpenseManager.Database.Repositories;
using ExpenseManager.Helpers;
using SQLite;

namespace ExpenseManager.Services;

public class UserService(
    IUserRepository userRepository,
    ITransactionRepository transactionRepository,
    DatabaseContext databaseContext)
    : IUserService
{
    public async Task<Models.User> ChangeUsernameAsync(int userId, string newUsername)
    {
        if (!ValidationHelper.IsValidUsername(newUsername))
        {
            throw new DomainException("Username cannot be empty.", "username");
        }

        var existing = await userRepository.GetByUsernameAsync(newUsername);
        if (existing != null && existing.Id != userId)
        {
            throw new DomainException("Username is already in use.", "username");
        }

        var user = await GetExistingUserAsync(userId);
        user.Username = newUsername;
        try
        {
            await userRepository.UpdateAsync(user);
        }
        catch (SQLiteException ex) when (ex.Result == SQLite3.Result.Constraint)
        {
            throw new DomainException("Username is already in use.", "username");
        }
        return user;
    }

    public async Task<Models.User> ChangeEmailAsync(int userId, string newEmail)
    {
        if (!ValidationHelper.IsValidEmail(newEmail))
        {
            throw new DomainException("Invalid email format.", "email");
        }

        var existing = await userRepository.GetByEmailAsync(newEmail);
        if (existing != null && existing.Id != userId)
        {
            throw new DomainException("Email is already in use.", "email");
        }

        var user = await GetExistingUserAsync(userId);
        user.Email = newEmail;
        try
        {
            await userRepository.UpdateAsync(user);
        }
        catch (SQLiteException ex) when (ex.Result == SQLite3.Result.Constraint)
        {
            throw new DomainException("Email is already in use.", "email");
        }
        return user;
    }

    public async Task ChangePasswordAsync(int userId, string currentPassword, string newPassword)
    {
        if (!ValidationHelper.IsValidPassword(newPassword))
        {
            throw new DomainException("Password must be at least 8 characters.", "newPassword");
        }

        var user = await GetExistingUserAsync(userId);

        if (!BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
        {
            throw new DomainException("Current password is incorrect.", "currentPassword");
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        await userRepository.UpdateAsync(user);
    }

    public async Task<Models.User> ChangePhoneAsync(int userId, string? newPhone)
    {
        if (newPhone != null && !ValidationHelper.IsValidPhone(newPhone))
        {
            throw new DomainException("Invalid phone number format.", "phone");
        }

        var user = await GetExistingUserAsync(userId);
        user.PhoneNumber = newPhone;
        await userRepository.UpdateAsync(user);
        return user;
    }

    public async Task DeleteAccountAsync(int userId)
    {
        await GetExistingUserAsync(userId);
        await databaseContext.Connection.RunInTransactionAsync(conn =>
        {
            conn.Execute("DELETE FROM \"Transaction\" WHERE UserId = ?", userId);
            conn.Execute("DELETE FROM User WHERE Id = ?", userId);
        });
    }

    private async Task<Models.User> GetExistingUserAsync(int userId)
    {
        var user = await userRepository.GetByIdAsync(userId);
        return user ?? throw new InvalidOperationException("User not found.");
    }
}
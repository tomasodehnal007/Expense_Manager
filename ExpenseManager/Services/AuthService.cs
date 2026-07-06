using ExpenseManager.Database.Repositories;
using ExpenseManager.Helpers;
using ExpenseManager.Models;
using SQLite;

namespace ExpenseManager.Services;

public class AuthService(IUserRepository userRepository) : IAuthService
{
    private static readonly string DummyHash = BCrypt.Net.BCrypt.HashPassword("dummy");

    public async Task<User?> LoginAsync(string email, string password)
    {
        var user = await userRepository.GetByEmailAsync(email);
        var hash = user?.PasswordHash ?? DummyHash;
        var verified = BCrypt.Net.BCrypt.Verify(password, hash);
        return verified && user != null ? user : null;
    }

    public async Task<User> RegisterAsync(string username, string email, string password, string? phoneNumber = null)
    {
        if (!ValidationHelper.IsValidUsername(username))
        {
            throw new DomainException("Username cannot be empty.", "username");
        }

        if (!ValidationHelper.IsValidEmail(email))
        {
            throw new DomainException("Invalid email format.", "email");
        }

        if (!ValidationHelper.IsValidPassword(password))
        {
            throw new DomainException("Password must be at least 8 characters.", "password");
        }

        if (phoneNumber != null && !ValidationHelper.IsValidPhone(phoneNumber))
        {
            throw new DomainException("Invalid phone number format.", "phone");
        }

        if (await userRepository.GetByEmailAsync(email) != null)
        {
            throw new DomainException("Email is already in use.", "email");
        }

        if (await userRepository.GetByUsernameAsync(username) != null)
        {
            throw new DomainException("Username is already in use.", "username");
        }

        var user = new User
        {
            Username = username,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            PhoneNumber = phoneNumber
        };

        try
        {
            await userRepository.CreateAsync(user);
        }
        catch (SQLiteException ex) when (ex.Result == SQLite3.Result.Constraint)
        {
            throw new DomainException("Email or username is already in use.");
        }
        return user;
    }
}

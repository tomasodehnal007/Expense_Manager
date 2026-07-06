using ExpenseManager.Models;

namespace ExpenseManager.Services;

public class SessionService : ISessionService
{
    public User? CurrentUser { get; private set; }
    public bool IsLoggedIn => CurrentUser != null;

    public void SetCurrentUser(User user) => CurrentUser = user;

    public void UpdateCurrentUser(User user)
    {
        if (CurrentUser == null || CurrentUser.Id != user.Id)
        {
            throw new InvalidOperationException("Cannot update a user that is not currently signed in.");
        }
        CurrentUser = user;
    }

    public void ClearCurrentUser() => CurrentUser = null;
}
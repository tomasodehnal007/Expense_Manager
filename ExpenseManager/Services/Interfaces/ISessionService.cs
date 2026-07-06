using ExpenseManager.Models;

namespace ExpenseManager.Services;

public interface ISessionService
{
    User? CurrentUser { get; }
    bool IsLoggedIn { get; }
    void SetCurrentUser(User user);
    void UpdateCurrentUser(User user);
    void ClearCurrentUser();
}

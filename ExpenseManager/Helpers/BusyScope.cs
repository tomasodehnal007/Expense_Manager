namespace ExpenseManager.Helpers;

public sealed class BusyScope : IDisposable
{
    private readonly Action<bool> _setBusy;

    public BusyScope(Action<bool> setBusy)
    {
        _setBusy = setBusy;
        _setBusy(true);
    }

    public void Dispose() => _setBusy(false);
}

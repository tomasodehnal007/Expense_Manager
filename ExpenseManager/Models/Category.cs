using SQLite;

namespace ExpenseManager.Models;

public class Category
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public bool IsDefault { get; set; }

    [Indexed]
    public int? UserId { get; set; }
}
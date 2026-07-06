using SQLite;
using ExpenseManager.Models;

namespace ExpenseManager.Database;

public class DatabaseContext(string dbPath) : IDatabaseInitializer
{
    private bool _initialized;

    public SQLiteAsyncConnection Connection { get; } = new(dbPath);

    public async Task InitializeAsync()
    {
        if (_initialized)
        {
            return;
        }
        await Connection.CreateTableAsync<User>();
        await Connection.CreateTableAsync<Category>();
        await Connection.CreateTableAsync<Transaction>();
        await Connection.ExecuteAsync("CREATE UNIQUE INDEX IF NOT EXISTS IX_User_Email ON User(Email)");
        await Connection.ExecuteAsync("CREATE UNIQUE INDEX IF NOT EXISTS IX_User_Username ON User(Username)");
        await SeedAsync();
        _initialized = true;
    }

    private async Task SeedAsync()
    {
        if (await Connection.Table<Category>().CountAsync() == 0)
        {
            await Connection.InsertAllAsync(new Category[]
            {
                new() { Name = "Food",          IsDefault = true },
                new() { Name = "Transport",     IsDefault = true },
                new() { Name = "Salary",        IsDefault = true },
                new() { Name = "Entertainment", IsDefault = true },
                new() { Name = "Health",        IsDefault = true },
                new() { Name = "Housing",       IsDefault = true },
                new() { Name = "Other",         IsDefault = true },
            });
        }

        if (await Connection.Table<User>().Where(u => u.IsAdmin).CountAsync() == 0)
        {
            await Connection.InsertAsync(new User
            {
                Username = "admin",
                Email = "admin@admin.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin"),
                IsAdmin = true
            });
        }

        if (await Connection.Table<User>().Where(u => u.Email == "demo@demo.com").CountAsync() == 0)
        {
            await Connection.InsertAsync(new User
            {
                Username = "demo",
                Email = "demo@demo.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("demo1234"),
                PhoneNumber = "+420 777 123 456"
            });
        }

        var admin = await Connection.Table<User>().Where(u => u.IsAdmin).FirstOrDefaultAsync();
        var demo  = await Connection.Table<User>().Where(u => u.Email == "demo@demo.com").FirstOrDefaultAsync();

        var food          = await Connection.Table<Category>().Where(c => c.Name == "Food").FirstOrDefaultAsync();
        var transport     = await Connection.Table<Category>().Where(c => c.Name == "Transport").FirstOrDefaultAsync();
        var salary        = await Connection.Table<Category>().Where(c => c.Name == "Salary").FirstOrDefaultAsync();
        var entertainment = await Connection.Table<Category>().Where(c => c.Name == "Entertainment").FirstOrDefaultAsync();
        var health        = await Connection.Table<Category>().Where(c => c.Name == "Health").FirstOrDefaultAsync();
        var housing       = await Connection.Table<Category>().Where(c => c.Name == "Housing").FirstOrDefaultAsync();
        var other         = await Connection.Table<Category>().Where(c => c.Name == "Other").FirstOrDefaultAsync();

        // Returns a date in the given month offset (0 = this month, -1 = last month, …) on the given day.
        // Caps at today so no future dates appear in the feed.
        DateTime D(int monthOffset, int day)
        {
            var first = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(monthOffset);
            var clamped = Math.Min(day, DateTime.DaysInMonth(first.Year, first.Month));
            var result = first.AddDays(clamped - 1);
            return result > DateTime.Today ? DateTime.Today : result;
        }

        if (admin != null && await Connection.Table<Transaction>().Where(t => t.UserId == admin.Id).CountAsync() == 0)
        {
            await Connection.InsertAllAsync(new Transaction[]
            {
                new() { UserId = admin.Id, CategoryId = salary!.Id,        Amount = 85000m, Date = D(-1, 1),  Description = "Monthly salary",        Type = TransactionType.Income  },
                new() { UserId = admin.Id, CategoryId = housing!.Id,       Amount = 22000m, Date = D(-1, 3),  Description = "Office rent",            Type = TransactionType.Expense },
                new() { UserId = admin.Id, CategoryId = food!.Id,          Amount = 1240m,  Date = D(-1, 8),  Description = "Team lunch",             Type = TransactionType.Expense },
                new() { UserId = admin.Id, CategoryId = transport!.Id,     Amount = 1800m,  Date = D(-1, 12), Description = "Business trip — fuel",   Type = TransactionType.Expense },
                new() { UserId = admin.Id, CategoryId = entertainment!.Id, Amount = 599m,   Date = D(-1, 15), Description = "Software subscription",  Type = TransactionType.Expense },
                new() { UserId = admin.Id, CategoryId = health!.Id,        Amount = 2400m,  Date = D(-1, 20), Description = "Health insurance",       Type = TransactionType.Expense },
                new() { UserId = admin.Id, CategoryId = salary!.Id,        Amount = 85000m, Date = D(0, 1),   Description = "Monthly salary",         Type = TransactionType.Income  },
                new() { UserId = admin.Id, CategoryId = housing!.Id,       Amount = 22000m, Date = D(0, 3),   Description = "Office rent",            Type = TransactionType.Expense },
                new() { UserId = admin.Id, CategoryId = food!.Id,          Amount = 890m,   Date = D(0, 5),   Description = "Team lunch",             Type = TransactionType.Expense },
            });
        }

        if (demo != null && await Connection.Table<Transaction>().Where(t => t.UserId == demo.Id).CountAsync() == 0)
        {
            await Connection.InsertAllAsync(new Transaction[]
            {
                // ── Month -5 ──────────────────────────────────────────────────
                new() { UserId = demo.Id, CategoryId = salary!.Id,        Amount = 52000m, Date = D(-5, 1),  Description = "Monthly salary",               Type = TransactionType.Income  },
                new() { UserId = demo.Id, CategoryId = housing!.Id,       Amount = 15500m, Date = D(-5, 3),  Description = "Monthly rent",                 Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = food!.Id,          Amount = 1840m,  Date = D(-5, 5),  Description = "Weekly groceries — Billa",      Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = transport!.Id,     Amount = 550m,   Date = D(-5, 8),  Description = "Monthly bus pass",             Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = health!.Id,        Amount = 380m,   Date = D(-5, 10), Description = "Vitamins and supplements",      Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = entertainment!.Id, Amount = 349m,   Date = D(-5, 12), Description = "Netflix subscription",         Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = food!.Id,          Amount = 245m,   Date = D(-5, 15), Description = "Lunch at work canteen",         Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = food!.Id,          Amount = 1230m,  Date = D(-5, 20), Description = "Weekly groceries — Kaufland",   Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = housing!.Id,       Amount = 699m,   Date = D(-5, 22), Description = "Monthly internet bill",         Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = entertainment!.Id, Amount = 420m,   Date = D(-5, 25), Description = "Cinema tickets",               Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = housing!.Id,       Amount = 1150m,  Date = D(-5, 28), Description = "Electricity bill",             Type = TransactionType.Expense },

                // ── Month -4 ──────────────────────────────────────────────────
                new() { UserId = demo.Id, CategoryId = salary!.Id,        Amount = 52000m, Date = D(-4, 1),  Description = "Monthly salary",               Type = TransactionType.Income  },
                new() { UserId = demo.Id, CategoryId = housing!.Id,       Amount = 15500m, Date = D(-4, 3),  Description = "Monthly rent",                 Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = food!.Id,          Amount = 1920m,  Date = D(-4, 4),  Description = "Weekly groceries — Kaufland",   Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = transport!.Id,     Amount = 550m,   Date = D(-4, 7),  Description = "Monthly bus pass",             Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = health!.Id,        Amount = 2800m,  Date = D(-4, 9),  Description = "Dental checkup",               Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = entertainment!.Id, Amount = 349m,   Date = D(-4, 12), Description = "Netflix subscription",         Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = salary!.Id,        Amount = 8500m,  Date = D(-4, 15), Description = "Freelance project payment",     Type = TransactionType.Income  },
                new() { UserId = demo.Id, CategoryId = food!.Id,          Amount = 680m,   Date = D(-4, 17), Description = "Dinner with friends",           Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = health!.Id,        Amount = 890m,   Date = D(-4, 21), Description = "Monthly gym membership",       Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = transport!.Id,     Amount = 1650m,  Date = D(-4, 22), Description = "Fuel — gas station",            Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = food!.Id,          Amount = 980m,   Date = D(-4, 25), Description = "Groceries — Lidl",             Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = housing!.Id,       Amount = 699m,   Date = D(-4, 26), Description = "Monthly internet bill",         Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = entertainment!.Id, Amount = 450m,   Date = D(-4, 28), Description = "Programming books",            Type = TransactionType.Expense },

                // ── Month -3 ──────────────────────────────────────────────────
                new() { UserId = demo.Id, CategoryId = salary!.Id,        Amount = 52000m, Date = D(-3, 1),  Description = "Monthly salary",               Type = TransactionType.Income  },
                new() { UserId = demo.Id, CategoryId = housing!.Id,       Amount = 15500m, Date = D(-3, 2),  Description = "Monthly rent",                 Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = food!.Id,          Amount = 2100m,  Date = D(-3, 3),  Description = "Monthly bulk shopping",         Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = transport!.Id,     Amount = 550m,   Date = D(-3, 6),  Description = "Monthly bus pass",             Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = entertainment!.Id, Amount = 349m,   Date = D(-3, 8),  Description = "Netflix subscription",         Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = other!.Id,         Amount = 899m,   Date = D(-3, 12), Description = "Mobile phone bill",            Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = health!.Id,        Amount = 890m,   Date = D(-3, 13), Description = "Monthly gym membership",       Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = food!.Id,          Amount = 1400m,  Date = D(-3, 15), Description = "Groceries — Lidl",             Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = transport!.Id,     Amount = 320m,   Date = D(-3, 16), Description = "Taxi to airport",              Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = health!.Id,        Amount = 1200m,  Date = D(-3, 18), Description = "GP visit",                     Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = food!.Id,          Amount = 550m,   Date = D(-3, 20), Description = "Business lunch",               Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = housing!.Id,       Amount = 699m,   Date = D(-3, 22), Description = "Monthly internet bill",         Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = entertainment!.Id, Amount = 1800m,  Date = D(-3, 24), Description = "Music festival tickets",       Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = housing!.Id,       Amount = 980m,   Date = D(-3, 27), Description = "Electricity bill",             Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = other!.Id,         Amount = 2400m,  Date = D(-3, 28), Description = "New work clothes",             Type = TransactionType.Expense },

                // ── Month -2 ──────────────────────────────────────────────────
                new() { UserId = demo.Id, CategoryId = salary!.Id,        Amount = 52000m, Date = D(-2, 1),  Description = "Monthly salary",               Type = TransactionType.Income  },
                new() { UserId = demo.Id, CategoryId = housing!.Id,       Amount = 15500m, Date = D(-2, 3),  Description = "Monthly rent",                 Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = food!.Id,          Amount = 1780m,  Date = D(-2, 4),  Description = "Groceries — Billa",            Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = transport!.Id,     Amount = 550m,   Date = D(-2, 6),  Description = "Monthly bus pass",             Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = health!.Id,        Amount = 890m,   Date = D(-2, 8),  Description = "Monthly gym membership",       Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = entertainment!.Id, Amount = 349m,   Date = D(-2, 9),  Description = "Netflix subscription",         Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = health!.Id,        Amount = 420m,   Date = D(-2, 11), Description = "Cold medicine — pharmacy",      Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = salary!.Id,        Amount = 12000m, Date = D(-2, 15), Description = "Side project payment",          Type = TransactionType.Income  },
                new() { UserId = demo.Id, CategoryId = food!.Id,          Amount = 890m,   Date = D(-2, 16), Description = "Birthday dinner",              Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = transport!.Id,     Amount = 1420m,  Date = D(-2, 18), Description = "Fuel — gas station",            Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = food!.Id,          Amount = 1100m,  Date = D(-2, 20), Description = "Weekly groceries",             Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = housing!.Id,       Amount = 699m,   Date = D(-2, 22), Description = "Monthly internet bill",         Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = entertainment!.Id, Amount = 449m,   Date = D(-2, 24), Description = "Spotify and Apple Music",       Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = housing!.Id,       Amount = 1050m,  Date = D(-2, 26), Description = "Electricity bill",             Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = other!.Id,         Amount = 1200m,  Date = D(-2, 28), Description = "Birthday gift for a friend",    Type = TransactionType.Expense },

                // ── Month -1 ──────────────────────────────────────────────────
                new() { UserId = demo.Id, CategoryId = salary!.Id,        Amount = 52000m, Date = D(-1, 1),  Description = "Monthly salary",               Type = TransactionType.Income  },
                new() { UserId = demo.Id, CategoryId = housing!.Id,       Amount = 15500m, Date = D(-1, 2),  Description = "Monthly rent",                 Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = food!.Id,          Amount = 2050m,  Date = D(-1, 4),  Description = "Groceries — Kaufland",          Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = transport!.Id,     Amount = 550m,   Date = D(-1, 6),  Description = "Monthly bus pass",             Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = health!.Id,        Amount = 890m,   Date = D(-1, 8),  Description = "Monthly gym membership",       Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = entertainment!.Id, Amount = 349m,   Date = D(-1, 10), Description = "Netflix subscription",         Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = health!.Id,        Amount = 1600m,  Date = D(-1, 12), Description = "Teeth cleaning — dentist",      Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = transport!.Id,     Amount = 1380m,  Date = D(-1, 16), Description = "Fuel — gas station",            Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = food!.Id,          Amount = 740m,   Date = D(-1, 18), Description = "Friday dinner out",            Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = food!.Id,          Amount = 1300m,  Date = D(-1, 19), Description = "Groceries — Lidl",             Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = housing!.Id,       Amount = 699m,   Date = D(-1, 21), Description = "Monthly internet bill",         Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = entertainment!.Id, Amount = 199m,   Date = D(-1, 23), Description = "Prime Video subscription",      Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = health!.Id,        Amount = 360m,   Date = D(-1, 24), Description = "Pharmacy",                     Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = housing!.Id,       Amount = 1220m,  Date = D(-1, 26), Description = "Electricity bill",             Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = other!.Id,         Amount = 580m,   Date = D(-1, 28), Description = "Office supplies and stationery", Type = TransactionType.Expense },

                // ── This month ────────────────────────────────────────────────
                new() { UserId = demo.Id, CategoryId = salary!.Id,        Amount = 52000m, Date = D(0, 1),  Description = "Monthly salary",               Type = TransactionType.Income  },
                new() { UserId = demo.Id, CategoryId = housing!.Id,       Amount = 15500m, Date = D(0, 2),  Description = "Monthly rent",                 Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = food!.Id,          Amount = 1650m,  Date = D(0, 3),  Description = "Groceries — Billa",            Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = transport!.Id,     Amount = 550m,   Date = D(0, 5),  Description = "Monthly bus pass",             Type = TransactionType.Expense },
                new() { UserId = demo.Id, CategoryId = entertainment!.Id, Amount = 349m,   Date = D(0, 7),  Description = "Netflix subscription",         Type = TransactionType.Expense },
            });
        }
    }
}

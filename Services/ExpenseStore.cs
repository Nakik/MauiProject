using System.Text.Json;
using CashTrackerMaui.Models;

namespace CashTrackerMaui.Services;

public sealed class ExpenseStore
{
    readonly string _filePath = Path.Combine(FileSystem.AppDataDirectory, "expenses.json");
    readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };
    readonly SemaphoreSlim _lock = new(1, 1);
    List<Expense>? _items;

    public static readonly string[] DefaultCategories =
    [
        "Food",
        "Clothing",
        "Supermarket",
        "Entertainment",
        "Transportation",
        "Bills",
        "Health",
        "Home",
        "Education",
        "Other"
    ];

    public static readonly string[] PaymentMethods =
    [
        "Cash",
        "Credit Card",
        "Debit Card",
        "Bank Transfer",
        "Digital Wallet",
        "Other"
    ];

    public event EventHandler? ExpensesChanged;

    public string StoragePath => _filePath;

    public async Task<IReadOnlyList<Expense>> GetAllAsync()
    {
        await LoadFileAsync();
        return _items!
            .OrderByDescending(item => item.SpentAt)
            .ToList();
    }

    public async Task<Expense?> GetByIdAsync(Guid id)
    {
        await LoadFileAsync();
        return _items!.FirstOrDefault(item => item.Id == id);
    }

    public Task AddAsync(decimal amount, string category, string notes, string merchant = "", string paymentMethod = "Cash", DateTime? spentAt = null)
        => AddAsync(new Expense
        {
            Amount = amount,
            Category = category,
            Notes = notes,
            Merchant = merchant,
            PaymentMethod = paymentMethod,
            SpentAt = spentAt ?? DateTime.Now,
        });

    public async Task AddAsync(Expense expense)
    {
        ValidateExpense(expense);
        await LoadFileAsync();

        _items!.Add(NormalizeExpense(expense));
        await SaveFileAsync();
        ExpensesChanged?.Invoke(this, EventArgs.Empty);
    }

    public async Task UpdateAsync(Expense expense)
    {
        ValidateExpense(expense);
        await LoadFileAsync();

        var index = _items!.FindIndex(item => item.Id == expense.Id);
        if (index < 0)
        {
            throw new InvalidOperationException("Expense not found.");
        }

        _items[index] = NormalizeExpense(expense);
        await SaveFileAsync();
        ExpensesChanged?.Invoke(this, EventArgs.Empty);
    }

    public async Task DeleteAsync(Guid expenseId)
    {
        await LoadFileAsync();
        _items!.RemoveAll(item => item.Id == expenseId);
        await SaveFileAsync();
        ExpensesChanged?.Invoke(this, EventArgs.Empty);
    }

    public async Task ClearAllAsync()
    {
        await LoadFileAsync();
        _items!.Clear();
        await SaveFileAsync();
        ExpensesChanged?.Invoke(this, EventArgs.Empty);
    }

    public async Task ReplaceAllAsync(IEnumerable<Expense> expenses)
    {
        await LoadFileAsync();
        _items = expenses
            .Select(NormalizeExpense)
            .GroupBy(item => item.Id)
            .Select(group => group.OrderByDescending(item => item.SpentAt).First())
            .OrderByDescending(item => item.SpentAt)
            .ToList();

        await SaveFileAsync();
        ExpensesChanged?.Invoke(this, EventArgs.Empty);
    }

    public async Task<string> CreateBackupFileAsync()
    {
        await LoadFileAsync();

        var backupPath = Path.Combine(FileSystem.CacheDirectory, $"cashtracker-backup-{DateTime.Now:yyyyMMdd-HHmmss}.json");
        await using var stream = File.Create(backupPath);
        await JsonSerializer.SerializeAsync(stream, _items, _jsonOptions);
        return backupPath;
    }

    public async Task<int> ImportBackupAsync(Stream stream)
    {
        var items = await JsonSerializer.DeserializeAsync<List<Expense>>(stream, _jsonOptions) ?? [];
        await ReplaceAllAsync(items);
        return items.Count;
    }

    async Task LoadFileAsync()
    {
        if (_items is not null)
        {
            return;
        }

        await _lock.WaitAsync();
        try
        {
            if (_items is not null)
            {
                return;
            }

            if (!File.Exists(_filePath))
            {
                _items = [];
                return;
            }

            try
            {
                await using var stream = File.OpenRead(_filePath);
                var payload = await JsonSerializer.DeserializeAsync<List<Expense>>(stream, _jsonOptions) ?? [];
                _items = payload.Select(NormalizeExpense).ToList();
            }
            catch (JsonException)
            {
                var backupPath = Path.Combine(FileSystem.AppDataDirectory, $"expenses-broken-{DateTime.Now:yyyyMMdd-HHmmss}.json");
                File.Move(_filePath, backupPath, true);
                _items = [];
            }
        }
        finally
        {
            _lock.Release();
        }
    }

    async Task SaveFileAsync()
    {
        await _lock.WaitAsync();
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
            await using var stream = File.Create(_filePath);
            await JsonSerializer.SerializeAsync(stream, _items, _jsonOptions);
        }
        finally
        {
            _lock.Release();
        }
    }

    static void ValidateExpense(Expense expense)
    {
        if (expense.Amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(expense.Amount), "Amount must be greater than zero.");
        }
    }

    static Expense NormalizeExpense(Expense expense)
    {
        var spentAt = expense.SpentAt == default ? DateTime.Now : expense.SpentAt;
        var category = string.IsNullOrWhiteSpace(expense.Category) ? "Other" : expense.Category.Trim();
        var paymentMethod = string.IsNullOrWhiteSpace(expense.PaymentMethod) ? "Cash" : expense.PaymentMethod.Trim();

        return new Expense
        {
            Id = expense.Id == Guid.Empty ? Guid.NewGuid() : expense.Id,
            Amount = decimal.Round(expense.Amount, 2, MidpointRounding.AwayFromZero),
            Category = category,
            Merchant = (expense.Merchant ?? string.Empty).Trim(),
            PaymentMethod = paymentMethod,
            Notes = (expense.Notes ?? string.Empty).Trim(),
            SpentAt = spentAt,
        };
    }
}

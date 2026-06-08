using System.Globalization;
using Microsoft.Maui.Storage;

namespace CashTrackerMaui.Services;

public sealed class AppSettingsService
{
    const string MonthlyBudgetKey = "monthly_budget";
    const string CurrencySymbolKey = "currency_symbol";

    public decimal MonthlyBudget
    {
        get
        {
            var raw = Preferences.Default.Get(MonthlyBudgetKey, string.Empty);
            return decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) && value >= 0
                ? value
                : 0m;
        }
        set
        {
            var safeValue = value < 0 ? 0m : value;
            Preferences.Default.Set(MonthlyBudgetKey, safeValue.ToString(CultureInfo.InvariantCulture));
        }
    }

    public string CurrencySymbol
    {
        get
        {
            var raw = Preferences.Default.Get(CurrencySymbolKey, "$").Trim();
            return string.IsNullOrWhiteSpace(raw) ? "$" : raw[..Math.Min(raw.Length, 4)];
        }
        set
        {
            var safeValue = string.IsNullOrWhiteSpace(value) ? "$" : value.Trim();
            Preferences.Default.Set(CurrencySymbolKey, safeValue[..Math.Min(safeValue.Length, 4)]);
        }
    }
}

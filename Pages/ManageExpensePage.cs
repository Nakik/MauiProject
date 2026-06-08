using System.Globalization;
using CashTrackerMaui.Models;
using CashTrackerMaui.Services;
using Microsoft.Maui.Controls.Shapes;

namespace CashTrackerMaui.Pages;

public sealed class ManageExpensePage : ContentPage
{
    static readonly Color TextColor = Color.FromArgb("#111827");
    static readonly Color SecondText = Color.FromArgb("#6B7280");
    static readonly Color MainGreen = Color.FromArgb("#126B5B");
    static readonly Color Paper = Color.FromArgb("#FFFDF8");
    static readonly Color Border = Color.FromArgb("#E6E1D6");

    readonly ExpenseStore _store;
    readonly Expense _original;
    readonly Entry _amountEntry = new() { Keyboard = Keyboard.Numeric, FontSize = 28, FontAttributes = FontAttributes.Bold };
    readonly Entry _merchantEntry = new() { Placeholder = "Merchant or place" };
    readonly Picker _categoryPicker = new() { Title = "Category" };
    readonly Picker _paymentPicker = new() { Title = "Payment method" };
    readonly Editor _notesEditor = new() { Placeholder = "Notes", AutoSize = EditorAutoSizeOption.TextChanges, MinimumHeightRequest = 100, MaxLength = 180 };
    readonly DatePicker _datePicker = new() { MaximumDate = DateTime.Today.AddDays(1) };
    readonly TimePicker _timePicker = new();
    readonly Button _saveButton;
    bool _isBusy;

    public ManageExpensePage(ExpenseStore store, Expense expense)
    {
        _store = store;
        _original = expense;
        Title = "Manage Expense";
        BackgroundColor = Color.FromArgb("#F7F3EA");

        _categoryPicker.ItemsSource = ExpenseStore.DefaultCategories;
        _paymentPicker.ItemsSource = ExpenseStore.PaymentMethods;

        _amountEntry.Text = expense.Amount.ToString("0.##", CultureInfo.InvariantCulture);
        _merchantEntry.Text = expense.Merchant;
        _categoryPicker.SelectedItem = expense.Category;
        _paymentPicker.SelectedItem = expense.PaymentMethod;
        _notesEditor.Text = expense.Notes;
        _datePicker.Date = expense.SpentAt.Date;
        _timePicker.Time = expense.SpentAt.TimeOfDay;

        _saveButton = new Button
        {
            Text = "Save Changes",
            HeightRequest = 52,
            CornerRadius = 18,
            BackgroundColor = MainGreen,
            TextColor = Colors.White,
            FontAttributes = FontAttributes.Bold,
            Command = new Command(async () => await SaveAsync()),
        };

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = new Thickness(18, 16, 18, 24),
                Spacing = 16,
                Children =
                {
                    new Label { Text = "Edit expense", FontSize = 30, FontAttributes = FontAttributes.Bold, TextColor = TextColor },
                    new Label { Text = "Update the amount, category, payment method, or saved date.", FontSize = 14, TextColor = SecondText },
                    Panel(new VerticalStackLayout
                    {
                        Spacing = 14,
                        Children =
                        {
                            new Label { Text = "Amount", FontSize = 13, TextColor = SecondText },
                            _amountEntry,
                            new Label { Text = "Merchant", FontSize = 13, TextColor = SecondText },
                            _merchantEntry,
                            new Label { Text = "Category", FontSize = 13, TextColor = SecondText },
                            _categoryPicker,
                            new Label { Text = "Payment method", FontSize = 13, TextColor = SecondText },
                            _paymentPicker,
                            new Grid
                            {
                                ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star) },
                                ColumnSpacing = 10,
                                Children =
                                {
                                    new VerticalStackLayout
                                    {
                                        Spacing = 6,
                                        Children = { new Label { Text = "Date", FontSize = 13, TextColor = SecondText }, _datePicker }
                                    }.Column(0),
                                    new VerticalStackLayout
                                    {
                                        Spacing = 6,
                                        Children = { new Label { Text = "Time", FontSize = 13, TextColor = SecondText }, _timePicker }
                                    }.Column(1),
                                }
                            },
                            new Label { Text = "Notes", FontSize = 13, TextColor = SecondText },
                            _notesEditor,
                        }
                    }),
                    _saveButton,
                    new Button
                    {
                        Text = "Delete Expense",
                        HeightRequest = 50,
                        CornerRadius = 18,
                        BackgroundColor = Color.FromArgb("#FEE2E2"),
                        TextColor = Color.FromArgb("#B91C1C"),
                        Command = new Command(async () => await DeleteAsync()),
                    }
                }
            }
        };
    }

    async Task SaveAsync()
    {
        if (_isBusy)
        {
            return;
        }

        if (!TryReadAmount(out var amount))
        {
            await DisplayAlert("Check amount", "Enter a valid amount greater than zero.", "OK");
            return;
        }

        try
        {
            _isBusy = true;
            _saveButton.IsEnabled = false;
            _saveButton.Text = "Saving...";

            await _store.UpdateAsync(new Expense
            {
                Id = _original.Id,
                Amount = amount,
                Merchant = _merchantEntry.Text ?? string.Empty,
                Category = _categoryPicker.SelectedItem?.ToString() ?? "Other",
                PaymentMethod = _paymentPicker.SelectedItem?.ToString() ?? "Cash",
                Notes = _notesEditor.Text ?? string.Empty,
                SpentAt = _datePicker.Date.Date.Add(_timePicker.Time),
            });
        }
        finally
        {
            _isBusy = false;
            _saveButton.IsEnabled = true;
            _saveButton.Text = "Save Changes";
        }

        await DisplayAlert("Updated", "The expense was updated.", "OK");
        await Navigation.PopAsync();
    }

    async Task DeleteAsync()
    {
        if (_isBusy)
        {
            return;
        }

        var confirm = await DisplayAlert("Delete expense", "Remove this expense permanently?", "Delete", "Cancel");
        if (!confirm)
        {
            return;
        }

        await _store.DeleteAsync(_original.Id);
        await Navigation.PopAsync();
    }

    bool TryReadAmount(out decimal amount)
    {
        var text = (_amountEntry.Text ?? string.Empty).Trim();
        return decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out amount) && amount > 0
            || decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out amount) && amount > 0;
    }

    static Border Panel(View content) => new()
    {
        StrokeThickness = 1,
        Stroke = Border,
        BackgroundColor = Paper,
        Padding = new Thickness(16),
        StrokeShape = new RoundRectangle { CornerRadius = 18 },
        Content = content,
        Shadow = new Shadow
        {
            Brush = Brush.Black,
            Offset = new Point(0, 4),
            Radius = 10,
            Opacity = 0.08f,
        },
    };
}

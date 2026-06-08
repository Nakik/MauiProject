using System.Globalization;
using CashTrackerMaui.Services;
using Microsoft.Maui.Controls.Shapes;

namespace CashTrackerMaui.Pages;

public sealed class AddExpensePage : ContentPage
{
    static readonly Color TextColor = Color.FromArgb("#111827");
    static readonly Color SecondText = Color.FromArgb("#6B7280");
    static readonly Color MainGreen = Color.FromArgb("#126B5B");
    static readonly Color Paper = Color.FromArgb("#FFFDF8");
    static readonly Color Border = Color.FromArgb("#E6E1D6");

    readonly ExpenseStore _store;
    readonly Button _saveButton;
    bool _isSaving;

    readonly Entry _amountEntry = new()
    {
        Placeholder = "0.00",
        Keyboard = Keyboard.Numeric,
        FontSize = 34,
        FontAttributes = FontAttributes.Bold,
        TextColor = TextColor
    };

    readonly Entry _merchantEntry = new() { Placeholder = "Merchant or place" };
    readonly Picker _categoryPicker = new() { Title = "Choose category" };
    readonly Picker _paymentPicker = new() { Title = "Payment method" };
    readonly Editor _notesEditor = new()
    {
        Placeholder = "Notes or description",
        AutoSize = EditorAutoSizeOption.TextChanges,
        MinimumHeightRequest = 110,
        MaxLength = 180
    };
    readonly DatePicker _datePicker = new() { MaximumDate = DateTime.Today.AddDays(1) };
    readonly TimePicker _timePicker = new();
    readonly Label _dateLabel = new() { FontSize = 13, TextColor = SecondText };

    public AddExpensePage(ExpenseStore store)
    {
        _store = store;
        Title = "Add Expense";
        BackgroundColor = Color.FromArgb("#F7F3EA");

        _categoryPicker.ItemsSource = ExpenseStore.DefaultCategories;
        _categoryPicker.SelectedItem = "Food";
        _paymentPicker.ItemsSource = ExpenseStore.PaymentMethods;
        _paymentPicker.SelectedItem = "Cash";

        _saveButton = new Button
        {
            Text = "Save expense",
            HeightRequest = 54,
            CornerRadius = 18,
            FontAttributes = FontAttributes.Bold,
            BackgroundColor = MainGreen,
            TextColor = Colors.White,
            Command = new Command(async () => await AddExpenseAsync())
        };

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = new Thickness(18, 16, 18, 24),
                Spacing = 16,
                Children =
                {
                    new Label { Text = "New expense", FontSize = 30, FontAttributes = FontAttributes.Bold, TextColor = TextColor },
                    new Label { Text = "Add the amount, category, merchant, and payment method.", FontSize = 14, TextColor = SecondText },
                    QuickTemplates(),
                    Panel(new VerticalStackLayout
                    {
                        Spacing = 16,
                        Children =
                        {
                            new Label { Text = "Amount spent", FontSize = 14, TextColor = SecondText },
                            _amountEntry,
                            new BoxView { HeightRequest = 1, Color = Border },
                            new Label { Text = "Merchant", FontSize = 14, TextColor = SecondText },
                            _merchantEntry,
                            new Label { Text = "Category", FontSize = 14, TextColor = SecondText },
                            _categoryPicker,
                            new Label { Text = "Payment method", FontSize = 14, TextColor = SecondText },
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
                                        Children = { new Label { Text = "Date", FontSize = 14, TextColor = SecondText }, _datePicker }
                                    }.Column(0),
                                    new VerticalStackLayout
                                    {
                                        Spacing = 6,
                                        Children = { new Label { Text = "Time", FontSize = 14, TextColor = SecondText }, _timePicker }
                                    }.Column(1),
                                }
                            },
                            new Label { Text = "Notes", FontSize = 14, TextColor = SecondText },
                            _notesEditor,
                            _dateLabel
                        }
                    }),
                    _saveButton
                }
            }
        };
    }

    View QuickTemplates() => Panel(new VerticalStackLayout
    {
        Spacing = 12,
        Children =
        {
            new Label { Text = "Templates", FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = TextColor },
            new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Star)
                },
                ColumnSpacing = 8,
                Children =
                {
                    TemplateButton("Coffee", "12", "Food", "Cafe", "Cash").Column(0),
                    TemplateButton("Bus", "8", "Transportation", "Transit", "Digital Wallet").Column(1),
                    TemplateButton("Groceries", "90", "Supermarket", "Market", "Credit Card").Column(2)
                }
            }
        }
    });

    protected override void OnAppearing()
    {
        base.OnAppearing();
        var now = DateTime.Now;
        _datePicker.Date = now.Date;
        _timePicker.Time = now.TimeOfDay;
        _dateLabel.Text = $"Default save time: {now:MMM d, yyyy HH:mm}";
    }

    async Task AddExpenseAsync()
    {
        if (_isSaving)
        {
            return;
        }

        if (!TryReadAmount(out var amount))
        {
            await DisplayAlert("Check amount", "Enter a spending amount greater than zero.", "OK");
            return;
        }

        try
        {
            _isSaving = true;
            _saveButton.IsEnabled = false;
            _saveButton.Text = "Saving...";

            var category = _categoryPicker.SelectedItem?.ToString() ?? "Other";
            var paymentMethod = _paymentPicker.SelectedItem?.ToString() ?? "Cash";
            var spentAt = _datePicker.Date.Date.Add(_timePicker.Time);

            await _store.AddAsync(
                amount,
                category,
                _notesEditor.Text ?? string.Empty,
                _merchantEntry.Text ?? string.Empty,
                paymentMethod,
                spentAt);
        }
        finally
        {
            _isSaving = false;
            _saveButton.IsEnabled = true;
            _saveButton.Text = "Save expense";
        }

        _amountEntry.Text = string.Empty;
        _merchantEntry.Text = string.Empty;
        _notesEditor.Text = string.Empty;
        _categoryPicker.SelectedItem = "Food";
        _paymentPicker.SelectedItem = "Cash";

        await DisplayAlert("Saved", "Your expense was added.", "OK");
        await Shell.Current.GoToAsync("//DashboardPage");
    }

    bool TryReadAmount(out decimal amount)
    {
        var text = (_amountEntry.Text ?? string.Empty).Trim();
        return decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out amount) && amount > 0
            || decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out amount) && amount > 0;
    }

    Button TemplateButton(string note, string amount, string category, string merchant, string paymentMethod) => new()
    {
        Text = note,
        CornerRadius = 14,
        FontSize = 12,
        BackgroundColor = Color.FromArgb("#F3EEE3"),
        TextColor = TextColor,
        Command = new Command(() =>
        {
            _amountEntry.Text = amount;
            _categoryPicker.SelectedItem = category;
            _merchantEntry.Text = merchant;
            _paymentPicker.SelectedItem = paymentMethod;
            _notesEditor.Text = note;
        })
    };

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
            Opacity = 0.08f
        }
    };
}

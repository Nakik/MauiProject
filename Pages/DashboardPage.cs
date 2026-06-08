using CashTrackerMaui.Models;
using CashTrackerMaui.Services;
using CashTrackerMaui.Views;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Layouts;

namespace CashTrackerMaui.Pages;

public sealed class DashboardPage : ContentPage
{
    static readonly Color TextColor = Color.FromArgb("#111827");
    static readonly Color SecondText = Color.FromArgb("#6B7280");
    static readonly Color MainGreen = Color.FromArgb("#126B5B");
    static readonly Color LightGreen = Color.FromArgb("#E4F1EC");
    static readonly Color Paper = Color.FromArgb("#FFFDF8");
    static readonly Color Border = Color.FromArgb("#E6E1D6");

    readonly ExpenseStore _store;
    readonly WeatherService _weather;
    readonly AppSettingsService _settings;
    readonly Label _todayValue = MoneyLabel();
    readonly Label _weekValue = MoneyLabel();
    readonly Label _monthValue = MoneyLabel();
    readonly Label _yearValue = MoneyLabel();
    readonly Label _totalValue = new() { FontSize = 38, FontAttributes = FontAttributes.Bold, TextColor = TextColor };
    readonly Label _filterText = new() { FontSize = 13, TextColor = SecondText };
    readonly Label _budgetText = new() { FontSize = 14, TextColor = SecondText };
    readonly Label _insightTitle = new() { FontSize = 20, FontAttributes = FontAttributes.Bold, TextColor = TextColor };
    readonly Label _insightBody = new() { FontSize = 13, TextColor = SecondText };
    readonly Picker _periodPicker = new() { Title = "Period" };
    readonly FlexLayout _categoryButtons = new() { Wrap = FlexWrap.Wrap, Direction = FlexDirection.Row };
    readonly SpendingChartView _chart = new();
    readonly VerticalStackLayout _recentList = new() { Spacing = 10 };
    readonly Label _weatherTemp = new() { FontSize = 30, FontAttributes = FontAttributes.Bold, TextColor = TextColor };
    readonly Label _weatherText = new() { FontSize = 14, TextColor = SecondText };
    readonly ProgressBar _budgetProgress = new() { ProgressColor = MainGreen, BackgroundColor = Color.FromArgb("#D8E6E1"), HeightRequest = 8 };
    readonly HashSet<string> _chosenCategories = [];

    List<Expense> _expenses = [];
    string _period = "This month";

    public DashboardPage(ExpenseStore store, WeatherService weather, AppSettingsService settings)
    {
        _store = store;
        _weather = weather;
        _settings = settings;
        Title = "Dashboard";
        BackgroundColor = Color.FromArgb("#F7F3EA");

        _periodPicker.ItemsSource = new[] { "Today", "This week", "This month", "This year", "All time" };
        _periodPicker.SelectedItem = _period;
        _periodPicker.SelectedIndexChanged += (_, _) =>
        {
            _period = _periodPicker.SelectedItem?.ToString() ?? "This month";
            RefreshScreen();
        };

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = new Thickness(18, 12, 18, 24),
                Spacing = 16,
                Children =
                {
                    TopArea(),
                    MainTotalBox(),
                    BudgetBox(),
                    WeatherBox(),
                    PeriodBoxes(),
                    QuickActionBox(),
                    CategoryBox(),
                    new Label { Text = "Spending by category", FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = TextColor },
                    _chart,
                    InsightsBox(),
                    LastExpensesBox()
                }
            }
        };

        _store.ExpensesChanged += async (_, _) => await LoadExpensesAsync();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadExpensesAsync();
        await LoadWeatherAsync();
    }

    async Task LoadExpensesAsync()
    {
        _expenses = (await _store.GetAllAsync()).ToList();
        RefreshScreen();
    }

    View TopArea() => new Grid
    {
        ColumnDefinitions =
        {
            new ColumnDefinition(GridLength.Star),
            new ColumnDefinition(GridLength.Auto),
            new ColumnDefinition(GridLength.Auto),
        },
        ColumnSpacing = 10,
        Children =
        {
            new VerticalStackLayout
            {
                Spacing = 2,
                Children =
                {
                    new Label { Text = "Cash Tracker", FontSize = 30, FontAttributes = FontAttributes.Bold, TextColor = TextColor },
                    new Label { Text = $"Updated {DateTime.Now:MMM d, HH:mm}", FontSize = 14, TextColor = SecondText }
                }
            },
            new Button
            {
                Text = "Reports",
                Padding = new Thickness(14, 8),
                CornerRadius = 16,
                BackgroundColor = Color.FromArgb("#F3EEE3"),
                TextColor = TextColor,
                Command = new Command(async () => await Shell.Current.GoToAsync("//ReportsPage")),
            }.Column(1),
            new Button
            {
                Text = "+",
                WidthRequest = 48,
                HeightRequest = 48,
                CornerRadius = 24,
                FontSize = 24,
                BackgroundColor = MainGreen,
                TextColor = Colors.White,
                Command = new Command(async () => await Shell.Current.GoToAsync("//AddExpensePage"))
            }.Column(2)
        }
    };

    View MainTotalBox() => Panel(new VerticalStackLayout
    {
        Spacing = 10,
        Children =
        {
            new Label { Text = "Current total", FontSize = 14, TextColor = SecondText },
            _totalValue,
            _filterText,
            _periodPicker
        }
    });

    View BudgetBox() => Panel(new VerticalStackLayout
    {
        Spacing = 10,
        Children =
        {
            new Grid
            {
                ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) },
                Children =
                {
                    new Label { Text = "Monthly budget", FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = TextColor },
                    new Button
                    {
                        Text = "Set budget",
                        Padding = new Thickness(14, 6),
                        CornerRadius = 14,
                        BackgroundColor = LightGreen,
                        TextColor = MainGreen,
                        Command = new Command(async () => await Shell.Current.GoToAsync("//SettingsPage")),
                    }.Column(1)
                }
            },
            _budgetText,
            _budgetProgress
        }
    });

    View WeatherBox() => Panel(new Grid
    {
        ColumnDefinitions =
        {
            new ColumnDefinition(GridLength.Star),
            new ColumnDefinition(GridLength.Auto)
        },
        Children =
        {
            new VerticalStackLayout
            {
                Spacing = 4,
                Children =
                {
                    new Label { Text = "Area weather", FontSize = 14, TextColor = SecondText },
                    _weatherTemp,
                    _weatherText
                }
            },
            new Button
            {
                Text = "Refresh",
                CornerRadius = 16,
                BackgroundColor = LightGreen,
                TextColor = MainGreen,
                Command = new Command(async () => await LoadWeatherAsync())
            }.Column(1)
        }
    });

    View QuickActionBox() => Panel(new VerticalStackLayout
    {
        Spacing = 12,
        Children =
        {
            new Label { Text = "Quick add", FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = TextColor },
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
                    QuickButton("$10 Food", 10, "Food", "Coffee stop").Column(0),
                    QuickButton("$25 Transport", 25, "Transportation", "Taxi or ride").Column(1),
                    QuickButton("$50 Bills", 50, "Bills", "Quick bill").Column(2)
                }
            }
        }
    });

    View PeriodBoxes() => new Grid
    {
        ColumnDefinitions =
        {
            new ColumnDefinition(GridLength.Star),
            new ColumnDefinition(GridLength.Star)
        },
        RowDefinitions =
        {
            new RowDefinition(GridLength.Auto),
            new RowDefinition(GridLength.Auto)
        },
        RowSpacing = 12,
        ColumnSpacing = 12,
        Children =
        {
            SmallTotal("Today", _todayValue).Row(0).Column(0),
            SmallTotal("Week", _weekValue).Row(0).Column(1),
            SmallTotal("Month", _monthValue).Row(1).Column(0),
            SmallTotal("Year", _yearValue).Row(1).Column(1)
        }
    };

    View CategoryBox() => Panel(new VerticalStackLayout
    {
        Spacing = 12,
        Children =
        {
            new Grid
            {
                ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) },
                Children =
                {
                    new Label { Text = "Categories", FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = TextColor },
                    new Button
                    {
                        Text = "Reset",
                        Padding = new Thickness(14, 6),
                        CornerRadius = 14,
                        BackgroundColor = LightGreen,
                        TextColor = MainGreen,
                        Command = new Command(() =>
                        {
                            _chosenCategories.Clear();
                            RefreshScreen();
                        })
                    }.Column(1)
                }
            },
            _categoryButtons
        }
    });

    View InsightsBox() => Panel(new VerticalStackLayout
    {
        Spacing = 8,
        Children =
        {
            new Label { Text = "Insights", FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = TextColor },
            _insightTitle,
            _insightBody
        }
    });

    View LastExpensesBox() => Panel(new VerticalStackLayout
    {
        Spacing = 12,
        Children =
        {
            new Label { Text = "Recent expenses", FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = TextColor },
            _recentList
        }
    });

    void RefreshScreen()
    {
        var now = DateTime.Now;
        _todayValue.Text = Money(_expenses.Where(item => item.SpentAt.Date == now.Date).Sum(item => item.Amount));
        _weekValue.Text = Money(_expenses.Where(item => item.SpentAt >= MondayMorning(now)).Sum(item => item.Amount));
        _monthValue.Text = Money(_expenses.Where(item => item.SpentAt.Year == now.Year && item.SpentAt.Month == now.Month).Sum(item => item.Amount));
        _yearValue.Text = Money(_expenses.Where(item => item.SpentAt.Year == now.Year).Sum(item => item.Amount));

        FillCategories();

        var visibleExpenses = ExpensesForCurrentFilter().ToList();
        _totalValue.Text = Money(visibleExpenses.Sum(item => item.Amount));
        _filterText.Text = _chosenCategories.Count == 0
            ? "All categories included"
            : $"Filtered by {string.Join(" + ", _chosenCategories.OrderBy(category => category))}";

        UpdateBudget(now);
        UpdateInsights(visibleExpenses);
        _chart.SetExpenses(visibleExpenses);
        FillRecentList(visibleExpenses);
    }

    async Task LoadWeatherAsync()
    {
        _weatherTemp.Text = "...";
        _weatherText.Text = "Checking your area";

        try
        {
            var weather = await _weather.GetLocalWeatherAsync();
            _weatherTemp.Text = $"{weather.Temperature:0}°C";
            _weatherText.Text = $"{weather.Summary}, wind {weather.WindSpeed:0} km/h | {weather.Place}";
        }
        catch
        {
            _weatherTemp.Text = "--";
            _weatherText.Text = "Weather is not available right now";
        }
    }

    void UpdateBudget(DateTime now)
    {
        var monthlyBudget = _settings.MonthlyBudget;
        var monthSpend = _expenses
            .Where(item => item.SpentAt.Year == now.Year && item.SpentAt.Month == now.Month)
            .Sum(item => item.Amount);

        if (monthlyBudget <= 0)
        {
            _budgetText.Text = "No monthly budget is set yet. Open Settings to add one.";
            _budgetProgress.Progress = 0;
            return;
        }

        var ratio = Math.Min(1, (double)(monthSpend / monthlyBudget));
        var left = monthlyBudget - monthSpend;
        _budgetProgress.Progress = ratio;
        _budgetText.Text = left >= 0
            ? $"{Money(monthSpend)} used out of {Money(monthlyBudget)} | {Money(left)} left"
            : $"{Money(monthSpend)} used out of {Money(monthlyBudget)} | over by {Money(Math.Abs(left))}";
    }

    void UpdateInsights(IReadOnlyList<Expense> visibleExpenses)
    {
        if (visibleExpenses.Count == 0)
        {
            _insightTitle.Text = "No data in this view";
            _insightBody.Text = "Try another period or add expenses to unlock spending patterns.";
            return;
        }

        var topCategory = visibleExpenses
            .GroupBy(item => item.Category)
            .Select(group => new { Category = group.Key, Total = group.Sum(item => item.Amount) })
            .OrderByDescending(group => group.Total)
            .First();
        var biggestExpense = visibleExpenses.OrderByDescending(item => item.Amount).First();
        var average = visibleExpenses.Average(item => item.Amount);

        _insightTitle.Text = $"{topCategory.Category} is leading";
        _insightBody.Text = $"{topCategory.Category} accounts for {Money(topCategory.Total)} in the current view. Average expense is {Money((decimal)average)}. Biggest payment: {Money(biggestExpense.Amount)}{(string.IsNullOrWhiteSpace(biggestExpense.Merchant) ? string.Empty : $" at {biggestExpense.Merchant}")}.";
    }

    Button QuickButton(string text, decimal amount, string category, string note) => new()
    {
        Text = text,
        CornerRadius = 16,
        Padding = new Thickness(6, 8),
        FontSize = 12,
        BackgroundColor = Color.FromArgb("#F3EEE3"),
        TextColor = TextColor,
        Command = new Command(async () => await _store.AddAsync(amount, category, note))
    };

    IEnumerable<Expense> ExpensesForCurrentFilter()
    {
        var now = DateTime.Now;
        IEnumerable<Expense> query = _expenses;

        query = _period switch
        {
            "Today" => query.Where(item => item.SpentAt.Date == now.Date),
            "This week" => query.Where(item => item.SpentAt >= MondayMorning(now)),
            "This month" => query.Where(item => item.SpentAt.Year == now.Year && item.SpentAt.Month == now.Month),
            "This year" => query.Where(item => item.SpentAt.Year == now.Year),
            _ => query
        };

        if (_chosenCategories.Count > 0)
        {
            query = query.Where(item => _chosenCategories.Contains(item.Category));
        }

        return query.OrderByDescending(item => item.SpentAt);
    }

    void FillCategories()
    {
        _categoryButtons.Children.Clear();

        foreach (var category in ExpenseStore.DefaultCategories)
        {
            var selected = _chosenCategories.Contains(category);
            _categoryButtons.Children.Add(new Button
            {
                Text = category,
                CornerRadius = 18,
                Padding = new Thickness(12, 7),
                Margin = new Thickness(0, 0, 8, 8),
                BackgroundColor = selected ? MainGreen : Paper,
                BorderColor = selected ? MainGreen : Border,
                BorderWidth = 1,
                TextColor = selected ? Colors.White : Color.FromArgb("#374151"),
                Command = new Command(() =>
                {
                    if (!_chosenCategories.Add(category))
                    {
                        _chosenCategories.Remove(category);
                    }

                    RefreshScreen();
                })
            });
        }
    }

    void FillRecentList(IReadOnlyList<Expense> expenses)
    {
        _recentList.Children.Clear();

        if (expenses.Count == 0)
        {
            _recentList.Children.Add(new Label
            {
                Text = "No expenses match this view.",
                FontSize = 14,
                TextColor = SecondText
            });
            return;
        }

        foreach (var expense in expenses.Take(10))
        {
            var subtitleParts = new List<string>();
            if (!string.IsNullOrWhiteSpace(expense.Merchant))
            {
                subtitleParts.Add(expense.Merchant);
            }

            subtitleParts.Add(expense.PaymentMethod);

            if (!string.IsNullOrWhiteSpace(expense.Notes))
            {
                subtitleParts.Add(expense.Notes);
            }

            subtitleParts.Add(expense.SpentAt.ToString("MMM d, HH:mm"));
            var subtitle = string.Join(" | ", subtitleParts);

            _recentList.Children.Add(Panel(new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Auto),
                },
                ColumnSpacing = 10,
                Children =
                {
                    new VerticalStackLayout
                    {
                        Spacing = 3,
                        Children =
                        {
                            new Label { Text = expense.Category, FontSize = 15, FontAttributes = FontAttributes.Bold, TextColor = TextColor },
                            new Label { Text = subtitle, FontSize = 12, TextColor = SecondText }
                        }
                    },
                    new VerticalStackLayout
                    {
                        Spacing = 6,
                        HorizontalOptions = LayoutOptions.End,
                        Children =
                        {
                            new Label
                            {
                                Text = Money(expense.Amount),
                                FontSize = 16,
                                FontAttributes = FontAttributes.Bold,
                                TextColor = MainGreen,
                                HorizontalTextAlignment = TextAlignment.End,
                            },
                            new Button
                            {
                                Text = "Manage",
                                Padding = new Thickness(10, 4),
                                CornerRadius = 12,
                                FontSize = 12,
                                BackgroundColor = LightGreen,
                                TextColor = MainGreen,
                                Command = new Command(async () => await Shell.Current.Navigation.PushAsync(new ManageExpensePage(_store, expense)))
                            }
                        }
                    }.Column(1)
                }
            }));
        }
    }

    string Money(decimal amount) => $"{_settings.CurrencySymbol}{amount:0.##}";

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

    static Border SmallTotal(string title, Label value) => Panel(new VerticalStackLayout
    {
        Spacing = 6,
        Children =
        {
            new Label { Text = title, FontSize = 13, TextColor = SecondText },
            value
        }
    });

    static Label MoneyLabel() => new()
    {
        FontSize = 24,
        FontAttributes = FontAttributes.Bold,
        TextColor = TextColor
    };

    static DateTime MondayMorning(DateTime now)
    {
        var diff = ((int)now.DayOfWeek + 6) % 7;
        return now.Date.AddDays(-diff);
    }
}

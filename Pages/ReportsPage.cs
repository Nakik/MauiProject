using CashTrackerMaui.Models;
using CashTrackerMaui.Services;
using CashTrackerMaui.Views;
using Microsoft.Maui.Controls.Shapes;

namespace CashTrackerMaui.Pages;

public sealed class ReportsPage : ContentPage
{
    static readonly Color TextColor = Color.FromArgb("#111827");
    static readonly Color SecondText = Color.FromArgb("#6B7280");
    static readonly Color MainGreen = Color.FromArgb("#126B5B");
    static readonly Color Paper = Color.FromArgb("#FFFDF8");
    static readonly Color Border = Color.FromArgb("#E6E1D6");

    readonly ExpenseStore _store;
    readonly AppSettingsService _settings;
    readonly Label _averageValue = StatValue();
    readonly Label _largestValue = StatValue();
    readonly Label _topCategoryValue = StatValue();
    readonly Label _daysTrackedValue = StatValue();
    readonly SpendingChartView _chart = new();
    readonly VerticalStackLayout _categoryRankingLayout = new() { Spacing = 10 };
    readonly VerticalStackLayout _monthlyHistoryLayout = new() { Spacing = 10 };

    public ReportsPage(ExpenseStore store, AppSettingsService settings)
    {
        _store = store;
        _settings = settings;
        Title = "Reports";
        BackgroundColor = Color.FromArgb("#F7F3EA");

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = new Thickness(18, 16, 18, 24),
                Spacing = 16,
                Children =
                {
                    new Label { Text = "Reports", FontSize = 30, FontAttributes = FontAttributes.Bold, TextColor = TextColor },
                    new Label { Text = "See patterns, strongest categories, and month-by-month movement.", FontSize = 14, TextColor = SecondText },
                    SummaryGrid(),
                    Panel(new VerticalStackLayout
                    {
                        Spacing = 12,
                        Children =
                        {
                            new Label { Text = "Category totals", FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = TextColor },
                            _chart
                        }
                    }),
                    Panel(new VerticalStackLayout
                    {
                        Spacing = 12,
                        Children =
                        {
                            new Label { Text = "Category ranking", FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = TextColor },
                            _categoryRankingLayout
                        }
                    }),
                    Panel(new VerticalStackLayout
                    {
                        Spacing = 12,
                        Children =
                        {
                            new Label { Text = "Last 6 months", FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = TextColor },
                            _monthlyHistoryLayout
                        }
                    })
                }
            }
        };

        _store.ExpensesChanged += async (_, _) => await LoadAsync();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    async Task LoadAsync()
    {
        var expenses = (await _store.GetAllAsync()).ToList();
        _chart.SetExpenses(expenses);

        if (expenses.Count == 0)
        {
            _averageValue.Text = "--";
            _largestValue.Text = "--";
            _topCategoryValue.Text = "--";
            _daysTrackedValue.Text = "0";
            FillEmpty(_categoryRankingLayout, "Add expenses to build a ranking.");
            FillEmpty(_monthlyHistoryLayout, "Month-by-month history appears after you save expenses.");
            return;
        }

        _averageValue.Text = Money(expenses.Average(item => item.Amount));
        _largestValue.Text = Money(expenses.Max(item => item.Amount));
        _topCategoryValue.Text = expenses
            .GroupBy(item => item.Category)
            .OrderByDescending(group => group.Sum(item => item.Amount))
            .First()
            .Key;
        _daysTrackedValue.Text = expenses.Select(item => item.SpentAt.Date).Distinct().Count().ToString();

        FillCategoryRanking(expenses);
        FillMonthlyHistory(expenses);
    }

    View SummaryGrid() => new Grid
    {
        ColumnDefinitions =
        {
            new ColumnDefinition(GridLength.Star),
            new ColumnDefinition(GridLength.Star),
        },
        RowDefinitions =
        {
            new RowDefinition(GridLength.Auto),
            new RowDefinition(GridLength.Auto),
        },
        RowSpacing = 12,
        ColumnSpacing = 12,
        Children =
        {
            SummaryCard("Average expense", _averageValue).Row(0).Column(0),
            SummaryCard("Largest expense", _largestValue).Row(0).Column(1),
            SummaryCard("Top category", _topCategoryValue).Row(1).Column(0),
            SummaryCard("Days tracked", _daysTrackedValue).Row(1).Column(1),
        }
    };

    View SummaryCard(string title, Label valueLabel) => Panel(new VerticalStackLayout
    {
        Spacing = 8,
        Children =
        {
            new Label { Text = title, FontSize = 13, TextColor = SecondText },
            valueLabel
        }
    });

    void FillCategoryRanking(IReadOnlyList<Expense> expenses)
    {
        _categoryRankingLayout.Children.Clear();

        foreach (var group in expenses
                     .GroupBy(item => item.Category)
                     .Select(group => new
                     {
                         Category = group.Key,
                         Total = group.Sum(item => item.Amount),
                         Count = group.Count(),
                     })
                     .OrderByDescending(item => item.Total)
                     .Take(8))
        {
            _categoryRankingLayout.Children.Add(new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Auto),
                },
                Children =
                {
                    new VerticalStackLayout
                    {
                        Spacing = 2,
                        Children =
                        {
                            new Label { Text = group.Category, FontSize = 15, FontAttributes = FontAttributes.Bold, TextColor = TextColor },
                            new Label { Text = $"{group.Count} expense{(group.Count == 1 ? string.Empty : "s")}", FontSize = 12, TextColor = SecondText },
                        }
                    },
                    new Label
                    {
                        Text = Money(group.Total),
                        FontSize = 16,
                        FontAttributes = FontAttributes.Bold,
                        TextColor = MainGreen,
                        VerticalTextAlignment = TextAlignment.Center,
                    }.Column(1),
                }
            });
        }
    }

    void FillMonthlyHistory(IReadOnlyList<Expense> expenses)
    {
        _monthlyHistoryLayout.Children.Clear();

        foreach (var month in expenses
                     .GroupBy(item => new DateTime(item.SpentAt.Year, item.SpentAt.Month, 1))
                     .Select(group => new
                     {
                         Month = group.Key,
                         Total = group.Sum(item => item.Amount),
                         Count = group.Count(),
                     })
                     .OrderByDescending(item => item.Month)
                     .Take(6))
        {
            _monthlyHistoryLayout.Children.Add(Panel(new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Auto),
                },
                Children =
                {
                    new VerticalStackLayout
                    {
                        Spacing = 2,
                        Children =
                        {
                            new Label { Text = month.Month.ToString("MMMM yyyy"), FontSize = 15, FontAttributes = FontAttributes.Bold, TextColor = TextColor },
                            new Label { Text = $"{month.Count} expense{(month.Count == 1 ? string.Empty : "s")}", FontSize = 12, TextColor = SecondText },
                        }
                    },
                    new Label
                    {
                        Text = Money(month.Total),
                        FontSize = 18,
                        FontAttributes = FontAttributes.Bold,
                        TextColor = MainGreen,
                        VerticalTextAlignment = TextAlignment.Center,
                    }.Column(1),
                }
            }));
        }
    }

    void FillEmpty(Layout layout, string text)
    {
        layout.Children.Clear();
        layout.Children.Add(new Label
        {
            Text = text,
            FontSize = 14,
            TextColor = SecondText,
        });
    }

    string Money(decimal amount) => $"{_settings.CurrencySymbol}{amount:0.##}";

    static Label StatValue() => new() { FontSize = 28, FontAttributes = FontAttributes.Bold, TextColor = TextColor };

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

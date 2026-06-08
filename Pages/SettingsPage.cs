using System.Globalization;
using CashTrackerMaui.Services;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Storage;

namespace CashTrackerMaui.Pages;

public sealed class SettingsPage : ContentPage
{
    static readonly Color TextColor = Color.FromArgb("#111827");
    static readonly Color SecondText = Color.FromArgb("#6B7280");
    static readonly Color MainGreen = Color.FromArgb("#126B5B");
    static readonly Color LightGreen = Color.FromArgb("#E4F1EC");
    static readonly Color Paper = Color.FromArgb("#FFFDF8");
    static readonly Color Border = Color.FromArgb("#E6E1D6");

    readonly ExpenseStore _store;
    readonly AppSettingsService _appSettings;
    readonly FirebaseSettings _settings;
    readonly FirebaseSyncService _firebase;
    readonly Label _countLabel = new() { FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = TextColor };
    readonly Label _storageLabel = new() { FontSize = 13, TextColor = SecondText };
    readonly Label _backupLabel = new() { FontSize = 13, TextColor = SecondText };
    readonly Label _cloudLabel = new() { FontSize = 13, TextColor = SecondText };
    readonly Entry _budgetEntry = new() { Placeholder = "Monthly budget", Keyboard = Keyboard.Numeric };
    readonly Entry _currencyEntry = new() { Placeholder = "Currency symbol" };
    readonly Entry _databaseUrl = new() { Placeholder = "https://your-project.firebaseio.com" };
    readonly Entry _authToken = new() { Placeholder = "Auth token (optional)" };
    readonly Entry _userPath = new() { Placeholder = "user name or id" };

    public SettingsPage(ExpenseStore store, AppSettingsService appSettings, FirebaseSettings settings, FirebaseSyncService firebase)
    {
        _store = store;
        _appSettings = appSettings;
        _settings = settings;
        _firebase = firebase;
        Title = "Settings";
        BackgroundColor = Color.FromArgb("#F7F3EA");

        _budgetEntry.Text = _appSettings.MonthlyBudget == 0 ? string.Empty : _appSettings.MonthlyBudget.ToString("0.##", CultureInfo.InvariantCulture);
        _currencyEntry.Text = _appSettings.CurrencySymbol;
        _databaseUrl.Text = _settings.DatabaseUrl;
        _authToken.Text = _settings.AuthToken;
        _userPath.Text = _settings.UserPath;

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = new Thickness(18, 16, 18, 24),
                Spacing = 16,
                Children =
                {
                    new Label { Text = "Settings", FontSize = 30, FontAttributes = FontAttributes.Bold, TextColor = TextColor },
                    new Label { Text = "Budget, local backup, and cloud sync all in one place.", FontSize = 14, TextColor = SecondText },
                    LocalDataBox(),
                    PreferencesBox(),
                    BackupBox(),
                    FirebaseBox(),
                    DangerBox()
                }
            }
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadStorageInfoAsync();
        UpdateCloudLabel();
        _budgetEntry.Text = _appSettings.MonthlyBudget == 0 ? string.Empty : _appSettings.MonthlyBudget.ToString("0.##", CultureInfo.InvariantCulture);
        _currencyEntry.Text = _appSettings.CurrencySymbol;
    }

    View LocalDataBox() => Panel(new VerticalStackLayout
    {
        Spacing = 10,
        Children =
        {
            new Label { Text = "Local data", FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = TextColor },
            _countLabel,
            _storageLabel
        }
    });

    View PreferencesBox() => Panel(new VerticalStackLayout
    {
        Spacing = 12,
        Children =
        {
            new Label { Text = "App preferences", FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = TextColor },
            new Label { Text = "Set the monthly budget and currency shown across the dashboard and reports.", FontSize = 13, TextColor = SecondText },
            new Label { Text = "Monthly budget", FontSize = 13, TextColor = SecondText },
            _budgetEntry,
            new Label { Text = "Currency symbol", FontSize = 13, TextColor = SecondText },
            _currencyEntry,
            new Button
            {
                Text = "Save preferences",
                HeightRequest = 48,
                CornerRadius = 16,
                BackgroundColor = MainGreen,
                TextColor = Colors.White,
                Command = new Command(async () => await SaveAppSettingsAsync())
            }
        }
    });

    View BackupBox() => Panel(new VerticalStackLayout
    {
        Spacing = 12,
        Children =
        {
            new Label { Text = "Backup and restore", FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = TextColor },
            new Label { Text = "Create a JSON backup you can share or restore later.", FontSize = 13, TextColor = SecondText },
            _backupLabel,
            new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Star)
                },
                ColumnSpacing = 10,
                Children =
                {
                    new Button
                    {
                        Text = "Export backup",
                        CornerRadius = 16,
                        BackgroundColor = LightGreen,
                        TextColor = MainGreen,
                        Command = new Command(async () => await ExportBackupAsync())
                    }.Column(0),
                    new Button
                    {
                        Text = "Import backup",
                        CornerRadius = 16,
                        BackgroundColor = Color.FromArgb("#F3EEE3"),
                        TextColor = TextColor,
                        Command = new Command(async () => await ImportBackupAsync())
                    }.Column(1)
                }
            }
        }
    });

    View FirebaseBox() => Panel(new VerticalStackLayout
    {
        Spacing = 12,
        Children =
        {
            new Label { Text = "Firebase sync", FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = TextColor },
            new Label { Text = "Uses Firebase Realtime Database REST. Leave token empty only if your test database allows it.", FontSize = 13, TextColor = SecondText },
            _databaseUrl,
            _authToken,
            _userPath,
            _cloudLabel,
            new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Star)
                },
                ColumnSpacing = 10,
                Children =
                {
                    new Button
                    {
                        Text = "Save setup",
                        CornerRadius = 16,
                        BackgroundColor = LightGreen,
                        TextColor = MainGreen,
                        Command = new Command(SaveFirebaseSettings)
                    }.Column(0),
                    new Button
                    {
                        Text = "Upload",
                        CornerRadius = 16,
                        BackgroundColor = MainGreen,
                        TextColor = Colors.White,
                        Command = new Command(async () => await UploadAsync())
                    }.Column(1)
                }
            },
            new Button
            {
                Text = "Download from Firebase",
                CornerRadius = 16,
                BackgroundColor = Color.FromArgb("#F3EEE3"),
                TextColor = TextColor,
                Command = new Command(async () => await DownloadAsync())
            }
        }
    });

    View DangerBox() => Panel(new VerticalStackLayout
    {
        Spacing = 12,
        Children =
        {
            new Label { Text = "Reset", FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = TextColor },
            new Button
            {
                Text = "Clear all expenses",
                HeightRequest = 50,
                CornerRadius = 18,
                BackgroundColor = Color.FromArgb("#FEE2E2"),
                TextColor = Color.FromArgb("#B91C1C"),
                Command = new Command(async () => await ClearExpensesAsync())
            }
        }
    });

    async Task LoadStorageInfoAsync()
    {
        var expenses = await _store.GetAllAsync();
        _countLabel.Text = $"{expenses.Count} saved expense{(expenses.Count == 1 ? string.Empty : "s")}";
        _storageLabel.Text = $"Stored privately on this device in {_store.StoragePath}";
        _backupLabel.Text = "Last backup: create one when you are ready to share or archive your data.";
    }

    async Task SaveAppSettingsAsync()
    {
        if (!TryReadBudget(out var budget))
        {
            await DisplayAlert("Check budget", "Enter a valid monthly budget or leave it empty.", "OK");
            return;
        }

        _appSettings.MonthlyBudget = budget;
        _appSettings.CurrencySymbol = _currencyEntry.Text ?? "$";
        _currencyEntry.Text = _appSettings.CurrencySymbol;
        _budgetEntry.Text = budget == 0 ? string.Empty : budget.ToString("0.##", CultureInfo.InvariantCulture);
        await DisplayAlert("Saved", "Preferences were updated.", "OK");
    }

    bool TryReadBudget(out decimal budget)
    {
        var raw = (_budgetEntry.Text ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(raw))
        {
            budget = 0;
            return true;
        }

        return decimal.TryParse(raw, NumberStyles.Number, CultureInfo.CurrentCulture, out budget) && budget >= 0
            || decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out budget) && budget >= 0;
    }

    async Task ExportBackupAsync()
    {
        try
        {
            var path = await _store.CreateBackupFileAsync();
            _backupLabel.Text = $"Backup ready: {System.IO.Path.GetFileName(path)}";
            await Share.Default.RequestAsync(new ShareFileRequest
            {
                Title = "Share Cash Tracker backup",
                File = new ShareFile(path)
            });
        }
        catch (Exception ex)
        {
            _backupLabel.Text = $"Backup failed: {ex.Message}";
        }
    }

    async Task ImportBackupAsync()
    {
        try
        {
            var file = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Choose a Cash Tracker backup"
            });

            if (file is null)
            {
                return;
            }

            await using var stream = await file.OpenReadAsync();
            var importedCount = await _store.ImportBackupAsync(stream);
            await LoadStorageInfoAsync();
            _backupLabel.Text = $"Imported {importedCount} expenses from {file.FileName}";
            await DisplayAlert("Imported", "Backup restored successfully.", "OK");
        }
        catch (Exception ex)
        {
            _backupLabel.Text = $"Import failed: {ex.Message}";
        }
    }

    void SaveFirebaseSettings()
    {
        _settings.DatabaseUrl = _databaseUrl.Text ?? string.Empty;
        _settings.AuthToken = _authToken.Text ?? string.Empty;
        _settings.UserPath = _userPath.Text ?? "demo-user";
        _databaseUrl.Text = _settings.DatabaseUrl;
        _authToken.Text = _settings.AuthToken;
        _userPath.Text = _settings.UserPath;
        UpdateCloudLabel();
    }

    async Task UploadAsync()
    {
        SaveFirebaseSettings();
        try
        {
            await _firebase.PushAsync(await _store.GetAllAsync());
            _cloudLabel.Text = $"Uploaded at {DateTime.Now:HH:mm}";
        }
        catch (Exception ex)
        {
            _cloudLabel.Text = $"Upload failed: {ex.Message}";
        }
    }

    async Task DownloadAsync()
    {
        SaveFirebaseSettings();
        try
        {
            var cloudItems = await _firebase.PullAsync();
            await _store.ReplaceAllAsync(cloudItems);
            await LoadStorageInfoAsync();
            _cloudLabel.Text = $"Downloaded {cloudItems.Count} expenses";
        }
        catch (Exception ex)
        {
            _cloudLabel.Text = $"Download failed: {ex.Message}";
        }
    }

    void UpdateCloudLabel()
    {
        _cloudLabel.Text = _settings.IsReady
            ? $"Ready: expenses/{_settings.UserPath}"
            : "Firebase is not configured yet";
    }

    async Task ClearExpensesAsync()
    {
        var confirm = await DisplayAlert("Clear expenses", "This removes all saved expenses from this device.", "Clear", "Cancel");
        if (!confirm)
        {
            return;
        }

        await _store.ClearAllAsync();
        await LoadStorageInfoAsync();
        _backupLabel.Text = "All expenses were removed. Import a backup if you need to restore them.";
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
            Opacity = 0.08f
        }
    };
}

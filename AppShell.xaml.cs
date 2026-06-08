using CashTrackerMaui.Pages;

namespace CashTrackerMaui;

public partial class AppShell : Shell
{
    public AppShell(
        DashboardPage dashboardPage,
        AddExpensePage addExpensePage,
        ReportsPage reportsPage,
        SettingsPage settingsPage)
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(ManageExpensePage), typeof(ManageExpensePage));

        Items.Add(new TabBar
        {
            Items =
            {
                new ShellContent
                {
                    Title = "Dashboard",
                    Route = nameof(DashboardPage),
                    Content = dashboardPage,
                },
                new ShellContent
                {
                    Title = "Add",
                    Route = nameof(AddExpensePage),
                    Content = addExpensePage,
                },
                new ShellContent
                {
                    Title = "Reports",
                    Route = nameof(ReportsPage),
                    Content = reportsPage,
                },
                new ShellContent
                {
                    Title = "Settings",
                    Route = nameof(SettingsPage),
                    Content = settingsPage,
                },
            },
        });
    }
}

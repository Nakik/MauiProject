namespace CashTrackerMaui;

public partial class App : Application
{
    public App(AppShell shell)
    {
        InitializeComponent();
#pragma warning disable CS0618
        MainPage = shell;
#pragma warning restore CS0618
    }
}

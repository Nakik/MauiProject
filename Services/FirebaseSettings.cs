namespace CashTrackerMaui.Services;

public sealed class FirebaseSettings
{
    const string DatabaseUrlKey = "firebase_database_url";
    const string AuthTokenKey = "firebase_auth_token";
    const string UserPathKey = "firebase_user_path";

    public string DatabaseUrl
    {
        get => Preferences.Default.Get(DatabaseUrlKey, string.Empty);
        set => Preferences.Default.Set(DatabaseUrlKey, value.Trim());
    }

    public string AuthToken
    {
        get => Preferences.Default.Get(AuthTokenKey, string.Empty);
        set => Preferences.Default.Set(AuthTokenKey, value.Trim());
    }

    public string UserPath
    {
        get => Preferences.Default.Get(UserPathKey, "demo-user");
        set => Preferences.Default.Set(UserPathKey, string.IsNullOrWhiteSpace(value) ? "demo-user" : value.Trim());
    }

    public bool IsReady => Uri.TryCreate(DatabaseUrl, UriKind.Absolute, out _);
}

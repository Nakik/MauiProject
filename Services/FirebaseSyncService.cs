using System.Net.Http.Json;
using System.Text.Json;
using CashTrackerMaui.Models;

namespace CashTrackerMaui.Services;

public sealed class FirebaseSyncService
{
    readonly HttpClient _http = new();
    readonly FirebaseSettings _settings;

    public FirebaseSyncService(FirebaseSettings settings)
    {
        _settings = settings;
    }

    public bool IsConfigured => _settings.IsReady;

    public async Task PushAsync(IEnumerable<Expense> expenses)
    {
        if (!_settings.IsReady)
        {
            throw new InvalidOperationException("Firebase is not configured.");
        }

        var response = await _http.PutAsJsonAsync(BuildEndpoint(), expenses.ToList());
        response.EnsureSuccessStatusCode();
    }

    public async Task<IReadOnlyList<Expense>> PullAsync()
    {
        if (!_settings.IsReady)
        {
            throw new InvalidOperationException("Firebase is not configured.");
        }

        var stream = await _http.GetStreamAsync(BuildEndpoint());
        return await JsonSerializer.DeserializeAsync<List<Expense>>(stream) ?? [];
    }

    string BuildEndpoint()
    {
        var baseUrl = _settings.DatabaseUrl.TrimEnd('/');
        var cleanPath = _settings.UserPath.Trim('/').Replace(" ", "-");
        var url = $"{baseUrl}/expenses/{cleanPath}.json";

        if (!string.IsNullOrWhiteSpace(_settings.AuthToken))
        {
            url += $"?auth={Uri.EscapeDataString(_settings.AuthToken)}";
        }

        return url;
    }
}

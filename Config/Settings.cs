using System.Text.Json;

namespace RestSharpAutomation.Config;

/// <summary>Reads Config/settings.json. BOOKER_BASE_URL overrides the address without editing the file.</summary>
public sealed record Settings(string BaseUrl, string Username, string Password, int TimeoutSeconds)
{
    public static Settings Current { get; } = Load();

    private static Settings Load()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Config", "settings.json");
        var settings = JsonSerializer.Deserialize<Settings>(File.ReadAllText(path), JsonSerializerOptions.Web)
            ?? throw new InvalidOperationException($"{path} is empty.");

        var baseUrl = Environment.GetEnvironmentVariable("BOOKER_BASE_URL");
        return string.IsNullOrWhiteSpace(baseUrl) ? settings : settings with { BaseUrl = baseUrl };
    }
}

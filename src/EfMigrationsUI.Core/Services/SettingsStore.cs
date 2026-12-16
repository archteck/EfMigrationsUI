using System.Text.Json;
using System.Text.Json.Serialization;

namespace EfMigrationsUI.Core.Services;

/// <summary>What the app remembers between runs. Never holds a connection string.</summary>
public sealed class AppSettings
{
    /// <summary>Folder scanned for projects (e.g. the folder holding all your repos).</summary>
    public string? ProjectRoot { get; set; }

    /// <summary>The DbContext open last: "project path|context name".</summary>
    public string? LastContext { get; set; }

    /// <summary>Build before each command (off adds --no-build).</summary>
    public bool Build { get; set; } = true;

    /// <summary>Startup project chosen for each project, by project path.</summary>
    public Dictionary<string, string> StartupProjects { get; set; } = [];

    /// <summary>ASPNETCORE_ENVIRONMENT chosen for each project, by project path.</summary>
    public Dictionary<string, string> Environments { get; set; } = [];

    /// <summary>Generate idempotent scripts.</summary>
    public bool IdempotentScripts { get; set; } = true;
}

[JsonSerializable(typeof(AppSettings))]
[JsonSourceGenerationOptions(WriteIndented = true)]
internal sealed partial class SettingsJsonContext : JsonSerializerContext;

/// <summary>Small JSON settings file in the user's app data folder.</summary>
public sealed class SettingsStore(string? filePath = null)
{
    private readonly string _filePath = filePath ?? Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "EfMigrationsUI", "settings.json");

    public AppSettings Load()
    {
        try
        {
            return File.Exists(_filePath)
                ? JsonSerializer.Deserialize(File.ReadAllText(_filePath), SettingsJsonContext.Default.AppSettings) ?? new AppSettings()
                : new AppSettings();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return new AppSettings();
        }
    }

    public void Save(AppSettings settings)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
            File.WriteAllText(_filePath, JsonSerializer.Serialize(settings, SettingsJsonContext.Default.AppSettings));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Settings are a convenience: never fail the app over them.
        }
    }
}

using System.Text.Json;

namespace Pickwise.Services;

public sealed class ChampionPreferenceStore(string? path = null)
{
    private readonly string _path = path ?? Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Pickwise",
        "champion-preferences.json");

    public ChampionPreferences Load()
    {
        try
        {
            return File.Exists(_path)
                ? JsonSerializer.Deserialize<ChampionPreferences>(File.ReadAllText(_path)) ?? new()
                : new();
        }
        catch
        {
            return new();
        }
    }

    public void Save(ChampionPreferences preferences)
    {
        // Atomic write + swallow IO failures: a full disk or antivirus lock must not
        // crash the app mid-game.
        var temp = _path + ".tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            File.WriteAllText(temp, JsonSerializer.Serialize(preferences));
            File.Move(temp, _path, overwrite: true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
        }
    }
}

public sealed class ChampionPreferences
{
    public List<int> Favorites { get; set; } = [];
    public List<int> QuickBans { get; set; } = [];
    public bool OverrideQuickplaySpells { get; set; }
    public ulong QuickplaySpell1 { get; set; } = 14;
    public ulong QuickplaySpell2 { get; set; } = 4;
    public bool StartWithWindows { get; set; }
    public string Language { get; set; } = Localization.English;
}

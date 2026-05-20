using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API;
using System.Text.Json.Serialization;

namespace MapManager;

public class MapEntry
{
    [JsonPropertyName("Load")]
    public List<string> Load { get; set; } = new();
    
    [JsonPropertyName("Unload")]
    public List<string> Unload { get; set; } = new();
    
    [JsonPropertyName("Execute")]
    public List<string> Execute { get; set; } = new();
}

public class MapManagerConfig : BasePluginConfig
{
    [JsonPropertyName("ExecuteOnEveryMap")]
    public List<string> ExecuteOnEveryMap { get; set; } = new() { "css_vip_reload" };

    [JsonPropertyName("DefaultMap")]
    public MapEntry DefaultMap { get; set; } = new()
    {
        Load = new List<string> { "Weapon_Restrict", "VIP_Grenades" },
        Unload = new List<string> { "DisableWeaponsPRG", "NoKnifeDamagePRG" },
        Execute = new List<string>()
    };
    
    [JsonPropertyName("Maps")]
    public Dictionary<string, MapEntry> Maps { get; set; } = new()
    {
        {
            "awp_lego_2", new MapEntry
            {
                Load = new List<string> { "DisableWeaponsPRG", "NoKnifeDamagePRG" },
                Unload = new List<string> { "Weapon_Restrict", "VIP_Grenades" },
                Execute = new List<string>()
            }
        }
    };
}

public class MapManager : BasePlugin, IPluginConfig<MapManagerConfig>
{
    public override string ModuleName => "MapManager";
    public override string ModuleVersion => "1.1.0";
    public override string ModuleAuthor => "dhiae";
    public override string ModuleDescription => "Load/Unload plugins and execute commands per map";

    public MapManagerConfig Config { get; set; } = new();

    public void OnConfigParsed(MapManagerConfig config)
    {
        Config = config;
    }

    public override void Load(bool hotReload)
    {
        RegisterListener<Listeners.OnMapStart>(OnMapStart);
    }

    private void OnMapStart(string mapName)
    {
        Server.NextFrame(() =>
        {
            // Execute on every map
            foreach (var cmd in Config.ExecuteOnEveryMap)
                Server.ExecuteCommand(cmd);

            // Use map specific config or default
            var entry = Config.Maps.TryGetValue(mapName, out var mapEntry) 
                ? mapEntry 
                : Config.DefaultMap;

            foreach (var plugin in entry.Load)
                Server.ExecuteCommand($"css_plugins load {plugin}");

            foreach (var plugin in entry.Unload)
                Server.ExecuteCommand($"css_plugins unload {plugin}");

            foreach (var cmd in entry.Execute)
                Server.ExecuteCommand(cmd);
        });
    }
}
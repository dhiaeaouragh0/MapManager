# MapManager — CS2 Plugin

A CounterStrikeSharp plugin that automatically loads/unloads plugins and executes commands based on the current map.

## Features
- Load/Unload plugins per map
- Execute commands per map
- Execute commands on every map change
- Default configuration for all unlisted maps

## Requirements
- [CounterStrikeSharp](https://docs.cssharp.dev/guides/getting-started/)

## Installation
1. Download the latest release
2. Extract and place the `MapManager` folder into: 
```
/game/csgo/addons/counterstrikesharp/plugins/
```
3. Restart the server
4. The config file is automatically generated at: 
```
/game/csgo/addons/counterstrikesharp/configs/plugins/MapManager/MapManager.json
```
## Configuration

```json
{
  "ExecuteOnEveryMap": [
    "css_vip_reload"
  ],
  "DefaultMap": {
    "Load": ["Weapon_Restrict", "VIP_Grenades"],
    "Unload": ["DisableWeaponsPRG", "NoKnifeDamagePRG"],
    "Execute": []
  },
  "Maps": {
    "awp_lego_2": {
      "Load": ["DisableWeaponsPRG", "NoKnifeDamagePRG"],
      "Unload": ["Weapon_Restrict", "VIP_Grenades"],
      "Execute": []
    }
  },
  "ConfigVersion": 1
}
```

### Options
- **ExecuteOnEveryMap** — Commands executed on every map change
- **DefaultMap** — Applied to all maps not listed in `Maps`
- **Maps** — Map-specific config (overrides DefaultMap)
  - **Load** — Plugins to load
  - **Unload** — Plugins to unload
  - **Execute** — Commands to execute

## Author
Made by dhiae 🌍
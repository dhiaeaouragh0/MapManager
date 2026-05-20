# MapManager Plugin for CS2

A CounterStrikeSharp plugin that automatically loads/unloads plugins and executes commands based on the current map.

## Features
- Load/Unload plugins per map
- Execute commands per map
- Execute commands on every map change
- Default configuration for all unlisted maps

## Installation
1. Download `MapManager.dll`
2. Place it in `/addons/counterstrikesharp/plugins/MapManager/`
3. Restart the server — the config file is generated automatically

## Configuration
Config file location: `/addons/counterstrikesharp/configs/plugins/MapManager/MapManager.json`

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

### Config options
- **ExecuteOnEveryMap** — Commands executed on every map change
- **DefaultMap** — Applied to all maps not listed in `Maps`
  - **Load** — Plugins to load
  - **Unload** — Plugins to unload
  - **Execute** — Commands to execute
- **Maps** — Map-specific configurations (overrides DefaultMap)

## Example: Adding a new map
```json
"de_dust2": {
  "Load": ["Weapon_Restrict"],
  "Unload": ["DisableWeaponsPRG"],
  "Execute": ["mp_restartgame 1"]
}
```

## Author
Made by dhiae for OUTER SPACE CS2 Server 🌍

## Requirements
- CounterStrikeSharp
- .NET 8
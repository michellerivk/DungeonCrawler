# Dungeon Crawler

A C# console game where you explore a randomized grid, fight monsters in automatic turns, and build up your stats before clearing the exit.

## Getting started

Install the .NET 10 SDK, then run these commands from the repository root.

```sh
dotnet build
dotnet run --project DungeonCrawler
dotnet run --project DungeonCrawler -- --seed 42
dotnet test
```

Use `--seed` to reproduce a run with the same choices.

## Controls

- Choose **Start game**, **How to play**, or **Exit** from the main menu.
- Use `w`/`up`, `a`/`left`, `s`/`down`, or `d`/`right` to move, `help` to show controls, and `quit` to exit.

## Gameplay

- Each round starts with the player, and a shield absorbs one whole hit.
- Regular monsters fight, shielded monsters block hits, rage monsters gain power on damaging hits, and elites can resurrect one to five times.
- Clearing a combat room grants XP, +3 power, +4 max HP and current HP, and a 40% chance of loot.
- Levels advance every 100 XP, while combat, training, treasure, and loot provide stat boosts.
- Moving restores full health, and one master key opens every locked door for the rest of the run.
- Each room pays its reward once, and clearing the exit wins the run.
- Each of the ten attempts starts at full HP, and retries preserve earned stats, XP, remaining shields, keys, and clears while resetting the failed encounter.

## Dungeon generation

The generator starts with training, lays a random door-free route right and down using regular fights and bonus rooms, then fills side rooms with all room and monster types.

Route enemies scale with earlier route fights, so players can reach the exit without keys or random loot, including on a 1×1 map.

## Architecture

C# and .NET 10 power an MVC console app where controllers run the game, models own gameplay state, and views handle terminal input and output.

```mermaid
flowchart LR
    GameController --> GameView
    GameController --> DungeonController
    GameController --> DungeonGenerator
    GameController --> LootSystem
    DungeonGenerator --> Dungeon
    DungeonController --> Dungeon
    DungeonController --> CombatSystem
    DungeonController --> LootSystem
    DungeonController --> DungeonView
    DungeonController --> MonsterView
    Dungeon --> Room
    Room --> Monster
    Room --> Player
    CombatSystem --> Player
    CombatSystem --> Monster
    LootSystem -. LootGranted .-> Player
    LootSystem -. LootGranted .-> DungeonView
```

- Monster subclasses extend the base attack and damage rules, while Room subclasses supply training or treasure rewards or check door access.
- Each run creates its own LootSystem, whose `LootGranted` event updates the player and view until the controller removes both handlers on exit.

## Tests

Run `dotnet test` for the MSTest suite covering combat, progression, room rewards, generation, retries, replay cleanup, and input handling.

## Development context

This began as a C# learning project and was refined as an independent console game to improve gameplay, architecture, and maintainability.

# Orbit Enemy Purge Keep List

A Lethal Company mod (BepInEx) that removes leftover enemies when the ship is in orbit, except the ones you choose to keep.

Enemies that get attached to the ship can survive the trip to the next moon. This mod clears them out in orbit and again just before landing. A **keep list** in the config names the creatures that must never be removed, such as a friendly pet from another mod.

## Status

Early work. Nothing is released yet.

## Planned config

| Setting | Default | What it does |
| --- | --- | --- |
| `EnablePurgeOnShipLeave` | `true` | Purge when the end-of-round report shows in orbit. |
| `EnablePreLandingSweep` | `true` | Purge once more just before landing on a new moon. |
| `KeepList` | empty | Comma-separated enemy names that are never purged. Case does not matter. |
| `LogPurgedEnemies` | `true` | Log each enemy that is purged or kept, with its name. |

To find the name of a creature you want to keep, turn on `LogPurgedEnemies`, play one round, and read the name from the BepInEx log.

## Credit

Inspired by [OrbitEnemyPurge](https://thunderstore.io/c/lethal-company/p/V0id/OrbitEnemyPurge/) by V0id. This mod is written from scratch and shares no code with it. Do not install both: use one or the other.

## License

MIT. See [LICENSE](LICENSE).

## Build

Needs the .NET 10 SDK. The project compiles against NuGet reference packages, so no game install is needed.

```sh
make build   # dotnet build -c Release
make test    # dotnet test -c Release
make lint    # dotnet format --verify-no-changes
```

The DLL is at `src/OrbitEnemyPurgeKeepList/bin/Release/netstandard2.1/OrbitEnemyPurgeKeepList.dll`. Copy it into `BepInEx/plugins`. CI uploads it as the `OrbitEnemyPurgeKeepList` artifact.

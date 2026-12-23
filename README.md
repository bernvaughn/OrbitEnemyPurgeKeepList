# Orbit Enemy Purge Keep List

A Lethal Company mod (BepInEx) that removes leftover enemies when the ship is in orbit, except the ones you choose to keep.

Enemies that get attached to the ship can survive the trip to the next moon. This mod clears them out in orbit and again just before landing. A **keep list** in the config names the creatures that must never be removed, such as a friendly pet from another mod.

## Status

Early work. Nothing is published on Thunderstore yet.

## Install

Do not install V0id's OrbitEnemyPurge at the same time. Use one or the other.

**r2modman.** Download the package zip from a CI run or a GitHub release. In r2modman, open Settings, choose "Import local mod", and pick the zip. Once the mod is on Thunderstore, install it from there instead.

**By hand.** Install BepInExPack 5.4.2100. Unzip the package. Copy the `BepInEx/plugins/OrbitEnemyPurgeKeepList/` folder into the game's `BepInEx/plugins/` folder.

## Config

File: `BepInEx/config/com.bernvaughn.orbitenemypurgekeeplist.cfg`, section `General`.

| Setting | Default | What it does |
| --- | --- | --- |
| `EnablePurgeOnShipLeave` | `true` | Purge when the end-of-round report shows and when the ship becomes ready to land. |
| `EnablePreLandingSweep` | `true` | Purge once more when the lever is pulled to land. |
| `KeepList` | `Jumping Spider, HungToDryJumpingSpider, Bunker Spider, SandSpider, Hoarding bug, HoarderBug` | Comma-separated names that are never purged. An empty value purges everything. A name matches `enemyType.enemyName`, the GameObject name, or the GameObject name of any parent up to the scene root. Enemy parts and nests are kept the same way. Case, spaces around a name and a trailing `(Clone)` do not matter. |
| `ReleaseHeldPlayers` | `true` | Before each orbit sweep, free players held by Hung to Dry and by a purged enemy. Host only. |
| `LogPurgedEnemies` | `true` | Log each sweep with its trigger, and each enemy purged or kept, with both names. |
| `LogSweepDetails` | `false` | Log every enemy, enemy part and nest each sweep finds: names, parent names, network state and the decision. |

The host's list decides for networked enemies. A client never despawns a networked enemy. It only removes local objects that have no spawned network object.

To find the name of a creature you want to keep, turn on `LogSweepDetails`, play one round, and read the names from the BepInEx log. Each line shows the object name, the enemy name, the parents (root first) and the decision. Put any of those names in `KeepList`.

### Default keep list

The default keeps three creatures. Each has an enemy name and an object name:

- Hung to Dry jumping spider: `Jumping Spider`, `HungToDryJumpingSpider`
- Bunker spider (base game): `Bunker Spider`, `SandSpider`
- Loot bug (base game): `Hoarding bug`, `HoarderBug`

The Hung to Dry names are harmless without that mod. They match nothing and log nothing. `Polter Bug` is not on the list. To keep more creatures, add their names. To purge everything, set the value to empty.

An existing config file keeps its saved value. BepInEx does this. To get the new default, clear the value in r2modman's config editor and use "reset", or delete `BepInEx/config/com.bernvaughn.orbitenemypurgekeeplist.cfg`.

A part or nest is kept when its own name, its enemy name or any parent name is on the list. A part whose owner is a living enemy that the sweep did not purge is never removed.

## Hung to Dry

Hung to Dry is a soft dependency (GUID `Militus.HungToDry`). The mod loads and works without it.

- Before each orbit sweep (report screen, ready to land, pre-landing), the host frees each player that Hung to Dry reports as wrapped, hung, buried or dormant. It calls `HungToDryAPI.CutDown`.
- Nobody is released while a round is in progress on a moon.
- The release also runs when the sweep switch for that trigger is off.
- A purged enemy that holds a player in a base-game special animation lets go before it is removed.
- The log has one start-up line about the API, and one line for each released player.
- The mod calls only the public API, by reflection. It has no reference to the Hung to Dry DLL. If a member is missing, it logs one warning and skips the release.
- Set `ReleaseHeldPlayers` to `false` to turn this off.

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
make package # build, check versions, write dist/bernvaughn-OrbitEnemyPurgeKeepList-<version>.zip
```

The DLL is at `src/OrbitEnemyPurgeKeepList/bin/Release/netstandard2.1/OrbitEnemyPurgeKeepList.dll`. `make package` writes the Thunderstore zip to `dist/`. CI uploads the package as the `bernvaughn-OrbitEnemyPurgeKeepList` artifact. A `v*` tag also attaches the zip to a GitHub release. The version must match in the csproj, `manifest.json` and the top `CHANGELOG.md` entry.

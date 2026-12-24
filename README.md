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
| `KeepList` | `Jumping Spider, HungToDryJumpingSpider, Bunker Spider, SandSpider, Hoarding bug, HoarderBug, Business Goo, GoodForBusiness_Goo` | Comma-separated names that are never purged. An empty value purges everything. A name matches `enemyType.enemyName`, the GameObject name, or the GameObject name of any parent up to the scene root. Enemy parts and nests are kept the same way. Case, spaces around a name and a trailing `(Clone)` do not matter. |
| `ReleaseHeldPlayers` | `true` | Before each orbit sweep, free players held by Hung to Dry and by a purged enemy. Host only. |
| `LogPurgedEnemies` | `true` | Log each sweep with its trigger, and each enemy purged or kept, with both names. |
| `LogSweepDetails` | `false` | Log every enemy, enemy part and nest each sweep finds: names, parent names, network state and the decision. |

The host's list decides for networked enemies. A client never despawns a networked enemy. It only removes local objects that have no spawned network object.

To find the name of a creature you want to keep, turn on `LogSweepDetails`, play one round, and read the names from the BepInEx log. Each line shows the object name, the enemy name, the parents (root first) and the decision. Put any of those names in `KeepList`.

### Default keep list

The default keeps four creatures. Each has an enemy name and an object name:

- Hung to Dry jumping spider: `Jumping Spider`, `HungToDryJumpingSpider`
- Bunker spider (base game): `Bunker Spider`, `SandSpider`
- Loot bug (base game): `Hoarding bug`, `HoarderBug`
- Business Goo (Goo'd for Business by bernvaughn): `Business Goo`, `GoodForBusiness_Goo`

The Hung to Dry and Goo'd for Business names are harmless without those mods. They match nothing and log nothing. `Polter Bug` is not on the list. To keep more creatures, add their names. To purge everything, set the value to empty.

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

## Tested with Hung to Dry

[Hung to Dry](https://thunderstore.io/c/lethal-company/p/Militus/Hung_to_Dry/) by Militus ([source](https://github.com/Militus1/Hung_to_Dry)) adds a friendly jumping spider. It can stow away on the ship and stay with the crew between moons. Players can name it.

**The problem.** With Hung to Dry 1.23.2 and V0id's OrbitEnemyPurge 1.0.0, the stowaway jumping spider was removed the moment the lever was pulled to land. OrbitEnemyPurge logged: `Purging enemy 'skin' (PreLandingSweep | Status: In Orbit)`.

**This mod, same test.** The stowaway survived orbit, landing, a day on the moon and a second take-off. This mod only looks at real enemies, their parts and their nests. In orbit the Hung to Dry stowaway is none of these, so this mod never touches it. The default keep list also names the jumping spider, in case Hung to Dry changes.

**Purge still works.** A bunker spider and two loot bugs spawned on the ship in orbit were removed at the pre-landing sweep. The log said `purged 3`.

**The keep list works.** With `Bunker Spider` on the keep list, the log said `kept 2, purged 3`. Two bunker spiders stayed. Three loot bugs were removed.

**What usually happens.** The game already removes ordinary moon enemies when the ship leaves. So most sweeps find nothing. This mod matters for creatures that survive that step.

**How it was tested.** One player hosting, solo, on a large modpack, on 2026-12-23. Versions: this mod 0.1.0 and 0.1.1, Hung to Dry 1.23.2, OrbitEnemyPurge 1.0.0. It was not tested as a client in another host's lobby. These versions date this section.

### Comparison

| | OrbitEnemyPurge by V0id | This mod |
| --- | --- | --- |
| Removes hostile leftovers in orbit | Yes | Yes |
| Keep list | No | Yes (`KeepList`) |
| Hung to Dry stowaway spider | Removed | Survives |
| Settings in r2modman | Not covered by this test | Yes (BepInEx config) |
| Frees a held player before a purge | Not covered by this test | Yes (`ReleaseHeldPlayers`, since 0.1.3) |

The idea comes from [OrbitEnemyPurge](https://thunderstore.io/c/lethal-company/p/V0id/OrbitEnemyPurge/) by V0id. Thank you to V0id for it.

## Credit

Inspired by [OrbitEnemyPurge](https://thunderstore.io/c/lethal-company/p/V0id/OrbitEnemyPurge/) by V0id. This mod is written from scratch and shares no code with it. Do not install both: use one or the other.

## What it cost to build

AI agents wrote this mod. The owner planned it, play-tested it and approved each release. This is what the work cost, measured after release **1.0.1** on 2026-12-24.

| Item | What it covers | Estimate | Paid |
|---|---|---|---|
| 🤖 Build agent tokens | 10 stories, 51 agent sessions, 374 turns | $12.95 at list prices | $0 (subscription) |
| 🧭 Planning session tokens | One long assistant session: writing stories, reading game logs, checking releases | About $45 or more at list prices | $0 (subscription) |
| 🔌 Build agent power | 53 minutes of agent run time at about 80 W | About 2 cents | About 2 cents |
| 🎮 Play-test power | Gaming PC, 4 to 5 hours at about 300 W | About 35 to 40 cents | About 35 to 40 cents |
| 🐙 GitHub | Builds, releases and the Thunderstore publish (public repo) | Free | $0 |
| ⚡ Thunderstore | Hosting and downloads | Free | $0 |
| **Out of pocket** | Electricity only | | **About 40 cents** |
| **At list prices** | If the tokens had been billed | | **About $58 or more** |

How firm the numbers are:

- **Build agent tokens** are exact. They come from the records of the tool that runs the agents.
- **Planning session tokens** are counted exactly (about 219,000 output tokens and 69 million cached-read tokens). The dollar figure is a floor, worked out at assumed list prices.
- **Build agent power:** the run time is exact. The 80 W is the middle of a 70 to 90 W estimate. Only the graphics chip (25 to 29 W) was measured; the rest is estimated.
- **Play-test power:** the hours and the wattage are both guesses.
- **Electricity rate:** 26.4 cents per kWh, the owner's local residential rate in 2026.

If the mod changes after 1.0.1, this table is updated and the release above is changed to match.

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

The DLL is at `src/OrbitEnemyPurgeKeepList/bin/Release/netstandard2.1/OrbitEnemyPurgeKeepList.dll`. `make package` writes the Thunderstore zip to `dist/`. CI uploads the package as the `bernvaughn-OrbitEnemyPurgeKeepList` artifact. The Release workflow attaches the zip to a GitHub release. The version must match in the csproj, `manifest.json`, `thunderstore.toml` and the top `CHANGELOG.md` entry. `make test` also runs the Python checks in `tests/scripts`.

## Releasing

One button does a release. The **release** workflow raises the version, commits to `main`, pushes the tag `vX.Y.Z`, makes the GitHub release with the zip, and publishes the same zip to Thunderstore after the owner approves.

One-time setup:

1. Make a Thunderstore team named `bernvaughn` and add a service account (Team settings, Service accounts).
2. Save the service account token as the repo secret `THUNDERSTORE_TOKEN`.
3. Create the GitHub environment `thunderstore` and add the owner as required reviewer.
4. Let GitHub Actions push to `main`. If `main` is protected by a rule that needs PRs or checks, the workflow cannot push and fails with nothing changed.

Changelog text: in each PR, add entries under `## Unreleased` at the top of `CHANGELOG.md`. The release renames that heading to `## X.Y.Z - YYYY-MM-DD`. It does not add a new empty `Unreleased` section. If `Unreleased` is missing or empty, the release stops and changes nothing.

Each release:

1. Open Actions, pick **release**, and click **Run workflow** on the `main` branch. Any other branch is refused.
2. Pick the bump: `patch`, `minor` or `major`.
3. Open the run and approve the `thunderstore` deployment.

Only one release can run at a time. Nothing is pushed until the build, tests, version check and zip check all pass. Then the commit and the tag are pushed together.

A Thunderstore version cannot be replaced or reused. A bad upload needs a new version. If the publish fails or is rejected, the commit, tag and GitHub release stay. Use **Re-run failed jobs** on the run. Never use **Re-run all jobs**: it would try a second bump. The workflow stops itself if you do.

The `build` workflow is CI only. A `v*` tag pushed by hand now only builds. It makes no release and does not publish.

The package team, community and categories are in `thunderstore.toml`.

# Changelog

## Unreleased

- README: added "What it cost to build", a cost table measured after release 1.0.1 (no mod changes).

## 1.0.1 - 2026-12-24

- Release tooling (no mod changes): a manual "release" workflow now raises the version, tags, makes the GitHub release and publishes. Releases no longer start from a hand-pushed tag.

## 1.0.0

- First stable release. No code changes since 0.1.5.

## 0.1.5

- Release tooling (no mod changes): a `v*` tag can now publish to Thunderstore from CI, after the owner approves. New `thunderstore.toml`, new version checks and a "Releasing" section in the README.
- The default keep list now keeps four creatures (eight names). It adds the Business Goo from Goo'd for Business: `Business Goo`, `GoodForBusiness_Goo`.
- `Polter Bug` is still not on the list.
- Without that mod the names match nothing and log nothing.
- A saved config keeps its saved value. Reset the value or delete the config file to get the new default.

## 0.1.4

- README: new section "Tested with Hung to Dry" with the play test results and a comparison with OrbitEnemyPurge. No code changes.

## 0.1.3

- New config `ReleaseHeldPlayers` (default on). Before each orbit sweep, the host frees every player that Hung to Dry reports as wrapped, hung, buried or dormant. It uses the public `HungToDryAPI.CutDown` call.
- A purged enemy that holds a player in a base-game special animation now lets go first, through the game's own `CancelSpecialAnimationWithPlayer`.
- Release runs only in orbit (report screen, ready to land, pre-landing) and never during a round. It runs even when the sweep switch is off.
- Hung to Dry is a soft dependency. The mod loads and works without it. One start-up line says whether the API was found. One line is logged per released player.

## 0.1.2

- The default `KeepList` now keeps three creatures: the Hung to Dry jumping spider, the bunker spider and the loot bug (six names).
- `Polter Bug` is not on the default list.
- An existing config file keeps its saved value. To get the new default, clear the value in r2modman and use "reset", or delete the config file.

## 0.1.1

- Keep-list names now also match the GameObject name of any parent up to the scene root.
- Enemy parts and nest objects are kept by the same rules as enemies.
- The sweep summary counts kept parts and kept nests.
- New config `LogSweepDetails` logs every enemy, part and nest a sweep finds, with the decision.

## 0.1.0

- Project scaffold and Thunderstore package build.

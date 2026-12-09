# Feature Plan: Post-MVP additions

Recon for the six in-scope features. No feature code is changed by this note.

## Scope

| # | Feature | Approach | Primary files |
|---|---|---|---|
| 1 | Ready Check native Windows toast | Windows toast notification fired on the same `ReadyCheck` transition that already plays the sound and flashes the window. Keep sound + tray + title as fallbacks. | `src/Pickwise/App.axaml.cs`, app csproj (TFM) |
| 2 | Champion Select timer + Pickrate Sample | Show `ChampionSelectTimer.AdjustedTimeLeftInPhase` (already parsed, polled every 1s) as a countdown, and show the Current Summoner's `Pickrate Sample` for the champion under the cursor from the already-loaded match sample. | `MainViewModel.cs`, `MainWindow.axaml` |
| 3 | Summoner Spell and Rune Page Player Commands | Two explicit click-to-apply controls in Champion Select: set spells, select a saved rune page. No auto-apply, no page creation. | `ILcuClient.cs`, `KuncLcuClient.cs`, `MainViewModel.cs`, `MainWindow.axaml` |
| 4 | Match Detail delta vs own average | Per-match delta for KDA, CS, gold, damage against the player's recent-match average, computed from the already-loaded `ProfileMatches`. | `MainViewModel.cs` (`ProfileMatchViewModel`) |
| 5 | Installer and version update path | New `src/Pickwise.Installer` console project produces `Pickwise-Setup.exe`: per-user install to `%LOCALAPPDATA%\Pickwise`, Start Menu shortcut, uninstall registry entry, `--silent --target <dir>` for automated verification. App shows its version and a `Check for updates` button that opens the GitHub releases page. | `src/Pickwise.Installer/*`, `scripts/package-release.ps1`, README |
| 6 | Start-with-Windows Local Preference | Boolean Local Preference stored in `champion-preferences.json`; toggle writes/removes `HKCU\Software\Microsoft\Windows\CurrentVersion\Run\Pickwise`. | `ChampionPreferenceStore.cs`, `MainViewModel.cs`, `MainWindow.axaml` |

## LCU endpoints for spell and rune writes

| Flow | Endpoint | Read/Write | Trigger | Risk note |
|---|---|---:|---|---|
| Champion Select spells | `PATCH /lol-champ-select/v1/session/my-selection` with `{ spell1Id, spell2Id }` | Write | Player Command | Write endpoint; must be disclosed to Riot. No automatic spell changes. |
| Rune page list | `GET /lol-perks/v1/pages` | Read | Automatic during Champion Select | Read-only; only pages the player already owns. |
| Rune page select | `PUT /lol-perks/v1/currentpage` with `{ id }` | Write | Player Command | Write endpoint; must be disclosed to Riot. Selects an existing page; Pickwise never creates or edits pages. |

No new endpoints for features 1, 2, 4, 5, 6. Feature 2 reuses the existing match-history endpoints already listed in `docs/LCU-COMPLIANCE.md`.

## ADR and doc conflicts to resolve

1. `docs/MVP-PLAN.md` lists "Meta, build, rune, and counter-pick features" as deferred. Rune page **selection** is a control-loop command, not a meta/build recommendation. Update the Deferred line to keep meta/build/counter-pick deferred and move rune page selection into scope.
2. `docs/LCU-COMPLIANCE.md` closing paragraph says Pickwise "does not add speculative rune setup ... perk ... remains read-only". That must be amended: selecting an existing saved page is an explicit Player Command; creating/editing pages stays out of scope and perk restriction metadata stays read-only.
3. ADR 0007 (whitelisted commands for Game Mode Setup) is unaffected: the new commands are Champion Select commands, not setup descriptors. ADR 0002 (control loop before meta) is consistent with this plan.

## Toast implementation note

The Windows-only app and tests target `net8.0-windows10.0.19041.0`. The app sets a stable `velopack.Pickwise` AUMID before Avalonia startup; `ToastNotificationManagerCompat.CreateToastNotifier()` establishes the unpackaged-app notification registration and COM activator, and `ToastContentBuilder.Show()` sends the Ready Check toast. Tray/sound/window flash remain fallbacks when Windows notifications are unavailable or disabled.

## Verification per feature

- Build: `dotnet build Pickwise.sln -v minimal`.
- Tests: `dotnet run --project tests\Pickwise.Tests\Pickwise.Tests.csproj` (self-checks, 0 failures).
- Each feature adds one focused self-check in `tests/Pickwise.Tests/Program.cs`.
- Installer: run `Pickwise-Setup.exe --silent --target <temp>` and assert the exe + shortcut/registry entry.
- Manual League Client smoke steps are appended to README for features that touch live state.

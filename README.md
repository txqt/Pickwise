# Pickwise

Pickwise is a local Windows desktop companion for League of Legends. It connects to the running League Client through the local LCU API and lets the player perform explicit, user-clicked actions from a desktop window.

## Current MVP

- Detects the local League Client.
- Shows the current summoner.
- Creates Normal Draft 5v5, ARAM, or ARAM Mayhem lobbies from explicit player clicks.
- Starts or cancels matchmaking only from explicit player clicks.
- Shows live queue time, the client's queue estimate, and this session's recent queue waits.
- Shows Ready Check state.
- Lets the player click Accept or Decline.
- Plays a Windows sound, registers the unpackaged app under the stable `velopack.Pickwise` AUMID/COM toast activator and raises a Windows toast, and updates the app window/title/tray state when Ready Check appears.
- Shows Champion Select state.
- Shows the player's rank and the viewed champion's mastery level and points during Champion Select.
- Lets the player filter by role, search a champion, and click Pick or Ban.
- Shows the Champion Select phase countdown from the League Client timer.
- Shows the Current Summoner's Pickrate Sample for the viewed champion.
- Lets the player explicitly apply selected summoner spells and choose an existing rune page during Champion Select; Pickwise never creates or edits rune pages.
- Shows the current summoner profile, recent match history, match detail, per-metric deltas versus the player's recent-match average, and local match awards from LCU data.
- Filters match history by champion or queue and exports the visible matches to CSV.
- Opens a post-game recap of the latest match when a game ends.
- Summarizes the current session (matches, wins, losses, winrate, streak, duration) on Home.
- Shows Active Game state from local Live Client Data when available.
- Shows ARAM Mayhem champion and augment pickrate samples from the current summoner's recent matches.
- Shows cached Data Dragon champion icons when available; missing icons do not block app actions.
- Stays available from the system tray where supported with Accept/Decline quick actions; closing the window hides it, tray Exit quits it. Ctrl+Shift+A accepts a Ready Check from anywhere, or focuses the window otherwise.
- Reconnects automatically when the League Client restarts and returns to a valid screen instead of keeping stale state.
- Uses the League Client's `OnJsonApiEvent` stream to refresh state promptly, keeping HTTP polling as a fallback.
- Ships an English and Vietnamese UI (League Client text stays as the client provides it).
- Includes a Settings preference to start Pickwise with Windows and displays the app version with a link to GitHub Releases for updates.
- Writes local diagnostic and crash logs.

Pickwise does not auto-accept, auto-pick, auto-ban, automatically start matchmaking, run an overlay, store Riot credentials, or use a backend.

## Requirements

- Windows
- .NET 8 SDK
- League of Legends client

## Setup

Copy the example env file and add your Riot API key:

```powershell
Copy-Item .env.example .env
```

The current MVP uses the local League Client API. `RIOT_API_KEY` is reserved for later Riot Web API fallback features.

## Run

```powershell
dotnet run --project src\Pickwise\Pickwise.csproj
```

You can start Pickwise before or after opening the League Client. It waits until `LeagueClientUx` is running.

## Checks

```powershell
dotnet build Pickwise.sln -v minimal --no-restore
dotnet run --project tests\Pickwise.Tests\Pickwise.Tests.csproj --no-build
```

## Manual League Client smoke test

1. Start Pickwise before or after opening League Client.
2. Confirm Pickwise shows the current summoner after League Client is logged in.
3. Create a lobby from Mode Selection.
4. Click `Find Match` and confirm League Client starts queue.
5. Click `Cancel Search` and confirm League Client stops queue.
6. Click `Find Match` without a lobby and confirm Pickwise shows the LCU error without crashing.
7. Use Pickwise to Accept or Decline when ready check appears.
8. In champion select, filter by role, search a champion, and click Pick or Ban.
9. Confirm the Champion Select view shows the phase countdown and the Current Summoner's Pickrate Sample for the viewed champion.
10. Change the two spell selectors and click `Apply Spells`; verify the spells update in League Client. Choose a saved rune page and click its button; verify the selected page becomes current. Confirm neither action runs without a click.
11. Confirm the Pickrate Sample panel hides outside 5v5 champion select or when no champion is selected.
12. Open a profile, open Match Detail, and confirm KDA/CS/gold/damage deltas are shown against the player's recent-match average when a sample exists.
13. In Settings, toggle `Start with Windows` on and off; confirm the preference persists after restart and startup registration follows the toggle.
14. Disconnect internet and restart Pickwise to confirm missing champion icons show placeholders without blocking the app.
15. Close the Pickwise window and confirm it stays in the tray; use tray `Show Pickwise` and `Exit`.

## Publish test build

```powershell
dotnet publish src\Pickwise\Pickwise.csproj -c Release -r win-x64 --self-contained false
```

Run the output from:

```text
src\Pickwise\bin\Release\net8.0\win-x64\publish
```

## Package a release

Install the Velopack CLI once, then package the app:

```powershell
dotnet tool install -g vpk
.\scripts\package-release.ps1
```

The script creates a framework-dependent portable archive at `artifacts\Pickwise-win-x64.zip` and a Velopack setup/update release under `artifacts\releases`. It uses the app's project version; pass `-Version <version>` to override it for a release. Publish and upload the Velopack release files together so installed copies can update. The target machine needs the .NET 8 Desktop Runtime installed. Pickwise Settings shows the installed version and `Check for updates` opens the releases page.

## Install / download

Download `Pickwise-win-Setup.exe` from the [GitHub Releases page](https://github.com/txqt/Pickwise/releases) and run it to install per-user and create a Start Menu shortcut. Updates are distributed as new Velopack releases. Alternatively, download the portable zip, extract it, and run `Pickwise.exe` (the .NET 8 Desktop Runtime is required).

```text
https://github.com/txqt/Pickwise/releases
```

## Logs

```text
%LOCALAPPDATA%\Pickwise\diagnostic.log
%LOCALAPPDATA%\Pickwise\crash.log
```

Pickwise writes error and crash logs by default. Set `PICKWISE_DIAGNOSTIC_INFO=1` before starting the app to include verbose diagnostic info logs.

Champion icons are cached under:

```text
%LOCALAPPDATA%\Pickwise\champion-icons
```

## Known limitations

- Windows is the only tested target.
- Champion icons are best-effort Data Dragon assets; missing icons show placeholders.
- ARAM Mayhem is a temporary queue and may be unavailable outside Riot's rollout.
- Riot Web API fallback features are not implemented yet.
- Ready Check toasts use the stable `velopack.Pickwise` AUMID; the Windows notification service/settings must be available for the toast to display. Sound, app window/title, and tray tooltip remain additional alerts.

## Riot compliance notes

All write actions are explicit player commands. Pickwise does not make gameplay decisions for the player. See [docs/LCU-COMPLIANCE.md](docs/LCU-COMPLIANCE.md) for the current endpoint inventory.

Pickwise is not endorsed by Riot Games and does not reflect the views or opinions of Riot Games or anyone officially involved in producing or managing Riot Games properties. Riot Games and all associated properties are trademarks or registered trademarks of Riot Games, Inc.

Use [docs/RIOT-REGISTRATION.md](docs/RIOT-REGISTRATION.md) when filling the Riot Developer Portal app registration.

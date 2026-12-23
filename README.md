# Release Updater for Spotify

A small Windows app that keeps one Spotify playlist stocked with new releases from the artists you follow — automatically.

![Release Updater for Spotify — fresh start screen](docs/screenshot.png)

## What it does

- Signs in with **your own** Spotify account (no shared login, no shared app credentials — ever)
- Checks every artist you follow for new albums and singles released within a configurable lookback window (1–20 days)
- Also finds new tracks where a followed artist appears as a featured collaborator
- Deduplicates everything it finds and replaces the contents of one playlist you choose. The playlist is created as "not on your profile" (`public: false`, so it does not show on your profile or in search); Spotify's own apps still call such a playlist public, and the Web API has no way to make it private there. If you want it private, switch it in Spotify yourself.
- Speaks English and German: at the first start it takes the language of Windows, the language box in the settings changes it
- Writes a sortable HTML report of what was added, and what got skipped as a duplicate
- Keeps a list of songs you are waiting for and checks Spotify for them (the search icon): titles and artists are matched loosely, so a typo, a "feat." or a "- Remastered" does not hide a release; every match is marked as confident or similar
- Remembers where you found a waiting song: one link per row (double click opens it, Ctrl + double click changes it); only real web addresses are kept
- Imports and exports that list as Word, Excel, CSV or JSON, and pastes a table you copied from Word or Excel (hyperlinks come along); you choose which column is the title, the artist and the link, and Ctrl+Z undoes the last import or paste
- Describes the playlist with a text of up to 300 characters (three-line box, saved when you confirm it)
- Remembers the place and size of its windows
- Updates itself: a green button at the bottom of the window shows that a newer version is out

### The list of songs you are waiting for

![The list of songs you are waiting for, with links](docs/screenshot-unreleased.png)

Type the songs in (title and artist), or bring them in with the buttons below the list: import a file, paste a table from Word or Excel, export the list. The small link symbol at the end of a row is bright when the song has a link; a double click opens it, Ctrl + double click changes it.

## Requirements

- Windows 10/11, 64-bit
- A free Spotify account — **Spotify Premium is not required.** The app only reads your followed artists and manages a playlist; it never controls playback.
- Your own Spotify Client ID (free, takes about a minute — see below)

The published build is self-contained: it bundles the .NET runtime, so there's nothing else to install.

## Getting started

1. Download the latest release from the [Releases page](../../releases) and run `ReleaseUpdaterForSpotify.exe`.
2. Click the status button at the top (the red one, while the Client ID is missing) — it opens a short guide and copies the redirect URI you'll need.
3. Create a free app in the [Spotify Developer Dashboard](https://developer.spotify.com/dashboard), paste in the redirect URI, and copy the app's Client ID back into Release Updater for Spotify.
4. Sign in with your Spotify account.
5. Pick a playlist name and lookback window (and, if you like, a short description — the pencil unlocks a box until you confirm it), then press the green play button to update the playlist. The same button stops a run that is in progress.

## Why do I need my own Client ID?

Spotify requires every app to authenticate through its own registered application. Release Updater for Spotify doesn't ship with a shared one — each user creates their own free Spotify app and connects it directly to their own account. Nothing is shared with, or sent to, anyone but Spotify itself.

## Building from source

The app references [ErikwnkWFUI](https://github.com/Erik513/ErikwnkWFUI) and
[ErikwnkCore](https://github.com/Erik513/ErikwnkCore) as sibling
checkouts (`../ErikwnkWFUI` and `../ErikwnkCore` relative to this repo),
so clone all three next to each other first:

```bash
git clone https://github.com/Erik513/ErikwnkWFUI.git
git clone https://github.com/Erik513/ErikwnkCore.git
git clone https://github.com/Erik513/ReleaseUpdaterForSpotify.git
cd ReleaseUpdaterForSpotify
dotnet build ReleaseUpdaterApp.sln
```

Run the tests with:

```bash
dotnet test ReleaseUpdater.Core.Tests/ReleaseUpdater.Core.Tests.csproj
dotnet test ReleaseUpdaterGui.Tests/ReleaseUpdaterGui.Tests.csproj
```

The first covers the logic (Spotify access, matching, stores, texts); the second drives the two
controllers of the app with stand-ins for the windows, so nothing is shown on screen.

## License

[MIT](LICENSE), Copyright (c) 2026 Erik Wink.

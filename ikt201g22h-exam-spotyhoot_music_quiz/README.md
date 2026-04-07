# Spotyhoot Music Quiz — Exam Project

A real-time multiplayer music quiz game where a host picks a Spotify playlist and players join and answer questions about the currently playing track. Built for the IKT201G exam, autumn 2022.

## How it works

1. The **host** logs in with Spotify, picks a playlist, and starts a game
2. **Players** join via a game code and enter a nickname
3. The host plays tracks from the playlist using Spotify
4. Players guess the track name or artist from multiple choice options
5. Scores are updated in real time using SignalR

## Tech stack

| Layer | Technology |
|---|---|
| Back-end | ASP.NET Core 6, SignalR, Entity Framework Core, SQLite |
| Front-end | React (Create React App) |
| Integration | Spotify Web API |

---

## Prerequisites

- [.NET 6 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/6.0)
- [Node.js](https://nodejs.org/) v16 or later (includes npm)
- A Spotify account and a registered Spotify app (see below)

---

## Spotify setup

The app uses the Spotify API to fetch playlists and control playback. You need your own Spotify app credentials.

**Step 1** — Go to the [Spotify Developer Dashboard](https://developer.spotify.com/dashboard) and create an app (or use an existing one).

**Step 2** — In your app settings, add `http://localhost:3000/callback` as a Redirect URI and save.

**Step 3** — Copy your **Client ID** and **Client Secret** from the dashboard.

**Step 4** — Set them as environment variables in your terminal before starting the back-end:

```bash
export SPOTIFY_CLIENT_ID="your-client-id-here"
export SPOTIFY_CLIENT_SECRET="your-client-secret-here"
```

> These values are intentionally not stored in the source code. You must set them yourself each time you open a new terminal, or add them permanently to your `~/.bashrc` file.

---

## How to run

You need two terminals running at the same time — one for the back-end and one for the front-end.

### Terminal 1 — Back-end

```bash
export SPOTIFY_CLIENT_ID="your-client-id-here"
export SPOTIFY_CLIENT_SECRET="your-client-secret-here"

cd ikt201g22h-exam-spotyhoot_music_quiz/source/back-end
dotnet run
```

The back-end runs at [http://localhost:5188](http://localhost:5188).

The database (`app.db`) is created automatically on first run and is excluded from version control.

### Terminal 2 — Front-end

```bash
cd ikt201g22h-exam-spotyhoot_music_quiz/source/front-end
npm install
npm start
```

The front-end runs at [http://localhost:3000](http://localhost:3000). Open this in your browser to use the app.

> `npm install` only needs to be run once (or when dependencies change). After that, just `npm start`.

---

## Project structure

```
source/
  back-end/
    Controllers/
      SpotifyController.cs    # Spotify API integration (OAuth + playback)
      GameController.cs       # Game state management
      HostController.cs       # Host actions
    Hubs/
      GameHub.cs              # SignalR real-time hub
    Models/                   # Game, Player, Round, Score, Track, etc.
    Data/                     # EF Core context and initializer
    Program.cs
  front-end/
    src/
      components/             # React UI components
      api/                    # API call modules (game, host, spotify)
      hub/                    # SignalR connection
      util/                   # Shared utilities
appendices/
  Manual-Testing-SPYHT.pdf
  Product-vision.pdf
  Spotyhoot-Music-Quiz-Presentation.pdf
  Spyht-project-gantt.pdf
  SprintReports/              # Sprint reports from development
report.pdf                    # Final exam report
```

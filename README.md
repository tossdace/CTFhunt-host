# ProcessHunt CTF — Host (Presenter)

The presenter-side control panel for **ProcessHunt CTF 2.0**, a 15-minute digital forensics competition. Students get a Windows machine with a harmless background process running. Their job: find it in Task Manager, trace the executable, locate a `.dat` evidence file, decode the Base64 flag, and submit it. First valid flag wins.

This repo contains only what the presenter needs — no player binaries, no challenge data, no participant flags.

---

## What's Inside

```
ProcessHuntCTF-HOST/
├── Presenter.exe              # Main control panel (self-contained, ~184 MB)
├── HostConfig.json            # Competition defaults
├── AnswerKeys/
│   └── PrivateAnswers/        # Per-participant flags (PRESENTER ONLY)
├── Scoreboard/                # Exported CSV results
├── Logs/HostLogs/             # Timestamped activity logs
├── Data/
│   ├── Sessions/              # Competition state
│   └── Participants/          # Registered participants
├── Documentation/
│   └── Host-Manual.md         # Full presenter guide
└── SOURCE_CODE/
    └── ProcessHuntCTF.Host/   # WPF app source (C#, .NET 8)
```

---

## Quick Start

1. **Extract** this folder anywhere on the presenter machine (Windows 10/11 x64)
2. **Run** `Presenter.exe` — no install, no runtime needed
3. **Create a competition** — name it, set duration (default 15 min), optionally enable Demo Mode (15× speed)
4. **Add participants** — name is optional, each gets a unique ID like `PH2A1B3C4D`
4. **Generate player packages** — click **GENERATE PLAYER PACKAGE**, pick participants, choose output folder
5. **Distribute** — copy each `ProcessHunt_Player_<ID>/` folder to a participant machine
6. **Start** — hit **START CHALLENGE**; all timers begin together

---

## Presenter Workflow

| Action | Button | What Happens |
|--------|--------|--------------|
| New competition | **NEW COMPETITION** | Creates fresh session, generates ID |
| Add student | **ADD PARTICIPANT** | Optional name, auto-generates `PHxxxxxxxx` ID |
| Build packages | **GENERATE PLAYER PACKAGE** | Creates per-student folders with `ProcessHunt.exe`, `Worker.exe`, config, unique challenge |
| Begin | **START CHALLENGE** | Starts all timers, launches worker processes on each machine |
| Verify flag | **VERIFY FLAG** | Type student ID + submitted flag → ✅ VALID / ❌ INVALID / 🏆 WINNER |
| End | **END COMPETITION** | Finalizes rankings, locks submissions |
| Export | **EXPORT CSV** | Rank, ID, name, time, status, timestamp |
| Reset one | **RESET SELECTED** | New flag, new process name, new directory, fresh 15:00 |
| Cleanup all | **CLEANUP** | Kills only challenge workers, removes only challenge folders |

---

## Key Concepts

- **Each student gets a unique challenge** — different flag, different fictional process name (`GameCacheWorker.exe`, `PixelShaderHelper.exe`, etc.), different challenge directory, independent timer
- **Flags are cryptographically random** — `CTF{base64url}` format, 128 bits of entropy, Base64-encoded into the `.dat` evidence file
- **Timer is monotonic** — uses `Stopwatch`, unaffected by system clock changes, pauses, or popups
- **Demo Mode** — 15× accelerated timing (60 sec total) for testing; clearly labeled in UI
- **Answer keys stay private** — stored in `AnswerKeys/PrivateAnswers/`, never included in player packages

---

## Verifying Flags

1. Student tells you their **Participant ID** and **decoded flag** (e.g., `CTF{aBcDeFgHiJkLmNoPqRsTuVwXyZ}`)
2. Select them in the grid
3. Paste flag into **FLAG VERIFICATION** box, hit **VERIFY FLAG** (or Enter)
4. Results: ✅ **VALID** (timestamp recorded), ❌ **INVALID** (wrong or duplicate), 🏆 **WINNER** (first valid)

---

## Winner Logic

- First valid submission = **Rank 1 (WINNER)**
- Subsequent valids ranked by submission timestamp (millisecond precision)
- Non-submissions ranked after all submissions
- Tie-breaking is deterministic — impossible to have identical timestamps

---

## Troubleshooting

| Problem | Fix |
|---------|-----|
| `Worker.exe not found` | Re-run Package-Host.bat; ensure `Worker.exe` is in publish output |
| `challenge.json missing` | Student must run from their package folder, not a copy |
| Timer seems off | Uses `Stopwatch` (monotonic) — not system clock |
| Clues not appearing | Check `PlayerConfig.json` clue schedule |
| Flag rejected | Must match exactly: `CTF{...}` case-sensitive |
| Cleanup access denied | Run as same user who started the challenge |

Logs live in `Logs/HostLogs/HostLog_YYYYMMDD.txt`.

---

## Building from Source

```bash
cd SOURCE_CODE/ProcessHuntCTF.Host
dotnet publish -c Release -r win-x64 --self-contained true \
  -p:PublishSingleFile=true -p:PublishReadyToRun=true \
  -p:IncludeNativeLibrariesForSelfExtract=true
```

Output: `bin/Release/net8.0-windows/win-x64/publish/Presenter.exe`

Requires .NET 8 SDK (8.0.428+). Target: Windows 10/11 x64.

---

## Security Notes

- No admin rights required
- No persistence, no registry writes, no scheduled tasks
- No network connections (offline by default; optional localhost-only verification)
- Worker process is visible in Task Manager Details tab
- Cleanup only touches challenge-owned files and processes
- Answer keys never leave the HOST machine

---

## Credits

UI and application **made by tossdace**.
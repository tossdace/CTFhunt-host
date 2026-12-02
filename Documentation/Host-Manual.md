# HOST MANUAL - PROCESS HUNT CTF 2.0

**Presenter Control Panel Documentation**

---

## Table of Contents

1. [Installing HOST](#1-installing-host)
2. [Creating a Competition](#2-creating-a-competition)
3. [Generating Participant Packages](#3-generating-participant-packages)
4. [Distributing PLAYER](#4-distributing-player)
5. [Starting Challenges](#5-starting-challenges)
6. [Managing Participants](#6-managing-participants)
7. [Monitoring the Competition](#7-monitoring-the-competition)
8. [Verifying Flags](#8-verifying-flags)
9. [Determining Winners](#9-determining-winners)
10. [Exporting Results](#10-exporting-results)
11. [Resetting Challenges](#11-resetting-challenges)
12. [Cleaning Up](#12-cleaning-up)
13. [Troubleshooting](#13-troubleshooting)
14. [Answer Key & Investigation Route](#14-answer-key--investigation-route)

---

## 1. Installing HOST

### Requirements
- Windows 10/11 x64
- No .NET runtime required (self-contained)

### Installation
1. Extract the `HOST/` folder from the distribution package
2. Run `Presenter.exe`
3. The application will create necessary directories on first run:
   - `Data/` - Competition sessions and participants
   - `AnswerKeys/` - Private answer keys (PRESENTER ONLY)
   - `Scoreboard/` - Exported CSV results
   - `Logs/` - Host activity logs

### Configuration
Edit `HostConfig.json` to customize:
- `DefaultDurationMinutes`: Default challenge duration (default: 15)
- `DemoModeAccelerator`: Demo mode speed multiplier (default: 15x)
- `EnableNetworkVerification`: Enable local network submission (default: false)

---

## 2. Creating a Competition

1. Launch `Presenter.exe`
2. Click **NEW COMPETITION** button
3. Enter:
   - **Competition Name**: Descriptive name (e.g., "CS101 Lab Section A")
   - **Duration (Minutes)**: Challenge time limit (default: 15)
   - **DEMO MODE**: Check for accelerated testing (15x speed)
4. Click **CREATE**
3. Competition ID will be generated (e.g., `PHCTF2A1B3C4D`)

### Competition States
- **CREATED**: Just created, no participants yet
- **RUNNING**: Challenge started, timer active
- **COMPLETED**: Ended, results finalized
- **CANCELLED**: Manually stopped

---

## 3. Generating Participant Packages

### Add Participants
1. Click **ADD PARTICIPANT**
2. Enter optional **Participant Name** (for identification only)
3. **Computer Identifier** defaults to machine name
4. Click **ADD** - generates unique Participant ID (e.g., `PH2A1B3C4D`)

### Generate Player Packages
1. Click **GENERATE PLAYER PACKAGE**
2. Select participants (use **SELECT ALL** / **SELECT NONE**)
3. Choose **Output Directory** (default: Desktop/ProcessHuntCTF_Players)
4. Click **GENERATE**

### Package Contents (per participant)
```
ProcessHunt_Player_<ID>/
├── ProcessHunt.exe          # Player launcher
├── Worker.exe               # Background worker (renamed at runtime)
├── PlayerConfig.json        # Challenge configuration
├── challenge.json           # Unique challenge data
├── README.txt               # Quick instructions
```

### Unique Per Participant
- ✅ Unique Participant ID
- ✅ Unique fictional process name
- ✅ Unique challenge directory
- ✅ Unique CTF flag
- ✅ Independent 15-minute timer

---

## 4. Distributing PLAYER

### Copy to Participant Computers
- Copy each `ProcessHunt_Player_<ID>/` folder to participant's computer
- No installation required - run directly from folder
- Ensure `Worker.exe` stays in same directory as `ProcessHunt.exe`

### Network Distribution (Optional)
- Use shared network drive, USB, or local copy
- Each participant needs their own unique folder

---

## 5. Starting Challenges

1. Ensure all participants have their packages ready
2. Click **START CHALLENGE** in HOST
3. All participants' timers start simultaneously
4. HOST shows **RUNNING** status with countdown timer

### What Happens
- Challenge directories created in `%LOCALAPPDATA%\ProcessHuntCTF\Challenges\`
- `.dat` evidence file written with Base64-encoded flag
- Worker executable copied and renamed to fictional process name
- Worker process started (visible in Task Manager)

---

## 6. Managing Participants

### Participant Grid Columns
| Column | Description |
|--------|-------------|
| **ID** | Unique Participant ID |
| **NAME** | Optional name (or "unnamed") |
| **COMPUTER** | Machine identifier |
| **STATUS** | Current state (color-coded) |
| **STARTED** | Challenge start time |
| **SUBMITTED** | Flag submission time |
| **FLAG** | ✓ Valid / ✗ Invalid submission |
| **RANK** | Final ranking (1 = winner) |

### Status Colors
- 🟢 **Running** - Active challenge
- 🟡 **Submitted** - Flag submitted
- 🔵 **Completed** - Finished
- ⚪ **Registered/Generated** - Not started
- 🔴 **Disqualified** - Removed

### Selection
- Click a row to view participant details in right panel
- Right panel shows: identity, challenge info, timing, flag verification

---

## 7. Monitoring the Competition

### Dashboard Indicators
- **Competition Timer** - Countdown (green → yellow → red)
- **Participants** - Total count
- **Active/Completed** - Real-time counts
- **Status** - Current competition state

### Participant Details Panel
When a participant is selected:
- **Identity**: ID, Name, Computer
- **Challenge Info**: Challenge ID, Process Name, Directory, .dat filename
- **Timing**: Started, Elapsed, Submitted
- **Flag Verification**: Input field for manual verification
- **Answer Key (PRESENTER ONLY)**: Actual flag and encoded version

### Quick Actions
- **COPY DIR** - Copy challenge directory to clipboard
- **OPEN** - Open challenge directory in File Explorer

---

## 8. Verifying Flags

### Manual Verification (Default)
1. Participant tells you their **Participant ID** and **Flag**
2. Select participant in grid
3. Enter flag in **FLAG VERIFICATION** box
4. Click **VERIFY FLAG** or press Enter

### Results
- ✅ **VALID** - Flag matches, timestamp recorded
- ❌ **INVALID** - Flag doesn't match or already submitted
- 🏆 **WINNER** - First valid submission

### Duplicate Prevention
- Only first submission per participant accepted
- Subsequent attempts rejected

---

## 9. Determining Winners

### Automatic Ranking
1. First valid flag submission = **WINNER** (Rank 1)
2. Subsequent valid submissions ranked by submission time
3. Non-submissions ranked after all submissions

### Tie Handling
- Deterministic: based on recorded submission timestamps
- Millisecond precision ensures no true ties

### Scoreboard Display
| Rank | Participant ID | Name | Completion Time | Status |
|------|----------------|------|-----------------|--------|
| 1 | PH2A1B3C4D | Alice | 00:07:32 | WINNER |
| 2 | PH3F4E5D6C | Bob | 00:11:45 | SUBMITTED |

---

## 10. Exporting Results

1. Click **EXPORT CSV** anytime during/after competition
2. Choose save location and filename
3. CSV includes: Rank, Participant ID, Name, Completion Time, Status, Submission Time, Winner flag

### CSV Format
```csv
Rank,ParticipantId,ParticipantName,CompletionTime,Status,SubmittedAt,IsWinner
1,PH2A1B3C4D,Alice,00:07:32,WINNER,2024-01-15T10:07:32Z,True
2,PH3F4E5D6C,Bob,00:11:45,SUBMITTED,2024-01-15T10:11:45Z,False
```

---

## 11. Resetting Challenges

### Per-Participant Reset
1. Select participant in grid
2. Click **RESET SELECTED**
3. Confirm - generates NEW:
   - Unique flag
   - Fictional process name
   - Challenge directory
   - Timer reset to 15:00

### Use Cases
- Participant had technical issues
- Practice run before real competition
- Re-running for same participant

---

## 12. Cleaning Up

### Full Cleanup
Click **CLEANUP** to:
- Stop all challenge worker processes
- Remove all challenge directories
- Delete all `.dat` evidence files

### Safety
- Only processes with matching executable paths are terminated
- Only challenge-owned directories are removed
- No participant documents or unrelated files affected

### Confirmation Required
- Requires explicit confirmation
- Shows warning about permanent removal

---

## 13. Troubleshooting

| Issue | Solution |
|-------|----------|
| "Worker.exe not found" | Re-run Package-Host.bat, ensure Worker.exe in publish output |
| "Challenge.json missing" | Participant must run from their package folder |
| Timer inaccurate | Uses Stopwatch (monotonic), not system clock |
| Clues not showing | Check PlayerConfig.json clue schedule |
| Flag verification fails | Ensure exact format: `CTF{...}` case-sensitive |
| "Access denied" on cleanup | Run as same user who started challenge |

### Logs
Check `Logs/HostLogs/HostLog_YYYYMMDD.txt` for detailed activity.

---

## 14. Answer Key & Investigation Route

### Intended Investigation Path
```
Task Manager (Ctrl+Shift+Esc)
    → Details tab
        → Find unfamiliar process (fictional game-like name)
            → Right-click → Open file location
                → Find .dat file in that directory
                    → Open .dat file (Base64 text)
                        → Decode Base64
                            → Recover CTF{...} flag
```

### Flag Format
```
CTF{base64url_encoded_random_bytes}
Example: CTF{aBcDeFgHiJkLmNoPqRsTuVwXyZ}
```

### Base64 Decoding (Windows Built-in)
**PowerShell:**
```powershell
$encoded = Get-Content "filename.dat" -Raw
[System.Text.Encoding]::UTF8.GetString([Convert]::FromBase64String($encoded))
```

**Command Prompt:**
```cmd
certutil -decode filename.dat decoded.txt
type decoded.txt
```

### Answer Key Location
- **HOST Only**: `AnswerKeys/PrivateAnswers/AnswerKey_<ParticipantID>.json`
- Contains: Flag, EncodedFlag, ProcessName, ChallengeDirectory, DatFileName
- **NEVER DISTRIBUTE** to participants

---

## Quick Reference

| Hotkey | Action |
|--------|--------|
| Ctrl+N | New Competition |
| Ctrl+P | Add Participant |
| Ctrl+G | Generate Player Package |
| Ctrl+S | Start Challenge |
| Ctrl+E | Export CSV |
| F5 | Refresh UI |

---

**PROCESS HUNT CTF 2.0** - Investigate. Trace. Recover. 🎯
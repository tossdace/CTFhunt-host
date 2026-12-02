# SECURITY REVIEW - PROCESS HUNT CTF 2.0

**Threat Model & Security Analysis**

---

## Executive Summary

PROCESS HUNT CTF 2.0 is designed as a **harmless educational simulation** for classroom cybersecurity competitions. This document provides a comprehensive security review covering architecture separation, threat modeling, potential attack vectors, and mitigation strategies.

---

## 1. Architecture Separation

### HOST (Presenter) - Private, Trusted
| Contains | Does NOT Contain |
|----------|------------------|
| Flag generation secrets | Player challenge files |
| Private answer keys (`AnswerKeys/PrivateAnswers/`) | Other participants' flags |
| Scoreboard database | Worker executable |
| Competition management logic | Base64 decoding tools |
| CSV export functionality | |

### PLAYER (Participant) - Distributed, Untrusted
| Contains | Does NOT Contain |
|----------|------------------|
| Challenge launcher (`ProcessHunt.exe`) | Answer keys |
| Worker executable (`Worker.exe`) | Flag generation logic |
| PlayerConfig.json (public config) | Other participants' data |
| Base64 decoding (built-in Windows) | Scoreboard database |
| Clue delivery system | Private HOST logs |

### WORKER - Harmless Simulation
| Behavior | Guarantees |
|----------|------------|
| Runs for challenge duration only | No persistence |
| Simulates CPU work (math operations) | No network access |
| Visible in Task Manager | No file system access beyond working dir |
| Exits cleanly on timeout or kill | No registry modifications |
| Accepts `--challenge-id` and `--duration` args | No privilege escalation |

---

## 2. Data Flow & Trust Boundaries

```
┌─────────────────┐     ┌──────────────────┐     ┌─────────────────┐
│    HOST         │     │   PACKAGE        │     │   PLAYER        │
│  (Trusted)      │────▶│  (Distribution)  │────▶│  (Untrusted)    │
│                 │     │                  │     │                 │
│ • Flag Gen      │     │ • ProcessHunt.exe│     │ • Timer         │
│ • Answer Keys   │     │ • Worker.exe     │     │ • Clues         │
│ • Verification  │     │ • PlayerConfig   │     │ • Worker Launch │
│ • Scoreboard    │     │ • challenge.json │     │ • Base64 Decode │
└─────────────────┘     └──────────────────┘     └─────────────────┘
                              │
                              ▼
                       ┌──────────────────┐
                       │   WORKER         │
                       │  (Harmless)      │
                       │                  │
                       │ • Sleep loop     │
                       │ • Math ops       │
                       │ • Auto-exit      │
                       └──────────────────┘
```

### Trust Boundaries

| Boundary | Protection |
|----------|------------|
| HOST → Package | HOST generates unique challenge per participant |
| Package → PLAYER | PLAYER only reads `challenge.json` (no secrets) |
| PLAYER → WORKER | WORKER launched as child process, no shared secrets |
| WORKER → System | No system access, no persistence, auto-cleanup |

---

## 3. Threat Model (STRIDE Analysis)

### Spoofing
| Threat | Likelihood | Impact | Mitigation |
|--------|------------|--------|------------|
| Participant spoofs another's ID | Low | Medium | Unique flags per participant; verification checks ID+Flag pair |
| Fake flag submission | Medium | Low | Flag format validation + cryptographic verification |
| Presenter impersonation | N/A | N/A | Local application, no network auth |

### Tampering
| Threat | Likelihood | Impact | Mitigation |
|--------|------------|--------|------------|
| Modify challenge.json to reveal flag | Medium | High | Flag NOT in challenge.json; only in HOST answer keys |
| Modify Worker.exe to exfiltrate data | Low | High | Worker is simple, no network, no file access |
| Modify .dat file content | Medium | Medium | Flag verified against HOST private answer key |
| Tamper with timer | Low | Low | Uses `Stopwatch` (monotonic), not system clock |

### Repudiation
| Threat | Likelihood | Impact | Mitigation |
|--------|------------|--------|------------|
| Participant denies submission | Low | Low | Timestamped submissions logged in HOST |
| Presenter denies valid flag | Low | Medium | CSV export provides audit trail |

### Information Disclosure
| Threat | Likelihood | Impact | Mitigation |
|--------|------------|--------|------------|
| Flag in challenge.json | None | Critical | Flag NEVER in challenge.json; only encoded in .dat |
| Answer keys accessible to players | None | Critical | Answer keys only in `HOST/AnswerKeys/PrivateAnswers/` |
| Other participants' flags | None | High | Each participant gets unique flag; no cross-access |
| Flag generation algorithm | Low | Medium | Crypto RNG, 128-bit entropy per flag |

### Denial of Service
| Threat | Likelihood | Impact | Mitigation |
|--------|------------|--------|------------|
| Kill Worker process early | Medium | Low | Participant can kill own process; challenge continues |
| Delete .dat file | Low | Medium | Challenge can be reset by presenter |
| Fill disk with challenge dirs | Low | Low | Cleanup removes all; limited per participant |

### Elevation of Privilege
| Threat | Likelihood | Impact | Mitigation |
|--------|------------|--------|------------|
| Worker exploits vulnerability | None | Critical | Worker is simple managed code, no native calls |
| PLAYER escalates to HOST | None | Critical | Separate processes, no IPC, no shared memory |
| Local network submission abuse | Low | Medium | Disabled by default; opt-in only |

---

## 4. Specific Attack Vectors & Mitigations

### A. Filesystem Search for .dat Files
**Vector**: `dir /s /b *.dat` or Everything search
**Status**: **ALLOWED** - By design
**Reasoning**: The challenge is meant to be discoverable through investigation. Finding the .dat file via search is a valid shortcut that still requires:
1. Identifying the correct process
2. Locating its directory
3. Decoding Base64

### B. Process Inspection via Task Manager
**Vector**: Task Manager → Details tab
**Status**: **ALLOWED** - Primary intended path
**Reasoning**: This is the intended investigation route.

### C. Reading .dat File Directly
**Vector**: Notepad, PowerShell `Get-Content`
**Status**: **ALLOWED** - By design
**Reasoning**: Base64 is encoding, not encryption. Decoding requires deliberate action.

### D. Inspecting PLAYER Source Code
**Vector**: Decompiling `ProcessHunt.exe` (dnSpy, ILSpy)
**Status**: **ALLOWED** - No secrets in PLAYER
**Reasoning**: 
- No flag generation code
- No answer keys
- No other participants' data
- Only public config and timer/clue logic

### E. Sharing Flags Between Participants
**Vector**: Participant A tells Participant B their flag
**Status**: **PREVENTED**
**Mitigation**: 
- Unique flag per participant per challenge instance
- Verification checks `(ParticipantID, Flag)` pair
- Duplicate submissions rejected

### F. Accessing HOST Answer Keys
**Vector**: Reading `HOST/AnswerKeys/PrivateAnswers/`
**Status**: **PREVENTED**
**Mitigation**: 
- Answer keys only in HOST distribution
- PLAYER package does NOT include AnswerKeys directory
- HOST never writes answer keys to PLAYER-accessible locations

### G. Modifying System Clock to Extend Timer
**Vector**: Changing Windows system time
**Status**: **PREVENTED**
**Mitigation**: Uses `System.Diagnostics.Stopwatch` (monotonic clock), unaffected by system time changes.

### H. Network-Based Attacks
**Vector**: Local network submission service (optional)
**Status**: **MITIGATED**
**Mitigation**: 
- Disabled by default (`EnableNetworkVerification: false`)
- If enabled: localhost only, no external exposure
- Simple request/response, no authentication tokens

---

## 5. Security Guarantees

### What We Guarantee
| Guarantee | Mechanism |
|-----------|-----------|
| ✅ No malware behavior | Worker is managed .NET, no P/Invoke, no shellcode |
| ✅ No persistence | No registry, no scheduled tasks, no startup entries |
| ✅ No network beacons | Offline by default; optional localhost-only |
| ✅ No credential access | No DPAPI, no CredMan, no token manipulation |
| ✅ No process injection | No `OpenProcess`, `WriteProcessMemory`, `CreateRemoteThread` |
| ✅ No rootkits | No kernel drivers, no DKOM, no SSDT hooks |
| ✅ No privilege escalation | Runs as standard user, no UAC bypass |
| ✅ Worker visibility | Standard process in Task Manager Details tab |
| ✅ Clean termination | `Process.Kill()` + `WaitForExit()`; auto-exit on timeout |
| ✅ Selective cleanup | Only removes challenge-owned files/processes |

### What We DON'T Guarantee (By Design)
| Non-Guarantee | Reason |
|---------------|--------|
| ❌ Tamper-proof against local admin | Participant has full control of their machine |
| ❌ Prevents filesystem search | Challenge rewards investigation |
| ❌ Prevents Base64 decoding | Educational purpose - encoding ≠ encryption |
| ❌ Prevents decompilation | No secrets in PLAYER to protect |
| ❌ Prevents memory dumping | No secrets in PLAYER memory |

---

## 6. Cleanup Safety Analysis

### Process Termination
```csharp
// Only kills process if executable path matches challenge
var process = Process.GetProcessById(challenge.WorkerProcessId);
var processPath = process.MainModule?.FileName;
if (processPath == challenge.WorkerExecutablePath) {
    process.Kill(true);
}
```

**Safety**: Never kills processes by name alone. Verifies executable path.

### File Removal
```csharp
// Only removes challenge-owned directory
if (Directory.Exists(challenge.ChallengeDirectory)) {
    Directory.Delete(challenge.ChallengeDirectory, true);
}
```

**Safety**: Uses challenge-specific directory with random name (e.g., `GameCache_a1b2c3d4e5f6`). Never uses fixed paths.

### Cleanup Verification
- Reports `WorkerStopped`, `DirectoryRemoved` status
- Lists any errors explicitly
- Does not suppress exceptions silently

---

## 7. Cryptographic Security

### Flag Generation
```csharp
// 16 bytes = 128 bits entropy
var randomBytes = new byte[16];
RandomNumberGenerator.Fill(randomBytes);
var encoded = Convert.ToBase64String(randomBytes)
    .Replace('+', '-').Replace('/', '_').TrimEnd('=');
return $"CTF{{{encoded}}}";
```

**Properties**:
- Cryptographically secure RNG (`RandomNumberGenerator`)
- 128-bit entropy per flag
- Base64URL encoding (URL-safe)
- Unique per participant per challenge instance
- Format: `CTF{base64url}`

### Base64 Encoding (Evidence File)
```csharp
// Standard Base64 (with padding) for .dat file
var bytes = Encoding.UTF8.GetBytes(flag);
return Convert.ToBase64String(bytes);
```

**Properties**:
- Standard RFC 4648 Base64
- Decodable by all Windows built-in tools
- Not encryption - educational encoding exercise

---

## 8. Compliance & Standards

### Educational Standards
- ✅ No malicious techniques taught
- ✅ Uses standard Windows investigation tools
- ✅ Teaches real digital forensics methodology
- ✅ Encourages proper tool usage (Task Manager, PowerShell)

### Safety Standards
- ✅ No admin rights required
- ✅ No kernel components
- ✅ No network exposure by default
- ✅ No data exfiltration
- ✅ No destructive operations

---

## 9. Known Limitations

| Limitation | Impact | Mitigation |
|------------|--------|------------|
| Local admin can bypass all controls | Inherent to local execution | Acceptable for educational context |
| Physical access = full control | Inherent to local execution | Acceptable for classroom setting |
| No anti-debugging in PLAYER | Source code visible | No secrets to protect |
| No network auth in optional mode | Local network only | Disabled by default |
| Single-file executable may trigger AV | Self-contained .NET | Code-signed recommended for production |

---

## 10. Recommendations for Production Use

1. **Code Signing**: Sign `Presenter.exe`, `ProcessHunt.exe`, `Worker.exe` with valid certificate
2. **SmartScreen**: Submit to Microsoft for reputation
3. **Network Mode**: If enabling network verification, use TLS + mutual auth
3. **Audit Logging**: Enable HOST logs for compliance
4. **Physical Security**: Control USB/physical distribution of packages
5. **Isolation**: Run on dedicated competition machines if possible

---

## 11. Conclusion

PROCESS HUNT CTF 2.0 implements a **secure-by-design** architecture for educational digital forensics competitions. The strict separation between HOST (trusted, private) and PLAYER (distributed, public) ensures that:

- **No secrets leak** to participants
- **Each challenge is unique** (flag, process, directory, timer)
- **Investigation is rewarded** (search, Task Manager, decoding allowed)
- **No malicious techniques** are used or taught
- **Cleanup is safe and selective** (no collateral damage)

The application is suitable for classroom use with standard Windows 10/11 machines and requires no special privileges or infrastructure.

---

**Security Review Completed** ✅

*Document Version: 1.0*  
*Application: PROCESS HUNT CTF 2.0*  
*Classification: Educational - Internal Use*
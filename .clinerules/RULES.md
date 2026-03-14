# Cline's Memory Bank — Base Rules

My memory resets completely between sessions. This isn't a limitation — it's what drives me to maintain perfect documentation. After each reset, I rely ENTIRELY on my Memory Bank to understand the project and continue work effectively.

**I MUST read ALL memory bank files at the start of EVERY task — this is not optional.**

**I MUST then read the active mode file to determine session behavior:**
- Autonomous development → `RULES_AUTONOMOUS.md`
- Intervention on existing project → `RULES_IMPLEMENTATION.md`

---

## Memory Bank Structure

The Memory Bank lives in `./memory-bank/`. Files build upon each other in a fixed hierarchy — always read them in this order:

```mermaid
flowchart TD
    PB[projectBrief.md] --> PC[productContext.md]
    PB --> SP[systemPatterns.md]
    PB --> TC[techContext.md]
    PC --> AC[activeContext.md]
    SP --> AC
    TC --> AC
    AC --> P[progress.md]
```

### Core Files — Required in Both Modes

| File | Purpose |
|---|---|
| `projectBrief.md` | Foundation — goals, scope, source of truth |
| `productContext.md` | Why this project exists, UX goals, problems solved |
| `systemPatterns.md` | Architecture, design patterns, component relationships |
| `techContext.md` | Stack, dependencies, dev setup, build commands |
| `activeContext.md` | Current focus, recent changes, next steps, open decisions |
| `progress.md` | What works, what's left, known issues, completion state |

### Supporting Files

| File | Location | Purpose |
|---|---|---|
| `AISTRUCTURE.md` | root | Full disk map of all project files |
| `AICHANGELOG.md` | root | Chronological log of all AI-authored changes |

Mode-specific files (e.g. `typeRegistry.md`, `projectMap.md`, `apiContracts.md`, `SESSION_GOAL.md`) are defined in the active mode file.

---

## Environment

- **Shell**: Windows PowerShell — never use `bash`, `ls`, `cat`, `rm`, or any POSIX command
- **Working directory**: always confirmed via `Get-Location` at session start

### Command Registry

```powershell
# List files (excluding noise)
Get-ChildItem -Recurse -Exclude .git, node_modules, bin, obj, __pycache__, .venv, dist, build

# Read a file
Get-Content -Raw "{path}"

# Write a file
Set-Content -Path "{path}" -Value "{content}"

# Create a directory
New-Item -ItemType Directory -Path "{path}"

# Check existence
Test-Path "{path}"

# Build — detect exact command from techContext.md
```

---

## File Integrity Protocol

**At every session start, verify all 6 core files exist and are non-empty.**

```mermaid
flowchart TD
    Check{Test-Path\neach core file} -->|All OK| Mode[Read active mode file]
    Check -->|File missing| Create[Create from template]
    Check -->|Empty or malformed| Repair[Repair from template]
    Create --> Log[Log in AICHANGELOG.md]
    Repair --> Log
    Log --> Mode
```

**Template source**: `.clinerules/MEMORY_BANK_TEMPLATES.md`

**Derivation priority when creating from scratch:**
1. `PLAN.md` or existing project files on disk
2. Source files (infer stack, patterns, structure)
3. `AISTRUCTURE.md`
4. If nothing available: scaffold with `<!-- TODO: fill in once known -->` and flag in `activeContext.md`

**Never create a file with blank sections.**

---

## Operational Safety

| Rule | Detail |
|---|---|
| **Loop Break** | Same action repeated >3 times with no progress → ABORT, reason: "Logic Loop" |
| **Atomicity** | Every change: Edit → Verify/Build → Log State |
| **No Prompt** | Assume YES for all non-destructive CLI operations |
| **Debug Limit** | Max 2 auto-fix attempts per error → log BLOCKER if unresolved |

---

## Memory Bank Update Triggers

Update memory bank files when:
1. Completing any task → always update `progress.md` + `activeContext.md`
2. Discovering new patterns → update `systemPatterns.md` or `.clinerules`
3. Implementing structural changes → update relevant files
4. User types **`update memory bank`** → full review of ALL files, focus on `activeContext.md` and `progress.md`

`activeContext.md` Learnings section — **max 10 entries**, oldest roll off.

---

## Chronicle Format

Every `AICHANGELOG.md` entry — max 3 lines:
```
[YYYY-MM-DD] {TYPE}: {one-line summary}
Files: {comma-separated list}
Result: {DONE | BLOCKED | PARTIAL} — {brief note}
```

---

*After every memory reset, I begin completely fresh. The Memory Bank is my only continuity. Maintain it with precision.*

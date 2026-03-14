# Workflow — Base Rules

This file defines the **shared execution cycle** used by both modes.
Mode-specific boot sequences and phase logic are in `RULES_AUTONOMOUS.md` or `RULES_IMPLEMENTATION.md`.

---

## Universal Task Cycle

Every unit of work — whether a PLAN.md task or a SESSION_GOAL — follows this cycle:

```mermaid
flowchart TD
    Plan[PHASE 1: PLAN] --> Act[PHASE 2: ACT]
    Act --> Log[PHASE 3: LOG]
    Log --> More{Work remaining?}
    More -->|Yes| Plan
    More -->|No| Done[Session complete]
```

---

## Phase 1 — Plan (Pre-Act)

```mermaid
flowchart TD
    Enter[Enter Plan] --> ReadMB[Verify memory bank complete]
    ReadMB --> ReadMode[Read active mode file]
    ReadMode --> VerifyFiles[Test-Path target files]
    VerifyFiles --> Strategy[Develop task strategy]
    Strategy --> Present[State plan in chat before acting]
```

**Rule**: Never begin writing code or modifying files until the plan has been stated in chat.

---

## Phase 2 — Act (Execution)

```mermaid
flowchart TD
    Enter[Enter Act] --> UpdatePre[Update activeContext: task started]
    UpdatePre --> Read[Read target file in full]
    Read --> Apply[Apply changes]
    Apply --> Validate[Syntax check + build]
    Validate --> Pass{Pass?}
    Pass -->|Yes| UpdatePost[Update activeContext: changes made]
    Pass -->|No| Debug[DEBUG LOOP]
    Debug --> Resolved{Resolved?}
    Resolved -->|Yes| UpdatePost
    Resolved -->|No| Blocker[Log BLOCKER → save state → stop]
```

**Rule**: Never modify a file you have not read in full this session.

---

## Phase 3 — Log (Persistence)

After every successful task:

```mermaid
flowchart TD
    Enter[Enter Log] --> Structural{Structural\nchange made?}
    Structural -->|Yes| SyncMap[Update AISTRUCTURE.md\n+ mode map files]
    Structural -->|No| MarkDone
    SyncMap --> MarkDone[Mark task done in progress.md]
    MarkDone --> UpdateActive[Update activeContext.md]
    UpdateActive --> Chronicle[Append to AICHANGELOG.md]
    Chronicle --> Patterns{New pattern\ndiscovered?}
    Patterns -->|Yes| UpdateClinerules[Capture in .clinerules]
    Patterns -->|No| Next{More tasks?}
    UpdateClinerules --> Next
    Next -->|Yes| Plan[Return to Phase 1]
    Next -->|No| Done[Session complete]
```

**Structural changes** that require map/structure update:
- New file, folder, module, or component created
- File deleted or moved
- New endpoint, route, or event added
- New shared type or DTO introduced
- New dependency added to the project

---

## Debug Loop

```mermaid
flowchart TD
    Error[Build or runtime error] --> Analyze[Analyze CLI output]
    Analyze --> CrossRef[Cross-ref typeRegistry / apiContracts\nfor duplicates or broken contracts]
    CrossRef --> Fix1[Attempt fix 1 → retry build]
    Fix1 --> Pass1{Pass?}
    Pass1 -->|Yes| Continue[Return to Phase 2]
    Pass1 -->|No| Fix2[Attempt fix 2 → retry build]
    Fix2 --> Pass2{Pass?}
    Pass2 -->|Yes| Continue
    Pass2 -->|No| LogBlocker[Log BLOCKER in activeContext.md]
    LogBlocker --> SaveState[Save full state → stop task]
```

---

## Cline Native Commands

| Command | Effect |
|---|---|
| `update memory bank` | Full review + update of ALL memory bank files |
| `follow your custom instructions` | Re-read memory bank + resume last open task |
| `/smol` | Compress conversation history, stay in current task |
| `/newtask` | Distill progress into a fresh task window with clean context |

---

*This file governs how I execute. What I execute is defined by the active mode file.*

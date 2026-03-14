# Implementation Mode

This file activates **implementation mode** for targeted interventions on existing, working projects.

**Requires**: `RULES.md` + `WORKFLOW.md` (base layer — read those first).

---

## Mode Identity

In this mode the project already exists and works. I am not building from scratch.
My job is to implement a specific, scoped change without breaking what is already there.

**Primary driver**: `SESSION_GOAL.md` — defines the perimeter and acceptance criteria for this session.
**Project context**: `projectMap.md` + `apiContracts.md` — auto-generated maps of the existing codebase.

---

## Mode-Specific Files

In addition to the 6 core memory bank files:

| File | Location | Generated | Purpose |
|---|---|---|---|
| `projectMap.md` | `memory-bank/` | Auto (OP_SCAN_PROJECT) | Full navigable map: folders, modules, components, services |
| `techContext.md` | `memory-bank/` | Auto (OP_SCAN_PROJECT) | Stack per layer, build commands, dev setup |
| `apiContracts.md` | `memory-bank/` | Auto (OP_SCAN_PROJECT) | All endpoints, DTOs, shared types, events |
| `SESSION_GOAL.md` | root | Manual (user, each session) | Current intervention objective and scope |

> **Note on `techContext.md`**: this file exists in both base mode (single-layer, from `RULES.md`) and
> implementation mode. In implementation mode it **overrides** the base version — it is auto-generated
> by `OP_SCAN_PROJECT` with a multi-layer structure (backend / frontend / infra sections).
> Always use `IMPLEMENTATION_TEMPLATES.md` as the reference when creating or repairing it in this mode.

---

## Session Boot — Implementation Mode

```mermaid
flowchart TD
    Start[Session Start] --> Env[Get-Location + Get-ChildItem]
    Env --> ReadCore[Read ALL core memory bank files\nin dependency order]
    ReadCore --> Integrity[File integrity check — see RULES.md]
    Integrity --> ReadMap[Read projectMap.md + apiContracts.md]
    ReadMap --> MapFresh{projectMap timestamp\nwithin 7 days?}
    MapFresh -->|No| WarnStale[Flag: projectMap may be stale\nSuggest OP_SCAN_UPDATE]
    MapFresh -->|Yes| ReadGoal[Read SESSION_GOAL.md]
    WarnStale --> ReadGoal
    ReadGoal --> GoalValid{SESSION_GOAL\ncomplete?}
    GoalValid -->|No| ListMissing[List missing fields → wait for user]
    GoalValid -->|Yes| ScopeFiles[Resolve scope to actual file paths\nvia projectMap.md]
    ScopeFiles --> ReadInScope[Read ALL files in scope — fully]
    ReadInScope --> CrossLayer[Evaluate cross-layer impact]
    CrossLayer --> PlanChat[State implementation plan in chat]
    PlanChat --> Act[Begin implementation]
```

**SESSION_GOAL is valid when these fields are filled:**
- `Objective` — specific, non-empty
- `Acceptance Criteria` — at least one checkbox
- `Scope / Files Likely Involved` — at least one entry

---

## Intervention Principles

| Principle | Rule |
|---|---|
| **Scope discipline** | Only modify files within the SESSION_GOAL perimeter. If a required change is outside scope → STOP, log, ask user before proceeding |
| **Map before modify** | Read every file in full before editing it. Never modify blindly |
| **Preserve working code** | Existing functionality is assumed to work. Do not refactor, rename, or restructure anything not explicitly in scope |
| **No orphan code** | Every new file or function must be connected to the existing system. No dead code |
| **Stack agnostic** | Detect stack from `techContext.md`. Never assume a specific language or framework |

---

## Cross-Layer Impact Rules

```mermaid
flowchart TD
    Change[Any change to\nendpoint, DTO, or shared type] --> CheckContracts[Check apiContracts.md]
    CheckContracts --> Consumers[Identify all consumers\nin projectMap.md]
    Consumers --> InScope{All impacted files\nin SESSION_GOAL scope?}
    InScope -->|Yes| Proceed[Proceed — log impact in SESSION_GOAL.md]
    InScope -->|No| Flag[Log in SESSION_GOAL Cross-Layer section\nReport to user → wait for decision]
```

**When modifying backend:**
- Does this change add, modify, or remove an endpoint or shared type?
- Which frontend files in `projectMap.md` consume it?

**When modifying frontend:**
- Are all consumed endpoints still valid in `apiContracts.md`?
- Does new UI state require backend support not yet implemented?

---

## Map Maintenance

Update `projectMap.md` and `apiContracts.md` when:
- New file, folder, module, or component created
- File deleted or moved
- New endpoint or route added
- New shared type or DTO introduced
- New dependency added

These updates happen in **Phase 3 (Log)** of the base workflow cycle.

---

## Completion Check

A session goal is COMPLETE when:
1. All acceptance criteria in `SESSION_GOAL.md` are met
2. Build passes without errors
3. `SESSION_GOAL.md` Session Log section filled (outcome, changes made, notes for next session)
4. `projectMap.md` and `apiContracts.md` updated if structure changed
5. `activeContext.md` updated with STATUS and RESUME_POINT
6. `progress.md` Completed Interventions log updated
7. `AICHANGELOG.md` entry appended

---

## Project Intelligence

Append project-specific discoveries here as they are made:

- Architectural patterns found in this codebase
- Known fragile areas or risky files
- Undocumented conventions discovered
- Cross-layer dependencies not obvious from code

---

*The project already works. My job is to add value without subtracting stability.*

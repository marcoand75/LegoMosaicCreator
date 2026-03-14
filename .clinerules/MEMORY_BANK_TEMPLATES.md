# Memory Bank — Templates & Compilation Guide

This file is read by Cline whenever it needs to **create or repair** a memory bank file.
Every template below defines the exact structure, section purpose, and quality rules for each core file.

**When to use this file:**
- A core memory bank file is missing → create it from the template below
- A file exists but is empty or malformed → repair it using the template as reference
- MEMORY_INIT_PROTOCOL is executing → use all templates to scaffold the full memory bank

---

## Creation Rules (apply to ALL files)

1. **Never create a file with empty sections.** If information is not yet available, write `<!-- TODO: fill in once known -->` and flag it in `activeContext.md`.
2. **Derive content from available sources** in this priority order: `PLAN.md` → existing source files → `AISTRUCTURE.md` → disk scan.
3. **Write in plain English** (or the project's primary language). No jargon unless it's a technical term with a specific meaning.
4. **Do not copy-paste PLAN.md wholesale** into these files. Synthesize and restructure.
5. After creating any file, log the creation in `AICHANGELOG.md`.

---

## `projectBrief.md`

**Purpose:** Foundation of the entire memory bank. Every other file derives from this one.
Updated: rarely — only when project scope changes fundamentally.

```markdown
# Project Brief

## Project Name
<!-- Full name of the project -->

## One-Line Description
<!-- What this project does in one sentence -->

## Core Goals
<!-- 3–5 bullet points: what success looks like -->
- 
- 
- 

## Scope — In
<!-- What is explicitly included in this project -->
- 
- 

## Scope — Out
<!-- What is explicitly excluded (prevents scope creep) -->
- 
- 

## Key Constraints
<!-- Technical, business, timeline, or resource constraints -->
- 

## Source of Truth
<!-- Pointer to PLAN.md and any other authoritative documents -->
See: ./PLAN.md
```

**Quality check before saving:**
- [ ] One-line description is specific, not generic ("a web app" is not acceptable)
- [ ] Scope-Out has at least one entry
- [ ] No section is empty

---

## `productContext.md`

**Purpose:** Explains *why* the project exists. Helps Cline make product-appropriate decisions.
Updated: when user needs or UX goals change.

```markdown
# Product Context

## Problem Statement
<!-- What problem does this project solve? Who has this problem? -->

## Target Users
<!-- Who will use this? Be specific (e.g. "internal finance team of 5 people", not "users") -->

## User Goals
<!-- What do users want to accomplish? -->
- 
- 

## UX Principles
<!-- How should the product feel? Key UX decisions -->
- 

## Non-Goals (User-Facing)
<!-- What user needs are explicitly not addressed -->
- 

## Success Metrics
<!-- How do we know the product is working? -->
- 
```

---

## `techContext.md`

**Purpose:** Technical ground truth. The `BUILD_COMMAND` field here is used by OP_VERIFY.
Updated: when stack, dependencies, or setup changes.

```markdown
# Tech Context

## Stack

| Layer | Technology | Version |
|---|---|---|
| Language | <!-- e.g. TypeScript --> | <!-- e.g. 5.4 --> |
| Runtime | <!-- e.g. Node.js --> | <!-- e.g. 20 LTS --> |
| Framework | <!-- e.g. Next.js --> | <!-- e.g. 14 --> |
| Database | <!-- e.g. PostgreSQL --> | <!-- e.g. 16 --> |
| ORM | <!-- e.g. Prisma --> | <!-- e.g. 5.x --> |

## Build Command
<!-- Used by OP_VERIFY audit. Must be exact. -->
```
<!-- e.g. npm run build | dotnet build | cargo build -->
```

## Dev Setup
<!-- Steps to get the project running locally from scratch -->
1. 
2. 
3. 

## Key Dependencies
<!-- Only list dependencies that affect architecture or have notable constraints -->
| Package | Purpose | Notes |
|---|---|---|
| | | |

## Environment Variables
<!-- List required env vars (values go in .env, not here) -->
| Variable | Purpose | Required |
|---|---|---|
| | | Yes/No |

## Technical Constraints
<!-- Performance requirements, browser support, platform limits, etc. -->
- 

## Known Technical Debt
<!-- Shortcuts taken, areas that need future refactoring -->
- 
```

---

## `systemPatterns.md`

**Purpose:** Architecture and design decisions. Prevents Cline from re-inventing patterns already established.
Updated: when architecture evolves or new patterns are adopted.

```markdown
# System Patterns

## Architecture Overview
<!-- High-level description: monolith? microservices? layered? event-driven? -->

## Directory Structure
<!-- Key folders and what lives in each -->
```
src/
├── <!-- folder --> — <!-- purpose -->
├── <!-- folder --> — <!-- purpose -->
└── <!-- folder --> — <!-- purpose -->
```

## Core Design Patterns
<!-- Patterns actively used in this codebase -->
| Pattern | Where Used | Rationale |
|---|---|---|
| | | |

## Component / Module Relationships
<!-- How major parts of the system interact. Use plain text or Mermaid. -->

## Data Flow
<!-- How data moves through the system: input → processing → output -->

## Critical Implementation Paths
<!-- Paths that must not be broken. High-risk areas. -->
- 

## API Contracts
<!-- Key interfaces, endpoints, or event schemas -->
- 

## Patterns to AVOID
<!-- Anti-patterns identified in this project. Don't repeat these. -->
- 
```

---

## `activeContext.md`

**Purpose:** The live working memory. Updated before and after every task.
Keep lean — max 10 entries in Learnings. Older entries roll off.

```markdown
# Active Context

## STATUS
<!-- ACTING | PAUSED | BLOCKED -->
PAUSED

## CURRENT_TASK
<!-- Task ID and full title -->
None

## RESUME_POINT
<!-- The exact next action to take when resuming. Be precise. -->
<!-- e.g. "Edit src/auth/login.ts — add refresh token validation on line 42" -->
Read progress.md and identify first TODO task.

## CONTEXT_SUMMARY
<!-- 3–5 sentences: what was accomplished in the last session -->
Memory bank initialized.

## Recent Changes
<!-- Bullet list, newest first. Keep last 10 max. -->
- [YYYY-MM-DD] Memory bank created from PLAN.md

## Next Steps
<!-- Ordered — what comes immediately after RESUME_POINT -->
1. 
2. 
3. 

## Active Decisions
<!-- Open questions, pending choices, awaiting input -->
- 

## Blockers
<!-- Anything preventing progress. Include error messages if relevant. -->
None

## Learnings & Patterns
<!-- Project-specific insights discovered during work. Max 10 entries. -->
- 
```

**Quality check before saving:**
- [ ] RESUME_POINT is specific enough that a cold-start session can act on it immediately
- [ ] STATUS is one of the three valid values
- [ ] Learnings section has ≤ 10 entries (trim oldest if over)

---

## `progress.md`

**Purpose:** Single source of truth for what is done and what remains.
Updated: after every completed or blocked task.

```markdown
# Progress

## Overall Completion
<!-- Percentage and brief narrative -->
0% — Project initialized, no tasks completed yet.

## What Works
<!-- Verified, tested, complete features or components -->
- Nothing completed yet.

## In Progress
<!-- Format: [TASK-ID] Title — brief current status -->
- 

## TODO
<!-- Derived from PLAN.md. Format: [TASK-ID] Title -->
- 

## Blocked
<!-- Format: [TASK-ID] Title — reason blocked — since [date] -->
- None

## Known Issues
<!-- Bugs, regressions, tech debt items discovered -->
- None

## Decision History
<!-- Key decisions made and why. Permanent record — do not trim. -->
| Date | Decision | Rationale |
|---|---|---|
| | | |
```

---

## `typeRegistry.md` (optional)

**Purpose:** Prevents duplicate types and internal leaks across modules.
Create only if the project uses typed languages (TypeScript, C#, Java, etc.).

```markdown
# Type Registry

## Conventions
<!-- Naming rules for this project -->
- 

## Public Types (exported)
<!-- Types/interfaces exposed outside their module -->
| Name | File | Description |
|---|---|---|
| | | |

## Internal Types (not exported)
<!-- Types scoped to a single module — must NOT be re-declared elsewhere -->
| Name | File | Scope |
|---|---|---|
| | | |

## Enums & Constants
| Name | File | Values |
|---|---|---|
| | | |

## Known Conflicts / Resolved Duplicates
<!-- Record resolved naming collisions so they don't recur -->
| Name | Resolution | Date |
|---|---|---|
| | | |
```

---

## Repair Protocol

If Cline detects a file exists but is malformed or missing required sections:

1. Read the existing file with `Get-Content -Raw`
2. Load the template for that file from this document
3. Merge: map existing content into the correct template sections
4. For any section with no mappable content, insert `<!-- TODO: fill in once known -->`
5. Write the repaired file back
6. Log the repair in `AICHANGELOG.md`:
   ```
   [YYYY-MM-DD] REPAIR: memory-bank/{filename} — restructured to v2 template.
   ```

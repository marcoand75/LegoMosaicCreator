# Active Context

## STATUS
PAUSED

## CURRENT_SESSION_GOAL
None — project onboarding completed

## RESUME_POINT
Define SESSION_GOAL.md for next intervention, then run OP_START_SESSION.

## CONTEXT_SUMMARY
Memory bank initialized from project scan. No implementation work done yet. Analyzed structure: single-layer C# Windows Forms app for Lego mosaic generation. Generated projectMap, techContext, apiContracts, and AISTRUCTURE based on file analysis.

## Recent Changes
- [2026-03-14] Project onboarding: Created memory-bank directory and core files (projectBrief, projectMap, techContext, apiContracts); generated AISTRUCTURE.md.

## Cross-Layer Impacts Logged
- None

## Active Decisions
- None

## Blockers
None

## Learnings & Patterns
- Monolithic structure: All logic in static classes under src/; no layered architecture.
- Localization via simple JSON and custom parser; supports EN/IT.
- Image processing relies on System.Drawing; CIELab for accurate color matching.
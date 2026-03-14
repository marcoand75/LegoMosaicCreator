# AISTRUCTURE - Project File Structure
_Last scan: 2026-03-14 13:20_

This file provides a comprehensive map of all project files (excluding .clineignore patterns like bin/, obj/, node_modules, etc.). Each entry includes path, type, and brief purpose/summary.

## Root Directory (e:\VS SOURCE\repos\LegoMosaicCreator)
- **.clinerules/** (Directory) - Cline configuration and templates
  - IMPLEMENTATION_TEMPLATES.md - Templates for implementation mode memory bank files
  - MEMORY_BANK_TEMPLATES.md - Templates for base memory bank files
  - RULES.md - Base rules for Cline's memory bank and operations
  - RULES_IMPLEMENTATION.md - Rules specific to implementation mode
  - WORKFLOW.md - Shared workflow cycle for tasks
- **.vscode/** (Directory) - VS Code workspace settings
  - settings.json - Editor configurations (e.g., formatting)
- **LegoMosaicCreator.sln** (Solution File) - Visual Studio solution file; references src/LegoMosaicCreator.csproj
- **README.md** (Markdown) - Project description, features, installation, bilingual (EN/IT)
- **.clineignore** (Ignore File) - Excludes files from Cline context (e.g., bin/, obj/)
- **.gitattributes** (Git Config) - Git attributes for line endings, etc.
- **.gitignore** (Ignore File) - Standard Git ignores for .NET project

## src/ (Source Directory) - Core Application Code
- **ColorHelper.cs** (C# Class) - Manages Lego color palette (hardcoded list), RGB to CIELab conversion, nearest color matching via Euclidean distance
- **Form1.cs** (C# Form) - Main UI: image loading/cropping, settings (grid, filters, preview options), generation, export; handles events and state
- **Form1.Designer.cs** (C# Designer) - Auto-generated UI layout for Form1 (controls like buttons, trackbars, pictureboxes)
- **Form1.resx** (Resource) - Embedded resources for Form1 (e.g., icons, strings)
- **lang_en.json** (JSON) - English localization strings for UI (key-value pairs)
- **lang_it.json** (JSON) - Italian localization strings for UI (key-value pairs)
- **LegoMosaicCreator.csproj** (Project File) - .NET project config: targets .NET 4.7.2, WinExe output, includes all source files, standard references (System.Drawing, Windows.Forms)
- **LocalizationManager.cs** (C# Static Class) - Loads JSON localization files, provides GetString(key) for UI text
- **MosaicGenerator.cs** (C# Static Class) - Core logic: image processing (contrast/saturation), sampling, dithering (Floyd-Steinberg in CIELab), preview rendering, TXT/HTML export
- **PieceType.cs** (C# Enum) - Defines piece rendering types: Round (studs), Square (tiles)
- **Program.cs** (C# Entry Point) - Application startup: enables visual styles, runs Form1
- **ProjectState.cs** (C# Class) - Holds app state (image path, board size, settings) for save/load
- **SimpleJson.cs** (C# Static Class) - Basic JSON serializer/deserializer for dictionaries (used in localization)
- **Properties/** (Directory) - .NET project properties
  - **AssemblyInfo.cs** (C#) - Assembly metadata (title, version, etc.)
  - **Resources.Designer.cs** (C# Generated) - Accessor for embedded resources
  - **Resources.resx** (Resource) - Default embedded resources (empty or defaults)
  - **Settings.Designer.cs** (C# Generated) - Accessor for app settings
  - **Settings.settings** (Settings) - User-scoped settings (e.g., window state; empty)

## Build/Output Directories (Excluded from Scan)
- **src/bin/** - Build outputs (e.g., LegoMosaicCreator.exe, .pdb); ignored
- **src/obj/** - Intermediate build files (e.g., caches, resources); ignored

## Summary
- Total Source Files: ~15 (C# classes, JSON, config)
- Languages: C# (100%)
- Architecture: Monolithic desktop app; no separation of concerns beyond static classes
- Key Patterns: Event-driven UI (Windows Forms), in-memory image processing (System.Drawing)
# Project Map
_Last scan: 2026-03-14 13:20_

## Solution Overview

| Layer | Path | Technology | Purpose |
|---|---|---|---|
| Desktop | src/ | C# Windows Forms .NET Framework 4.7.2 | Monolithic application for image-to-Lego mosaic generation, including UI, processing logic, and export features |

---

## Backend Map

### Entry Points
| File | Purpose |
|---|---|
| src/Program.cs | Application entry point (Main method launches Form1) |
| src/Form1.cs | Main UI form handling all user interactions |

### Modules / Namespaces
| Module | Path | Responsibility |
|---|---|---|
| LegoMosaicCreator | src/ | Core namespace for all classes: UI, image processing, utilities |

### Controllers / Routers / Handlers
N/A - No web/server components; all logic is client-side in Form1 event handlers

### Services / Use Cases
| Name | Path | Responsibility |
|---|---|---|
| MosaicGenerator | src/MosaicGenerator.cs | Image sampling, color matching (CIELab), dithering, preview rendering, instruction export |
| ColorHelper | src/ColorHelper.cs | Lego color palette management, RGB to CIELab conversion, nearest color finding |

### Data Layer
N/A - No persistent storage; in-memory processing only. Uses JSON for localization (lang_en.json, lang_it.json)

### Background Jobs / Workers
N/A - Synchronous desktop app; no async tasks or queues

---

## Frontend Map

### Entry Points
| File | Purpose |
|---|---|
| src/Form1.cs | Primary UI form with controls for image load, crop, settings, preview, export |
| src/Form1.Designer.cs | Designer-generated UI layout |

### Pages / Views / Routes
N/A - Single-form Windows app; no routing or multi-page structure

### Components
| Name | Path | Type | Used By |
|---|---|---|---|
| Form1 | src/Form1.cs | UI Form | Program.Main() |
| PictureBox controls | src/Form1.Designer.cs | UI Controls | Form1 for image display and cropping |

### State Management
| Store / Context | Path | Manages |
|---|---|---|
| ProjectState | src/ProjectState.cs | Application state (image, settings, mosaic data) |
| LocalizationManager | src/LocalizationManager.cs | UI strings (EN/IT via JSON) |

### API Client / Services
N/A - No external APIs; internal method calls only

### Hooks / Utilities
| Name | Path | Purpose |
|---|---|---|
| SimpleJson | src/SimpleJson.cs | Basic JSON serialization/deserialization for localization |
| PieceType | src/PieceType.cs | Enum for piece rendering (Round/Square) |

---

## Shared / Cross-Layer

### Shared Types / DTOs
| Name | Path | Used By |
|---|---|---|
| LegoColor | src/ColorHelper.cs | MosaicGenerator, Form1 (color palette and matching) |
| CIELab | src/ColorHelper.cs | MosaicGenerator (color space conversion) |
| PieceType | src/PieceType.cs | MosaicGenerator, Form1 (rendering options) |
| ProjectState | src/ProjectState.cs | Form1 (saves/loads app state) |

### Configuration Files
| File | Purpose | Layer |
|---|---|---|
| src/LegoMosaicCreator.csproj | Project build config, references, files | Build |
| src/lang_en.json | English localization strings | UI |
| src/lang_it.json | Italian localization strings | UI |
| src/Properties/Settings.settings | App settings (generated) | Config |

### Infrastructure
| File / Folder | Purpose |
|---|---|
| src/Properties/ | Assembly info, resources, settings |
| src/bin/ | Build output (ignored in scan) |
| src/obj/ | Build intermediates (ignored) |

---

## Key Interaction Patterns
- Protocol: Internal method calls (e.g., Form1 calls MosaicGenerator.GenerateLegoMosaic)
- Auth: N/A
- Base URL pattern: N/A
- Error format: Standard .NET exceptions; no custom handling noted
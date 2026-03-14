# API Contracts
_Last scan: 2026-03-14 13:20_

## REST Endpoints
N/A - No web API; desktop application with internal method calls only.

## DTOs / Request-Response Models
| Name | Direction | Fields | Used By |
|---|---|---|---|
| LegoColor | Internal | Color (System.Drawing.Color), Name (string), LabColor (CIELab) | MosaicGenerator (color matching), Form1 (UI display) |
| CIELab | Internal | L (double), A (double), B (double) | ColorHelper (conversions), MosaicGenerator (dithering) |
| ProjectState | Internal | ImagePath (string), BoardSize (Size), Settings (various: contrast, saturation, etc.) | Form1 (save/load project) |

## Shared Types / Interfaces
| Name | Path | Fields | Consumers |
|---|---|---|---|
| PieceType | src/PieceType.cs | Enum: Round, Square | MosaicGenerator.CreatePreview(), Form1 (UI options) |
| ProjectState | src/ProjectState.cs | Properties for app state (e.g., CurrentImage, MosaicSettings) | Form1 (serialization via SimpleJson) |

## Events / Messages
N/A - No event-driven architecture; standard Windows Forms events (e.g., button clicks in Form1).

## Authentication & Authorization
N/A - Local desktop app; no user auth required.

## Known Breaking Change Risks
- Modifying MosaicGenerator.GenerateLegoMosaic() signature would break calls from Form1.btnGenerateMosaic_Click()
- Changes to ColorHelper.GetStandardLegoColors() return type would affect color palette initialization in Form1
- Altering SimpleJson.Serialize/Deserialize would impact localization loading in LocalizationManager
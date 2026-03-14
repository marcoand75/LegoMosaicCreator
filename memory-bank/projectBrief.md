# Project Brief

## Project Name
LegoMosaicCreator

## One-Line Description
Desktop application to transform images into Lego brick mosaics using CIELab color matching and dithering.

## Repository / Solution Structure
Single Visual Studio solution (LegoMosaicCreator.sln) with src/ containing Windows Forms UI and core logic.

## Primary Stakeholders
Open-source project (MIT license), likely individual developer (from GitHub).

## Scope — In
- Image loading/cropping/processing (contrast, saturation, dithering)
- Mosaic generation and realistic preview (round/square pieces, baseplate)
- Statistics, legend, and export (PNG/JPG, TXT/HTML instructions)
- Localization support (English/Italian via JSON)

## Scope — Out
- Server-side or web/mobile deployment
- 3D modeling or Lego inventory integration
- Advanced database storage or multi-user features

## Key Constraints
- Windows-only (.NET Framework 4.7.2)
- Supports JPG/PNG/BMP inputs
- Hardcoded standard Lego colors (no custom palettes)
- No external dependencies beyond .NET libraries

## Links
- Repo URL: https://github.com/marcoand75/LegoMosaicCreator
- License: MIT
- Docs: README.md
<!-- TODO: fill in CI/CD, staging env, issue tracker if applicable -->
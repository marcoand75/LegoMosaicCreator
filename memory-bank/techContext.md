# Tech Context
_Last scan: 2026-03-14 13:20_

## Stack

### Backend
| Aspect | Detail |
|---|---|
| Language | C# |
| Framework | Windows Forms |
| Runtime version | .NET Framework 4.7.2 |
| ORM / Data access | N/A (in-memory only) |
| Auth | N/A |
| Testing | N/A (no test files detected) |
| Build command | msbuild LegoMosaicCreator.sln /p:Configuration=Release |

### Frontend
| Aspect | Detail |
|---|---|
| Language | C# |
| Framework | Windows Forms |
| UI library | System.Windows.Forms |
| State management | In-code (ProjectState class) |
| HTTP client | N/A |
| Testing | N/A |
| Build command | msbuild LegoMosaicCreator.sln /p:Configuration=Release |
| Dev server command | N/A (desktop app; run via VS or exe) |

### Infrastructure / DevOps
| Aspect | Detail |
|---|---|
| Container | None |
| CI/CD | N/A (no config files) |
| Hosting | Local Windows desktop |
| Database | N/A |
| Cache | N/A |
| Message queue | N/A |

## Dev Setup — Full Repo
1. Clone the repository: git clone https://github.com/marcoand75/LegoMosaicCreator.git
2. Open LegoMosaicCreator.sln in Visual Studio
3. Build the solution (F6 or Build > Build Solution)
4. Run the application (F5 or Debug > Start Debugging)

## Environment Variables
| Variable | Layer | Purpose | Required |
|---|---|---|---|
| N/A | N/A | No environment variables detected | N/A |

## Key Dependencies with Notes
| Package | Layer | Purpose | Notes |
|---|---|---|---|
| System.Drawing | Core | Image processing | Standard .NET library |
| System.Windows.Forms | UI | Form and controls | Standard .NET library |
| System.Xml | Utils | N/A (embedded) | Standard .NET library |

## Technical Constraints
- Platform: Windows OS only
- Input formats: JPG, PNG, BMP
- Output: PNG/JPG images, TXT/HTML instructions
- Performance: Suitable for typical image sizes; no optimization for large/high-res

## Known Technical Debt
- Simple JSON parser (SimpleJson.cs) - consider replacing with Newtonsoft.Json for robustness
- Hardcoded Lego colors - no dynamic loading
- No unit tests
- Synchronous processing - may block UI for large images
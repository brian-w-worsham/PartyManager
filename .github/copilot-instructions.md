# PartyManager — Copilot Instructions

## Project Overview

Bannerlord mod that adds party management features: auto-sorting troops by tier when the party screen opens, batch upgrading troops with single upgrade paths, batch recruiting prisoners up to party capacity, and displaying party composition breakdowns. Uses Harmony to hook into `PartyScreenLogic` lifecycle methods. No game files are modified — patches apply on load and revert on unload.

## Tech Stack

- **Language:** C# 9.0 targeting .NET Framework 4.7.2
- **Game SDK:** TaleWorlds Mount & Blade II: Bannerlord (TaleWorlds.Core, TaleWorlds.CampaignSystem, TaleWorlds.Library, TaleWorlds.MountAndBlade, TaleWorlds.ObjectSystem)
- **Patching:** Harmony 2.2.2 for runtime method patching
- **Testing:** xUnit 2.6.6
- **Nullable:** Disabled project-wide

## Build, Test & Deploy Commands

```powershell
# Build
dotnet build src\PartyManager\PartyManager.csproj -c Release

# Run tests
dotnet test tests\PartyManager.Tests\PartyManager.Tests.csproj

# Deploy to game
./deploy.ps1
```

## Architecture

| File | Role |
|------|------|
| `SubModule.cs` | Mod entry point — applies all Harmony patches on load, registers campaign behavior, reverts on unload |
| `PartyManagerBehavior.cs` | Campaign behavior for party management events during gameplay |
| `PartyManagerLogic.cs` | Core logic for sorting rosters, detecting upgrades, calculating recruitable prisoners, and composing party summaries |
| `Patches/PartyScreenSortPatch.cs` | Postfix patch on `PartyScreenLogic.InitializeTroopLists` — auto-sorts roster by tier descending |
| `Patches/PartyCompositionPatch.cs` | Postfix patch on `PartyScreenLogic.InitializeTroopLists` — displays party composition message |
| `Patches/UpgradeAllTroopsPatch.cs` | Upgrade-all functionality for troops with single upgrade paths, respecting gold costs |
| `Patches/RecruitAllPrisonersPatch.cs` | Recruit-all functionality for prisoners up to party size limit |

### Key Design Decisions

- **Postfix patches:** Sort and composition patches use `[HarmonyPostfix]` on `InitializeTroopLists` to run after the game sets up the party screen, rather than replacing the method.
- **Logic separated from patches:** Core sorting, upgrade detection, and recruit logic lives in `PartyManagerLogic` (static, testable) — patches only handle game integration and error messaging.
- **Sort stability:** Heroes are always pinned to the top of the roster and are never reordered. Regular troops sort by tier descending, then alphabetically.
- **Single Harmony ID:** All patches share `"com.partymanager.bannerlord"` for clean bulk unpatching.
- **Upgrade safety:** `UpgradeAllSinglePath` only upgrades troops with exactly one upgrade target, avoiding ambiguous multi-path decisions. Gold cost uses `ExplainedNumber.ResultNumber` from `PartyTroopUpgradeModel.GetGoldCostForUpgrade`.
- **Recruit capacity:** `RecruitAllPrisoners` respects `Party.PartySizeLimit` and only recruits non-hero prisoners.

## Code Conventions

- **Namespace:** `PartyManager` at root, `PartyManager.Patches` for Harmony patches
- **XML documentation:** All public and internal types and methods must have `<summary>`, `<param>`, and `<returns>` XML doc comments
- **Patch classes:** Marked `internal static`, one class per patched method, each in its own file under `Patches/`
- **Data classes:** `UpgradeInfo` and `RecruitInfo` are `internal sealed` value holders in `PartyManagerLogic.cs`
- **Harmony attributes:** Use `[HarmonyPatch(typeof(TargetClass), "MethodName")]` at the class level
- **Error handling:** All patch entry points wrap logic in try-catch and display colored messages via `InformationManager.DisplayMessage` (Green for success, Red for errors, Yellow for warnings, Cyan for info)
- **Null safety:** All public/internal methods that accept nullable types (rosters, character objects) must handle null gracefully and return safe defaults

## Module Metadata

`Module/SubModule.xml` defines the mod for Bannerlord's launcher:
- **Id:** `PartyManager`
- **Dependencies:** Native, SandBoxCore, Sandbox, StoryMode
- **Entry point:** `PartyManager.SubModule`

Keep `SubModule.xml` in sync with any namespace or class name changes.

## Post-Change Workflow

After making any code changes, always follow these steps in order:

1. **Build:** `dotnet build src\PartyManager\PartyManager.csproj -c Release` — confirm the project compiles
2. **Write tests:** Add or update tests covering the new or changed code
3. **Test:** `dotnet test tests\PartyManager.Tests\PartyManager.Tests.csproj` — confirm all tests pass before proceeding
4. **Deploy:** `./deploy.ps1` — copies the built DLL and SubModule.xml to the game's module folder

Do not deploy if the build fails or any tests are failing.

## Testing Guidelines

- Tests use `InternalsVisibleTo` to access `internal` patch and logic classes
- `PartyManagerLogic` methods are tested directly with null/empty inputs returning safe defaults
- Harmony attributes are validated via reflection to ensure patches target the correct `PartyScreenLogic` methods
- `UpgradeInfo` and `RecruitInfo` data classes are tested for correct property storage
- When adding new sort types or features, add corresponding tests that exercise the logic without requiring a running game instance

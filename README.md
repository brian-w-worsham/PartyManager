# Party Manager — Bannerlord Mod

Quality-of-life party management features for Mount & Blade II: Bannerlord. Inspired by the original [Party Manager](https://www.nexusmods.com/mountandblade2bannerlord/mods/471) mod by Wesir54.

## Features

- **Auto-sort troops:** Automatically sorts your party roster by tier (highest first) when the party screen opens. Heroes stay at the top
- **Upgrade all troops:** One-click upgrade for all troops with a single upgrade path, respecting gold costs
- **Recruit all prisoners:** Recruit all available prisoners up to your party size limit
- **Party composition display:** Shows a breakdown of your party (Infantry, Ranged, Cavalry, Horse Archers) when opening the party screen
- **Sort by type:** Troops can be sorted by formation class (Infantry → Ranged → Cavalry → Horse Archer) then by tier

## How It Works

This mod uses [Harmony](https://github.com/pardeike/Harmony) patches to hook into the party screen logic:

1. **`PartyScreenSortPatch`** — After `PartyScreenLogic.InitializeTroopLists` runs, re-sorts the player's roster by tier descending
2. **`PartyCompositionPatch`** — Displays a composition message when the party screen opens
3. **`UpgradeAllTroopsPatch`** — Provides upgrade-all functionality for single-path troops
4. **`RecruitAllPrisonersPatch`** — Provides recruit-all functionality respecting party limits

## Prerequisites

- **Mount & Blade II: Bannerlord** (Steam or GOG version)
- **.NET Framework 4.7.2 targeting pack** (comes with Visual Studio)
- **Visual Studio 2022** or the **.NET SDK** with `dotnet build` support
- Bannerlord installed at the expected path, or update the path in the `.csproj`

## Project Structure

```
PartyManager/
├── PartyManager.sln
├── deploy.ps1                          # Build & deploy script
├── Module/
│   └── SubModule.xml                   # Bannerlord module definition
├── src/
│   └── PartyManager/
│       ├── PartyManager.csproj
│       ├── SubModule.cs                # Mod entry point (Harmony init + behavior)
│       ├── PartyManagerBehavior.cs     # Campaign behavior for events
│       ├── PartyManagerLogic.cs        # Core sorting/upgrade/recruit logic
│       └── Patches/
│           ├── PartyScreenSortPatch.cs       # Auto-sort on party screen open
│           ├── PartyCompositionPatch.cs      # Party composition display
│           ├── UpgradeAllTroopsPatch.cs      # Batch troop upgrades
│           └── RecruitAllPrisonersPatch.cs   # Batch prisoner recruitment
└── tests/
    └── PartyManager.Tests/
        ├── PartyManager.Tests.csproj
        ├── PartyManagerLogicTests.cs
        └── PatchAttributeTests.cs
```

## Setup & Build

### 1. Verify your game path

Open `src/PartyManager/PartyManager.csproj` and verify the `<GameFolder>` property
points to your Bannerlord installation:

```xml
<GameFolder>C:\Games\steamapps\common\Mount &amp; Blade II Bannerlord</GameFolder>
```

### 2. Build

```powershell
dotnet build src\PartyManager\PartyManager.csproj -c Release
```

### 3. Deploy

```powershell
.\deploy.ps1
```

Or with a custom game path:

```powershell
.\deploy.ps1 -GameFolder "D:\SteamLibrary\steamapps\common\Mount & Blade II Bannerlord"
```

### 4. Enable in-game

1. Launch Bannerlord
2. Go to **Mods** and enable **Party Manager**
3. Start or load a campaign
4. Open the party screen — troops will be auto-sorted and composition displayed

## Running Tests

```powershell
dotnet test tests\PartyManager.Tests\PartyManager.Tests.csproj
```

## Compatibility

- Designed for Bannerlord's latest stable release
- Should be compatible with most other mods that don't replace core party screen files
- If you encounter issues with other mods that modify the party screen, try adjusting load order

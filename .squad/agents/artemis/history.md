# Project Context

- **Owner:** Jeffrey T. Fritz
- **Project:** AspireDevToDeploy — A live training demo teaching .NET Aspire from dev to deployment
- **Stack:** .NET 10, C#, Blazor, Aspire 13.2.2, Redis, Azure Container Apps, GitHub Models AI
- **Structure:** Progressive demo stages (start → demo1 → demo2 → demo3 → demo4 → complete)
- **App:** MyWeatherHub — a weather application with a Blazor frontend and API backend
- **Demo arc:** Basic web app → Add Aspire → Health checks → Redis caching → AI integration → Azure deployment
- **Created:** 2026-04-10

## Learnings

### 2026-04-10 (Afternoon): Aspire 13.2.2 & .NET 10 Upgrade

**Event:** Framework and runtime upgrade to current stable versions.

**Changes:**
- Target framework: .NET 9 → .NET 10 (required)
- Aspire: 9.4.0 → 13.2.2 (current stable)
- 22 .csproj files updated across all 6 stages

**QA Actions Required:**
- Re-verify all 6 stages build and run with .NET 10 runtime
- Test Docker dependency (demo3 Redis) with new framework
- Confirm GitHub token integration (demo4 AI) operational under new versions
- Port conflict verification recommended if running multiple stages

**Build Status:** Confirmed all stages compile (0 errors). Pre-existing warnings stable.

**No Blocker Changes:** VSCode launch.json typo and health check URL issues remain unchanged by this upgrade.

**Event:** Full team code review and reliability verification by Odysseus, Hephaestus, Hermes, and Artemis.

**Cross-Team Consensus:**
- All 6 stages build successfully with only benign warnings
- Pedagogical progression is excellent and well-designed
- Critical blocker identified: VSCode launch.json typo in 4 stages

**Blocker Impact Assessment:**
- VSCode F5 launch will fail in demo2, demo3, demo4, complete stages
- Typo: `AppHOst` instead of `AppHost` on line 17
- Must be fixed before any live demo

**Team Decisions (Merged to decisions.md):**
1. Fix VSCode launch config immediately (BLOCKER)
2. Health check URL update: "https://nws" → "https://api.weather.gov"
3. Cross-stage consistency verified as excellent
4. Phase 1-3 architectural improvements proposed

**Additional Findings:**
- Docker dependency for demo3 (Redis): must be running
- GitHub token dependency for demo4: needs .env setup guidance
- No offline fallback for NWS external service

**Output:** All findings documented in orchestration logs and merged into decisions.md

### 2025-04-10: Demo Reliability Verification

**Build Status:**
- All 6 stages (start, demo1, demo2, demo3, demo4, complete) build successfully with only benign warnings
- Common warning across all stages: CS9113 unused `webHostEnvironment` parameter in NwsManager.cs (cosmetic only)

**Critical Issues Found:**
- **BLOCKER**: VSCode launch.json typo in demo2-4 and complete: `AppHOst` instead of `AppHost` (capital O) on line 17
  - This will cause F5 launch failures in VSCode from demo2 onwards
  - Location: `.vscode/launch.json` in demo2/, demo3/, demo4/, complete/

**Cross-Stage Consistency:**
- Solution files correctly include all projects for each stage (start has 2 projects, demo1+ have 4 projects)
- Progressive additions are clean: demo1 adds Aspire infra, demo2 adds health checks, demo3 adds Redis, demo4 adds AI
- AppHost.cs files correctly build on each other: nws → +health → +redis → +ai

**Live-Demo Failure Modes:**
- **Docker not running**: Verified Docker is installed but not running - demo3 (Redis) will fail without it
- **GitHub token**: demo4 needs `GITHUB_TOKEN` env var for AddGitHubModel - will fail silently without proper error handling
- **Port conflicts**: All stages use consistent ports (15232, 17216, etc.) - could conflict if multiple stages run simultaneously
- **Network dependency**: NWS external service at https://api.weather.gov - no offline fallback mentioned

**Configuration Gaps:**
- start/ has hardcoded `http://localhost:5271` in appsettings.json - correctly removed in demo1+ using service discovery
- No .env or .env.example files for GitHub token or other secrets
- Azure deployment (complete/) requires `azd` CLI - no version check or installation verification

**VSCode Settings:**
- start/ and demo1/ have compound "Run all" targeting api + web (correct for pre-Aspire)
- demo2+ have "Run AppHost" configuration (correct for Aspire) but with the typo
- Compounds in demo2+ still reference api/web but should just run AppHost

**Speaker Notes Accuracy:**
- Instructions match actual code changes across all stages
- Backup plans are mentioned but vague ("show code structure, mention it would work")
- Missing: specific error messages to watch for, exact steps to verify Docker/token availability

**Key Files:**
- D:\AspireDevToDeploy\start\MyWeatherHub\appsettings.json - hardcoded URL (pre-Aspire)
- D:\AspireDevToDeploy\demo4\MyWeatherHub\ForecastSummarizer.cs - AI integration with good telemetry
- D:\AspireDevToDeploy\complete\azure.yaml - simple azd config, generated infra approach

<!-- Append new learnings below. Each entry is something lasting about the project. -->

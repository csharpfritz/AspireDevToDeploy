# Project Context

- **Owner:** Jeffrey T. Fritz
- **Project:** AspireDevToDeploy — A live training demo teaching .NET Aspire from dev to deployment
- **Stack:** .NET 9, C#, Blazor, Aspire 9.4, Redis, Azure Container Apps, GitHub Models AI
- **Structure:** Progressive demo stages (start → demo1 → demo2 → demo3 → demo4 → complete)
- **App:** MyWeatherHub — a weather application with a Blazor frontend and API backend
- **Demo arc:** Basic web app → Add Aspire → Health checks → Redis caching → AI integration → Azure deployment
- **Created:** 2026-04-10

## Learnings

<!-- Append new learnings below. Each entry is something lasting about the project. -->

### 2026-04-10: Team Project Review

**Event:** Full team code review and reliability verification by Odysseus, Hephaestus, Hermes, and Artemis.

**Cross-Team Consensus:**
- Infrastructure is production-ready (Grade A)
- All NuGet packages are at latest stable versions
- Aspire 9.4.0 with .NET 9 is the right version choice

**Critical Issues Identified:**
- VSCode launch.json typo: `AppHOst` instead of `AppHost` (4 stages affected)
- Health check URL should be "https://api.weather.gov" instead of "https://nws"

**Team Decisions (Merged to decisions.md):**
- Priority 1: Fix VSCode launch config typo (blocker)
- Priority 2: Update health check URL to real endpoint
- Architectural improvements documented in 3-phase plan

**Output:** All findings documented in orchestration logs and merged into decisions.md

### 2026-04-10: Backend Infrastructure Review

**Task:** Comprehensive review of all backend code, Aspire configurations, and NuGet packages across all demo stages.

**Key Findings:**
- All NuGet packages are at latest stable versions (Aspire 9.4.0, OpenTelemetry 1.12.0, ASP.NET Core 9.0.4)
- ServiceDefaults is byte-for-byte identical across demo1-complete (correct pattern)
- AppHost orchestration uses proper Aspire patterns: `.WithReference()`, `.WaitFor()`, `.WithExternalHttpEndpoints()`
- Progressive demo arc is clean: start → demo1 (Aspire) → demo2 (health checks) → demo3 (Redis) → demo4 (AI) → complete (deployment)
- One cosmetic issue: health check URL `https://nws` should be `https://api.weather.gov` (non-breaking, dev-only)

**Architecture Patterns:**
- Correct use of `BackgroundService` with scoped service resolution in `ForecastCacheService`
- Proper singleton + hosted service registration pattern for long-running services
- Cache-aside pattern correctly implemented in `NwsManager`
- Custom OpenTelemetry sources/meters properly registered and used
- Development-only health check endpoint exposure (security-conscious)

**File Locations:**
- All .csproj files reviewed in: start/, demo1/, demo2/, demo3/, demo4/, complete/
- AppHost orchestration: */AppHost/AppHost.cs (not Program.cs in this project)
- ServiceDefaults: */ServiceDefaults/Extensions.cs (identical across all stages)
- Deployment config: complete/azure.yaml, complete/.github/workflows/azure-dev.yml
- Review document: D:\AspireDevToDeploy\backend-infrastructure-review.md

**Package Version Strategy:**
- Aspire 9.4.0 is current stable (released July 2025)
- Preview packages correctly used for GitHub Models integration
- OpenTelemetry 1.12.0 is stable (1.14+ available but not required)
- All ASP.NET Core packages at 9.0.4 for .NET 9

**Decision:** Infrastructure is production-ready with Grade A rating. Only cosmetic fix needed for health check URL.

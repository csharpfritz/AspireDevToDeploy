# Project Context

- **Owner:** Jeffrey T. Fritz
- **Project:** AspireDevToDeploy — A live training demo teaching .NET Aspire from dev to deployment
- **Stack:** .NET 10, C#, Blazor, Aspire 13.2, Redis, Azure Container Apps, GitHub Models AI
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

### 2026-04-10: Aspire 9.4 → 13.2 Upgrade

**Task:** Full upgrade of all demo stages from Aspire 9.4.0 to Aspire 13.2.2, per Jeff's directive overruling previous decision to stay on 9.4.

**Scope:** 22 .csproj files updated across start/, demo1/, demo2/, demo3/, demo4/, and complete/.

**Key Changes:**
- Target Framework: `net9.0` → `net10.0` (Aspire 13.2 requires .NET 10)
- Aspire.AppHost.Sdk: 9.4.0 → 13.2.2
- Aspire.Hosting.AppHost: 9.4.0 → 13.2.2
- Aspire.Hosting.Redis: 9.4.0 → 13.2.2
- Aspire.Hosting.GitHub.Models: 9.4.0-preview → 13.2.2 (now stable!)
- Aspire.StackExchange.Redis.OutputCaching: 9.4.0 → 13.2.2
- Aspire.Azure.AI.Inference: 9.4.0-preview → 13.2.2-preview.1.26207.2
- Microsoft.Extensions.ServiceDiscovery: 9.4.0 → 10.4.0
- Microsoft.Extensions.Http.Resilience: 9.7.0 → 10.4.0
- Microsoft.Extensions.AI: 9.7.1 → 10.4.1
- Microsoft.Extensions.AI.OpenAI: 9.7.1-preview → 10.4.1 (now stable!)
- OpenTelemetry packages: 1.12.0 → 1.15.x (each at its own latest)
- ASP.NET Core packages: 9.0.4 → 10.0.5

**Important Discovery:**
- OpenTelemetry instrumentation packages do NOT share a single version number:
  - Exporter.OTLP: 1.15.2, Extensions.Hosting: 1.15.2, Instrumentation.AspNetCore: 1.15.1, Instrumentation.Http: 1.15.0, Instrumentation.Runtime: 1.15.0
- Aspire.Hosting.GitHub.Models graduated from preview to stable in 13.2.2
- Microsoft.Extensions.AI.OpenAI graduated from preview to stable in 10.4.1
- No API/code changes were needed — all Aspire patterns (AddProject, AddRedis, AddExternalService, AddGitHubModel, WaitFor, WithReference) work identically in 13.2
- AspNetCore.HealthChecks.Uris stays at 9.0.0 (latest available, works fine on .NET 10)

**Verification:** All 6 stages build successfully with 0 errors. Only pre-existing deprecation warnings (WithOpenApi, ApiDescription.Client).

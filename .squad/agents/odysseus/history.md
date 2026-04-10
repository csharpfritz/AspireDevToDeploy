# Project Context

- **Owner:** Jeffrey T. Fritz
- **Project:** AspireDevToDeploy — A live training demo teaching .NET Aspire from dev to deployment
- **Stack:** .NET 10, C#, Blazor, Aspire 13.2.2, Redis, Azure Container Apps, GitHub Models AI
- **Structure:** Progressive demo stages (start → demo1 → demo2 → demo3 → demo4 → complete)
- **App:** MyWeatherHub — a weather application with a Blazor frontend and API backend
- **Demo arc:** Basic web app → Add Aspire → Health checks → Redis caching → AI integration → Azure deployment
- **Created:** 2026-04-10

## Learnings

<!-- Append new learnings below. Each entry is something lasting about the project. -->

### 2026-04-10 (Afternoon): Aspire 13.2.2 & .NET 10 Upgrade

**Event:** Management directive to upgrade all demo stages to current stable versions.

**Changes Implemented:**
- All 22 .csproj files updated across 6 stages
- Target framework: .NET 9 → .NET 10 (required for Aspire 13.x)
- Aspire: 9.4.0 → 13.2.2 (current stable)
- Microsoft.Extensions: 9.x → 10.x
- OpenTelemetry: 1.12.0 → 1.15.x
- Blazor packages: 9.0.x → 10.0.5

**Impact on Architectural Decisions:**
- Aspire 13.2.2 API is fully backward-compatible with 9.4.0
- No code changes needed in AppHost.cs or service registration patterns
- AddExternalService(), WithReference(), MapDefaultEndpoints() remain unchanged
- Service discovery pattern (https+http://api) persists across all versions

**Build Status:** All 6 stages compile successfully (0 errors)

**Documentation:**
- speaker-notes.md updated with new versions and .NET 10 prerequisite
- Prerequisite section now specifies ".NET 10 SDK required"

**Supersedes:** Prior decision to maintain Aspire 9.4.0 for stability. Version decision documented in decisions.md as decision #4.

**Event:** Full team code review and reliability verification by Odysseus, Hephaestus, Hermes, and Artemis.

**Cross-Team Consensus:**
- Project is pedagogically excellent and production-ready for live demos
- All 6 stages build successfully
- Aspire 9.4.0 is correct choice for demo (not 13.x) for .NET 9 compatibility

**Critical Blocker Found (MUST FIX):**
- VSCode launch.json typo in demo2, demo3, demo4, complete: `AppHOst` → `AppHost` on line 17
- This will cause F5 debugging failures during live demo

**Team Decisions (Merged to decisions.md):**
1. Fix VSCode launch config typo (blocker)
2. Update health check URL: "https://nws" → "https://api.weather.gov"
3. CSS consolidation: Jeffrey's decision on visual teaching style
4. Architectural improvements prioritized in 3 phases

**Output:** All findings documented in orchestration logs and merged into decisions.md

### 2025-04-10: Initial Architectural Review

**Project Structure:**
- Progressive demo stages: start → demo1 (Aspire basics) → demo2 (health checks) → demo3 (Redis cache) → demo4 (AI integration) → complete (Azure deployment)
- Each stage teaches one concept: clean pedagogical progression
- AppHost.cs patterns consistent across stages: use of WaitFor(), WithReference(), WithExternalHttpEndpoints()
- ServiceDefaults provides standardized telemetry, service discovery, and resilience across all services

**Key File Paths:**
- AppHost configurations: `{stage}/AppHost/AppHost.cs`
- Service defaults: `{stage}/ServiceDefaults/Extensions.cs`
- API service: `{stage}/Api/Program.cs` and `{stage}/Api/Data/NwsManager.cs`
- Web frontend: `{stage}/MyWeatherHub/Program.cs`
- Deployment config: `complete/azure.yaml`
- CI/CD: `complete/.github/workflows/azure-dev.yml`

**Architectural Patterns:**
- Service discovery using "https+http://api" pattern instead of hardcoded URLs
- Health checks with AddUrlGroup for external dependency monitoring
- Redis output caching with Aspire.StackExchange.Redis.OutputCaching
- OpenTelemetry instrumentation for custom ActivitySource and Meter
- Background services for proactive caching (ForecastCacheService)
- AI integration using Microsoft.Extensions.AI abstractions with GitHub Models

**Version Status (as of 2025-04-10):**
- Current project uses: Aspire 9.4.0 with .NET 9
- Aspire 9.4 is OUT OF SUPPORT (ended Sept 2025)
- Latest stable: Aspire 13.x requires .NET 10 SDK (incompatible with current .NET 9 target)
- Decision: Keep Aspire 9.4 for demo stability - targeting production audiences who may not be on .NET 10 yet

**Cross-Cutting Concerns:**
- All services use MapDefaultEndpoints() for health check endpoints
- Custom telemetry properly registered via AddOpenTelemetry().WithTracing() and WithMetrics()
- External service references pattern: AddExternalService("nws", "https://api.weather.gov")
- Resilience: Standard resilience handler via AddStandardResilienceHandler() in ServiceDefaults

**Deployment Architecture:**
- Azure Container Apps target via azd
- GitHub Actions workflow using federated credentials (OIDC)
- Secrets management for GitHub Models API key (AZURE_AI_MODEL_GH_APIKEY)
- Infrastructure as Code generated on-demand by azd

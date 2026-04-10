# Project Context

- **Owner:** Jeffrey T. Fritz
- **Project:** AspireDevToDeploy — A live training demo teaching .NET Aspire from dev to deployment
- **Stack:** .NET 10, C#, Blazor, Aspire 13.2.2, Redis, Azure Container Apps, GitHub Models AI
- **Structure:** Progressive demo stages (start → demo1 → demo2 → demo3 → demo4 → complete)
- **App:** MyWeatherHub — a weather application with a Blazor frontend and API backend
- **Demo arc:** Basic web app → Add Aspire → Health checks → **Break-and-fix demo** → Redis caching → AI integration → Azure deployment
- **Created:** 2026-04-10

## Learnings

<!-- Append new learnings below. Each entry is something lasting about the project. -->

### 2026-04-10 (15:12 UTC): Lesson 2.5 Break-and-Fix Segment Added

**Event:** Added new break-and-fix demonstration segment (Lesson 2.5) between Health Monitoring (Lesson 2) and Redis Caching (Lesson 3).

**Work Completed:**
1. Inserted Lesson 2.5: Break It — Debugging with Health Checks & Copilot into speaker-notes.md (lines 142–176)
2. 4-step break-and-fix cycle: (1) break NWS URL to incorrect domain, (2) show health check failure in dashboard, (3) use Copilot+Aspire to diagnose, (4) fix and verify
3. Added ✅ STOP POINT marker for checkpoint validation
4. Lesson sequence now: Lesson 1 → 2 → **2.5 (NEW)** → 3 → 4 → 5

**Pedagogical Value:**
- Demonstrates real-world debugging workflow
- Shows health check value in action
- Showcases Copilot+Aspire integration for inner-loop development
- Maintains narrative flow: break in demo2 state → fix before proceeding to demo3

**Result:**
- Presenter has break-and-fix demonstration that illustrates observability patterns
- Copilot integration emphasized within live demo context
- No code changes to demo folders required; segment exists as presenter instructions
- Demo arc extended from 4 lessons to 5 lessons (still uses demo1–4 savepoints)

**Files Modified:**
- speaker-notes.md — new Lesson 2.5 section (142–176)

**Documentation:**
- Orchestration log: `.squad/orchestration-log/2026-04-10T1512-odysseus.md`
- Session log: `.squad/log/2026-04-10T1512-breakfix-segment.md`
- Team decisions: Decision #9 added to `.squad/decisions.md`

### 2026-04-10 (14:52 UTC): Speaker-Notes Implementation — Lesson Headers & Stop Points

**Event:** Implemented pedagogical restructuring of speaker-notes.md respecting user's technical-focus constraint.

**Work Completed:**
1. Renamed all 5 section headers from Stage-based format to Lesson-based format (Lesson 1–5)
2. Added 5 explicit stop-point markers (✅ STOP POINT) with verification checkpoints
3. Updated Demo Flow Tips with checkpoint validation language
4. Maintained technical accuracy and live-coding focus (no curriculum apparatus added)

**Implementation Strategy:**
- Respected user directive (2026-04-10T14:52Z) that notes should remain technical direction guide, not curriculum document
- Added pedagogical structure (Lesson framing, checkpoints) without curriculum elements (objectives, transitions, fallbacks)
- Each lesson now has clear verification steps for presenter to validate progress during live demo

**Result:**
- Presenter has clear waypoints for checkpoint validation
- Lesson framing provides narrative continuity for audience
- Document maintains technical focus as intended
- User feedback integrated: single-file AppHost strategy confirmed in Lesson 1

**Files Modified:**
- speaker-notes.md — restructured with lesson format and stop-point markers

**Documentation:**
- Orchestration log: `.squad/orchestration-log/2026-04-10T1452-odysseus.md`
- Session log: `.squad/log/2026-04-10T1452-speaker-notes-lesson-headers.md`
- Team decisions: Decision #8 added to `.squad/decisions.md`

### 2026-04-10 (Evening): Speaker Notes Pedagogical Review

**Event:** Structural review of speaker-notes.md to transform from disconnected change logs into continuous lesson plan.

**Current State Analysis:**
- 5 demo stages (start → demo1 → demo2 → demo3 → demo4 → complete)
- Notes are organized as "Stage N → Stage N+1 (what changed)" rather than "Lesson N (what we're learning)"
- Each section has steps and key demo points but lacks:
  - Explicit learning objectives
  - Checkpoint verification steps for presenter
  - Narrative bridges between lessons
  - Fallback references to demo folders

**Key Findings:**

1. **Narrative Gap**: Current structure teaches *features* sequentially, not *architecture comprehensively*.
   - Audience doesn't understand why caching comes before AI, or why health checks matter.
   - Each lesson feels disconnected from the arc.

2. **No Checkpoints**: Presenter has no clear "verify this works" steps.
   - Risk: Demo fails at checkpoint, presenter doesn't know what went wrong.
   - Opportunity: Add tables of what to check, what to show, common Q&A.

3. **Fallback Strategy Missing**: If a lesson step breaks, presenter is stranded.
   - Solution: Add reminders at each lesson that `demoN/` folder has the completed state.

4. **Strong Foundations**: Despite these gaps, the steps themselves are clear and technically accurate.
   - Aspire patterns (AddExternalService, WithReference, MapDefaultEndpoints) are consistent.
   - Each demo teaches exactly one concept (good pedagogical design).

**Recommendations (Detailed):**
- See decision document: `.squad/decisions/inbox/odysseus-speaker-notes-restructure.md`
- Full structured proposal with specific examples for all 5 lessons.

**Implementation Path:**
1. Rename sections from "Stage X" to "Lesson X: [Concept]"
2. Add structured template: objective → prerequisites → what we're building → steps → checkpoint → transition → fallback
3. Add troubleshooting matrix for common issues at each lesson
4. Add pre-demo checklist and transition script examples

**Why This Matters:**
- A live demo's **flow** matters as much as its **content**. If presenter can't smoothly transition or verify success, audience loses confidence.
- Teaching demos require **narrative continuity**. "Why are we doing this?" must be clear.
- **Checkpoints** let presenter know if they're on track and give audience time to absorb each concept.

**Not Changing:**
- Technical accuracy of steps (they're solid)
- Demo folder structure (each is a correct savepoint)
- Key talking points (they hit the right architectural themes)

**Output:** Full detailed recommendation document written to `.squad/decisions/inbox/odysseus-speaker-notes-restructure.md`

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

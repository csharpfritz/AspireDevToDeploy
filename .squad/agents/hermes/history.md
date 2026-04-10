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
- Frontend architecture is clean and pedagogically excellent
- UI progression is appropriate for teaching .NET Aspire concepts
- All stages build successfully with no breaking changes

**Key Decisions:**
- CSS consolidation: Proposed to remove unused glassmorphism CSS from start/demo1/demo2/demo3 (awaiting Jeffrey's decision on teaching style)
- Health check URL cosmetic fix consensus with Hephaestus
- VSCode blocker acknowledged by all teams

**Team Output:** All findings documented in orchestration logs and merged into decisions.md

### 2026-04-10 — Frontend Code Review Across Demo Stages

**Overall Architecture:**
- MyWeatherHub uses Blazor Interactive Server rendering across all stages (consistent)
- QuickGrid component for zone selection with filtering and pagination
- HTTP client pattern via NwsManager service class (clean abstraction)
- Service discovery transition from hardcoded URL (start) → Aspire service name "https+http://api" (demo1+)
- AI integration added in demo4/complete using ForecastSummarizer with Microsoft.Extensions.AI

**Key File Paths:**
- Home component: `MyWeatherHub/Components/Pages/Home.razor` (main UI, identical start→demo3, enhanced in demo4)
- Service registration: `MyWeatherHub/Program.cs`
- HTTP service: `MyWeatherHub/NwsManager.cs`
- AI service: `MyWeatherHub/ForecastSummarizer.cs` (demo4/complete only)
- Styling: `MyWeatherHub/wwwroot/app.css` (enhanced in demo4 with glassmorphism)
- Weather images: `MyWeatherHub/wwwroot/img/{sunny,cloudy,rainy,snowy,clear}/` (all stages)

**Progression Through Stages:**
1. **start:** Standalone app, config-based URL (`builder.Configuration["WeatherEndpoint"]`)
2. **demo1:** Added ServiceDefaults, switched to Aspire service discovery ("https+http://api")
3. **demo2-3:** No UI changes, backend progresses (health checks, Redis)
4. **demo4/complete:** AI integration - ForecastSummarizer, dynamic backgrounds, glassmorphism cards

**HTTP Client Pattern:**
- Consistent NwsManager service pattern across all stages
- Clean transition visible in Program.cs line 12-16
- Service discovery "magic" is clear to audience: config → Aspire name

**UI/UX Patterns:**
- QuickGrid with inline filtering (good for live demos)
- Yellow highlight on selected row (high contrast, demo-friendly)
- Loading spinner with proper state management
- Error handling with visible error messages
- Instructions panel helps audience understand interaction

**AI Integration (demo4/complete):**
- ForecastSummarizer uses IChatClient abstraction (Microsoft.Extensions.AI)
- Comprehensive OpenTelemetry instrumentation (ActivitySource, Meter, Histogram, Counter)
- Defensive prompt engineering (1-word response, 4 allowed values)
- Fallback to "Cloudy" on any error
- Background images selected based on AI-determined condition
- Glassmorphism styling makes the AI enhancement visually obvious

**Teaching Considerations:**
- Code is appropriately verbose for teaching (not production-optimized)
- Comments explain non-obvious workarounds (Activity.Current = null for trace creation)
- Consistent structure across stages makes diff-based teaching easy
- Visual progression from plain → enhanced (demo4) tells the story well

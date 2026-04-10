# Squad Decisions

## Active Decisions

### 1. VSCode Launch Configuration Typo — BLOCKER (Priority 1)

**Date:** 2026-04-10  
**Owner:** Artemis (QA)  
**Status:** Identified, awaiting implementation  
**Severity:** BLOCKER for live demos

**Issue:** Four demo stages (demo2, demo3, demo4, complete) have a typo in `.vscode/launch.json` line 17:
- Current: `"projectPath": "${workspaceFolder}\\AppHOst\\AppHost.csproj"`
- Should be: `"projectPath": "${workspaceFolder}\\AppHost\\AppHost.csproj"`

The capital O in `AppHOst` causes F5 debugging to fail in VSCode.

**Impact:**
- **Severity:** BLOCKER for live demos
- **Affected stages:** demo2, demo3, demo4, complete (4 out of 6 stages)
- **Failure mode:** VSCode F5 will fail with "project not found" error
- **User experience:** Presenter hits F5, nothing happens, audience sees error message

**Files to Fix:**
- demo2/.vscode/launch.json line 17
- demo3/.vscode/launch.json line 17
- demo4/.vscode/launch.json line 17
- complete/.vscode/launch.json line 17

**Recommendation:** Fix immediately across all affected stages.

---

### 2. Health Check URL Cosmetic Fix (Priority 2)

**Date:** 2026-04-10  
**Owner:** Hephaestus (Backend)  
**Status:** Identified, low priority  
**Severity:** Non-breaking cosmetic issue

**Issue:** Health check URL for NWS Weather API is invalid across demo2, demo3, demo4, and complete stages.
- Current: `AddUrlGroup(new Uri("https://nws"), "NWS Weather API", ...)`
- Should be: `AddUrlGroup(new Uri("https://api.weather.gov"), "NWS Weather API", ...)`

**Impact:** Non-breaking - health checks are dev-only. If invoked, returns unhealthy status instead of checking the real service.

**Files to Update:**
- demo2/Api/Program.cs
- demo3/Api/Program.cs
- demo4/Api/Program.cs
- complete/Api/Program.cs

**Decision:** Fix for correctness and demonstration purposes. Demonstrates proper health check configuration.

**Priority:** Low-Medium

---

### 3. CSS Consolidation for Demo Visual Impact (Priority 3)

**Date:** 2026-04-10  
**Owner:** Hermes (Frontend)  
**Status:** Proposed, awaiting Jeffrey's decision  
**Severity:** Presentation preference

**Context:** The app.css file has duplicate styling definitions. Glassmorphism styles for `.forecast-background-container`, `.weather-headline`, and `.forecast-card` appear in start/ through demo3/ even though those CSS classes are only used in demo4/complete.

**Options:**
1. **Remove unused CSS from start/demo1/demo2/demo3:** Makes visual "wow" moment in demo4 more obvious. Reduces confusion if examining CSS before demo4. Cleaner diffs for teaching progression.
   - Trade-off: Adds maintenance overhead to keep CSS files different across stages.

2. **Keep CSS everywhere:** Simpler to maintain. Unused CSS doesn't affect rendering.
   - Trade-off: Reduces visual impact of AI enhancement in demo4.

**Decision:** Jeffrey's presentation preference decision based on teaching style.

---

### 4. Aspire & Framework Version (Priority 1 — DECISION)

**Date:** 2026-04-10  
**Owner:** Hephaestus (Backend) / Jeff (Management Override)  
**Status:** Implemented  
**Severity:** Infrastructure upgrade

**Decision:** Upgrade all demo stages from Aspire 9.4.0 to Aspire 13.2.2 and .NET 9 to .NET 10.

**Rationale:**
- Aspire 13.2.2 is current stable (9.4.0 is out of support as of Sept 2025)
- .NET 10 is prerequisite for Aspire 13.x
- API surface is backward-compatible; no code changes needed
- Demonstrates modern production stack to training audience

**Scope:**
- 22 .csproj files updated across all 6 stages (start → complete)
- Target framework: net9.0 → net10.0
- All Aspire packages: 9.4.0 → 13.2.2 (except Aspire.Azure.AI.Inference remains preview)
- Microsoft.Extensions: 9.x → 10.x
- OpenTelemetry: 1.12.0 → 1.15.x
- Blazor packages: 9.0.x → 10.0.5

**Build Status:**
- All 6 stages compile successfully (0 errors)
- Pre-existing warnings unchanged (CS9113, WithOpenApi deprecation)
- No regressions

**Documentation:**
- speaker-notes.md updated with new version numbers and .NET 10 prerequisite
- No code logic changes in any stage (AppHost patterns remain identical)

**Implementation Date:** 2026-04-10 (~615s)  
**Supersedes:** Prior decision to maintain Aspire 9.4.0 for stability (decision #4, pre-upgrade context)

---

### 5. Architectural Improvements (Priority 1-4)

**Date:** 2026-04-10  
**Owner:** Odysseus (Lead Architect)  
**Status:** Proposed action plan  
**Related:** Full findings in `.squad/orchestration-log/2026-04-10T1207-odysseus.md`

**Phase 1: Pre-Demo Critical Fixes (1-2 hours)**
1. Fix speaker-notes.md Demo2 external service description
2. Create README.md with prerequisites and quick start
3. Add inline comments in AppHost.cs explaining AddExternalService pattern
4. Add dashboard demo script section to speaker-notes.md

**Phase 2: Demo Experience Enhancements (2-3 hours)**
5. Add graceful degradation for AI integration with clear error messages
6. Create demo-comparison.md showing before/after metrics
7. Add architecture diagram to README

**Phase 3: Nice-to-Haves (Optional)**
8. Add custom health check example to ServiceDefaults
9. Add comment explaining output caching vs application caching
10. Consider preview environment workflow for GitHub Actions

**Other Findings:**
- Demo Arc: Pedagogically sound and clean
- Observability: Custom telemetry properly integrated
- Resilience: Standard resilience handler configured

## Governance

- All meaningful changes require team consensus
- Document architectural decisions here
- Keep history focused on work, decisions focused on direction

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

---

### 6. Speaker Notes Restructuring — Pedagogy Enhancement (Priority 1)

**Date:** 2026-04-10 (Evening)  
**Owner:** Odysseus (Lead Architect)  
**Status:** Recommended action plan  
**Severity:** High — affects live demo flow and audience comprehension

**Decision:** Restructure speaker-notes.md from disconnected change-logs into continuous lesson plan with explicit checkpoints and transitions.

**Context:** Current structure reads "here's what changed" rather than "here's what we're building." This works for developers copying code but fails for teaching audiences lacking narrative thread, checkpoints, and transition logic.

**Proposed Lesson Arc:**
- Lesson 1: Aspire Basics – Service Discovery & Orchestration
- Lesson 2: Production Readiness – Health Monitoring
- Lesson 3: Performance – Distributed Caching
- Lesson 4: Intelligence – AI Integration
- Lesson 5: Deployment – Cloud Ready

**Lesson Template Structure:**
- Learning Objective (one sentence)
- Prerequisites (what should be working)
- What We're Building (2-3 sentences in user/business terms)
- Step-by-Step Guide (existing content)
- Checkpoint: Verify & Demonstrate (verify steps, what to show, likely questions)
- Transition to Next Lesson (brief preview of why next concept matters)
- Fallback (completed state is in demoN/)

**Implementation Plan:**
- Phase 1: Restructure existing content using lesson template
- Phase 2: Add checkpoint sections and transition narratives
- Phase 3 (Optional): Add troubleshooting tables and pre-demo checklist
- Validation: Have Jeffrey run through updated notes before live demo

**Success Criteria:**
- Each lesson has clear learning objective
- Each lesson has checkpoint with verification steps
- Transitions explicitly say why next concept matters
- Presenter can pause at any checkpoint without losing narrative flow
- If step fails, presenter knows fallback to use (demo folder)
- Audience leaves understanding full architecture journey

**Impact:**
- Presenter confidence: Clearer structure, explicit checkpoints, rehearsable flow
- Audience comprehension: Narrative continuity instead of disconnected snapshots
- Reusability: Notes become teaching template for other Aspire demos

---

### 7. User Directive — Single-File AppHost Strategy (Priority 2)

**Date:** 2026-04-10T12:35Z  
**Owner:** Jeffrey T. Fritz (via Copilot)  
**Status:** Captured for team memory  
**Severity:** Strategic direction

**Directive:** Use the single-file AppHost strategy with Aspire. Eliminate the separate AppHost project — inline the orchestration into the main project or use the new simplified hosting model.

**Rationale:** User request — captured as team strategic input.

**Implications:** Consider for future refactoring phases; not applicable to current demo progression.

---

### 8. User Directive — Speaker-Notes Technical Direction (Priority 1)

**Date:** 2026-04-10T14:52Z  
**Owner:** Jeffrey T. Fritz (via Copilot)  
**Status:** Implemented  
**Severity:** Guidance correction

**Directive:** Speaker-notes.md should remain a technical direction guide for live-coding, not be restructured into a full lesson plan with learning objectives, transitions, fallbacks, etc.

**Rationale:** User request — the document's purpose is to help the presenter during live-coding, not to be a curriculum document.

**Implementation:** Odysseus implemented pedagogical restructuring (Lesson headers, stop-point markers) while respecting this constraint — restructuring for narrative clarity without adding curriculum apparatus (learning objectives, transition scripts, fallback sections).

**Outcome:** Speaker-notes.md maintains technical focus while providing presenter with clear checkpoint waypoints for live demo validation.

---

### 9. Lesson 2.5: Break-and-Fix Demonstration Segment (Priority 1 — NEW)

**Date:** 2026-04-10T15:12Z  
**Owner:** Odysseus (Lead Architect)  
**Status:** Implemented  
**Severity:** Demo content addition

**Directive:** Add a new Lesson 2.5 segment between Lesson 2 (Health Monitoring) and Lesson 3 (Redis Caching) where we intentionally break the NWS URL (change to incorrect domain), demonstrate health check failure detection, then use Copilot with Aspire agent capabilities to diagnose and fix the issue.

**Rationale:** User request (Jeffrey T. Fritz) — showcase real-world debugging workflow, demonstrate health check value, and integrate Copilot+Aspire for inner-loop development.

**Implementation:**
- Added Lesson 2.5: Break It — Debugging with Health Checks & Copilot to speaker-notes.md
- 4-step demonstration: (1) break URL, (2) show failure in dashboard, (3) use Copilot+Aspire to diagnose, (4) fix and verify
- Includes ✅ STOP POINT marker for checkpoint validation
- No changes required to demo folders; segment exists as presenter instructions

**Lesson Sequence:**
- Lesson 1: Aspire Basics – Service Discovery & Orchestration
- Lesson 2: Production Readiness – Health Monitoring
- **Lesson 2.5: Break It – Debugging with Health Checks & Copilot** (NEW)
- Lesson 3: Performance – Distributed Caching
- Lesson 4: Intelligence – AI Integration
- Lesson 5: Deployment – Cloud Ready

**Impact:**
- Extends demo from 4 to 5 lessons with natural break-and-fix cycle
- Demonstrates observability patterns in action
- Showcases Copilot+Aspire integration for real-time diagnostics
- Maintains narrative flow from demo2 → demo3 (health check fixed by then)

# Lesson Template Guide: How to Restructure speaker-notes.md

This document shows the exact template each lesson should follow after restructuring.

---

## Template Structure

```markdown
## Lesson N: [Concept Title] – [Key Benefit]

### Learning Objective
[One sentence that answers: "What will the audience understand by the end of this lesson?"]

### Prerequisites
[Bullet list of what must be working from the previous lesson, or from setup]

### What We're Building
[2-3 sentences in business/user terms that frame why this lesson matters.
Not technical details, but the "why" behind the feature.
End with the specific goals for THIS lesson.]

### Step-by-Step Guide
[KEEP EXISTING CONTENT — No changes to the technical steps. They're clear and correct.]

### Checkpoint: Verify & Demonstrate

**Before moving forward, verify:**
[Bullet list: checklist items the presenter runs to confirm success]

**What to show the audience:**
[Multiple sub-bullets showing:
- What to open/click
- What the audience should see
- Suggested narration / talking points]

**Likely audience questions:**
[Multiple Q&A pairs that anticipate what people will ask.
Each answer should be 1-2 sentences and reference the checkpoint.]

### Transition to Next Lesson

**Recap:** [One sentence summarizing what was just learned]

**Next lesson:** [One sentence explaining why the next lesson is the logical next step]

### Fallback (If You Get Stuck)
[Troubleshooting steps + reminder about demoN/ folder]
```

---

## Filling Each Section: Detailed Guidance

### Learning Objective
- **Purpose**: Tells presenter what concept the audience should grasp
- **Format**: Single sentence starting with "Understand how..." or "Learn how..."
- **Length**: 1 sentence max
- **Examples**:
  - ✅ "Understand how Aspire discovers services automatically and orchestrates them without hardcoded URLs."
  - ✅ "Learn how health checks provide visibility into service dependencies."
  - ✅ "Understand how distributed caching improves performance and enables scalability."
  - ❌ "Adding health checks to the API" (describes action, not learning)

### Prerequisites
- **Purpose**: Explicit list of what must be working before this lesson starts
- **Format**: Bullet list with checkmarks
- **Include**:
  - What should already be running/compiled
  - Environment requirements (Docker, etc.)
  - What the presenter should verify first
- **Example**:
  ```
  - .NET 10 SDK installed (`dotnet --version` shows 10.x)
  - Docker Desktop running
  - Visual Studio 2026 or VS Code with C# extension
  - From Lesson 1: AppHost.cs running successfully, dashboard showing both services as Running
  ```

### What We're Building
- **Purpose**: Frames the lesson in business/user terms, not technical implementation
- **Format**: 2-3 narrative sentences
- **Structure**: 
  1. State the problem (why should audience care?)
  2. State the solution (what Aspire does)
  3. State the specific lesson outcome (what we're learning)
- **Examples**:

**Lesson 1:**
```
We'll transform a basic web app into an orchestrated service mesh using .NET Aspire. 
Instead of hardcoding "the API is at localhost:5001," Aspire will discover it automatically 
and manage both services from a unified dashboard. By the end, the audience will see a real-world 
pattern they can take back to their projects.
```

**Lesson 3:**
```
The NWS API returns weather data, but it doesn't change every second. We can cache it in Redis — 
a fast, distributed cache. Aspire will automatically spin up a Redis container and inject it into 
our API. Result: responses measured in milliseconds instead of hundreds of milliseconds.
```

### Step-by-Step Guide
- **Purpose**: The actual implementation steps
- **Action**: DO NOT MODIFY — keep existing content as-is
- **Rationale**: These steps are already clear, accurate, and tested
- **Only change if**: Technical accuracy is wrong OR a step is completely unclear
- **Otherwise**: Copy verbatim from current speaker-notes.md

### Checkpoint: Verify & Demonstrate

#### Before moving forward, verify:
- **Purpose**: Checklist for presenter to know if they're on track
- **Format**: Numbered list with ✅ checkmarks
- **Content**: 
  - Specific commands to run (e.g., `curl`, `dotnet build`)
  - Specific URLs to navigate to
  - Specific states to observe (e.g., "resource shows Running")
- **Count**: Usually 3-5 items per lesson
- **Example**:
  ```
  **Before moving forward, verify:**
  1. ✅ `dotnet run --file AppHost.cs` launches successfully
  2. ✅ Aspire dashboard loads on http://localhost:15000
  3. ✅ Both "api" and "web" resources show as "Running" and "Healthy"
  4. ✅ Web app loads and displays weather data
  ```

#### What to show the audience:
- **Purpose**: Specific demo highlights that illustrate the lesson's concept
- **Format**: Bullet points with narrative guidance (not just "show X")
- **Content**: For each highlight, include:
  1. What to open/navigate to
  2. What to look for (specific details)
  3. What to say (suggested narration)
- **Structure**: Start with the simplest, end with the most impressive
- **Example (Lesson 1)**:
  ```
  **What to show the audience:**
  - **Resource Discovery**: Open Aspire dashboard. Point at resource list. Say: "Aspire found both 
    our services and is managing them. Watch the logs as I make a request..."
  - **Service Discovery in Action**: Click "Get Weather" in the web app. Show the request in the 
    dashboard Logs section. Highlight: "Notice the URL shows `https+http://api`. We didn't hardcode 
    a port number. Aspire handled that automatically."
  - **Unified Dashboard**: Show Endpoints section. Point out how Aspire exposed the right URLs 
    and ports for each service. Say: "This is what production needs — one place to see all your services."
  ```

#### Likely audience questions:
- **Purpose**: Pre-answer common questions so presenter isn't caught off guard
- **Format**: Q&A pairs
- **Content**:
  - Q: Phrase the question naturally, as an audience member would ask it
  - A: Keep answer 1-2 sentences, reference something from the checkpoint
- **Count**: Usually 3-4 per lesson
- **Example (Lesson 2)**:
  ```
  - Q: "Can I add custom health checks?" 
    A: "Yes. In Program.cs, use `builder.Services.AddHealthChecks()` and add checks for your specific needs."
  
  - Q: "Who calls this endpoint in production?" 
    A: "Kubernetes, Docker Swarm, Azure Container Apps, and monitoring systems. They poll it constantly 
       to decide if the container should stay up."
  ```

### Transition to Next Lesson

- **Purpose**: Narrative bridge explaining why the next lesson is logical
- **Format**: Two parts:
  1. **Recap** — One sentence summarizing what was just learned
  2. **Next lesson** — One sentence explaining why the next concept matters
- **Tone**: Not rushed. Take 30 seconds. Let the idea breathe.
- **Example (Lesson 1 → 2)**:
  ```
  **Recap:** We've built the foundation. Aspire orchestrates our services and provides service discovery.
  
  **Next lesson:** But in production, services fail. The API might be down. The external weather service 
  might be slow. How do we know? How do we alert the platform? We'll add health checks so Aspire can 
  detect when services are unhealthy — and you'll see how this becomes critical in cloud deployments.
  ```

### Fallback (If You Get Stuck)

- **Purpose**: Recovery strategy if the demo breaks at this lesson
- **Format**: Troubleshooting steps + reminder of where completed state lives
- **Content**: 
  1. 3-5 most common failure modes for this lesson
  2. Quick diagnostic command for each
  3. Reminder: "The completed state for this lesson is in `demoN/`"
- **Tone**: Calm and practical. This is the presenter's lifeline.
- **Example (Lesson 1)**:
  ```
  **Fallback (If You Get Stuck)**
  
  If the demo breaks at any step:
  - Verify .NET 10: `dotnet --version` (must be 10.x)
  - Check Docker is running: `docker ps`
  - Check ports aren't in use: `netstat -an | findstr :15000`
  - Verify AppHost.cs is in the solution root (not in a subfolder)
  
  The completed state for this lesson is already in `demo1/`. Copy it and continue.
  ```

---

## Lessons to Restructure

### Lesson 1: Aspire Basics – Service Discovery & Orchestration
- Current name: "Stage 0: Start → Demo 1"
- Demo folder: `demo1/`
- Key concept: Service discovery, unified orchestration
- Duration: ~15 minutes + demo

### Lesson 2: Production Readiness – Health Monitoring
- Current name: "Stage 1: Demo1 → Demo2"
- Demo folder: `demo2/`
- Key concept: Health checks, operational visibility
- Duration: ~10 minutes + demo

### Lesson 3: Performance – Distributed Caching
- Current name: "Stage 2: Demo2 → Demo3"
- Demo folder: `demo3/`
- Key concept: Redis caching, scalable performance
- Duration: ~10 minutes + demo

### Lesson 4: Intelligence – AI Integration
- Current name: "Stage 3: Demo3 → Demo4"
- Demo folder: `demo4/`
- Key concept: Modern AI integration, user value
- Duration: ~12 minutes + demo

### Lesson 5: Deployment – Cloud Ready
- Current name: "Stage 4: Demo4 → Complete"
- Demo folder: `complete/`
- Key concept: Infrastructure automation, one-command deployment
- Duration: ~12 minutes (or show process in Azure Portal)

---

## Example: Fully Filled Template (Lesson 1)

```markdown
## Lesson 1: Aspire Basics – Service Discovery & Orchestration

### Learning Objective
Understand how Aspire discovers services automatically and orchestrates them without hardcoded URLs.

### Prerequisites
- .NET 10 SDK installed (`dotnet --version` shows 10.x)
- Visual Studio 2026 or VS Code with C# extension
- Docker Desktop running (for later lessons)
- Basic understanding of web services and HTTP

### What We're Building
We'll transform a basic web app into an orchestrated service mesh using .NET Aspire. Instead of 
hardcoding "the API is at localhost:5001," Aspire will discover it automatically and manage both 
services from a unified dashboard. By the end, the audience will see a real-world pattern they can 
take back to their projects.

### Step-by-Step Guide

1. **Add Aspire to Solution**
   - Create a single-file `AppHost.cs` at the solution root (no separate project needed!)
   - Add new `ServiceDefaults` project:
     - `dotnet new aspire-servicedefaults`
     - `dotnet sln add ServiceDefaults`

[... keep all existing steps as-is ...]

### Checkpoint: Verify & Demonstrate

**Before moving forward, verify:**
1. ✅ `dotnet run --file AppHost.cs` launches successfully
2. ✅ Aspire dashboard loads on http://localhost:15000 (or assigned port)
3. ✅ Both "api" and "web" resources show as "Running" and "Healthy"
4. ✅ Navigate to http://localhost:5000 (or dashboard-provided URL) and see weather data

**What to show the audience:**
- **Resource Discovery**: Open the Aspire dashboard. Point to the resource list showing "api" and "web" 
  as separate boxes. Say: "Aspire discovered both services automatically. I didn't write any orchestration code. 
  It just figured it out."
- **Service Discovery in Action**: Make an API call from the web app (click "Get Weather"). Show the request 
  flowing through the Logs section. Highlight the URL: "Notice it shows `https+http://api`. We didn't 
  hardcode a port. Aspire handled service discovery automatically."
- **Unified Dashboard**: Show the Endpoints section. Point out how Aspire exposed the right ports for each service. 
  Say: "This is the single pane of glass for your distributed app. Production needs this visibility."

**Likely audience questions:**
- Q: "How does the web app know where the API is?" 
  A: "Via service discovery. In Program.cs we use `https+http://api` instead of hardcoding localhost:5001."
- Q: "Could I run 3 instances of the API?" 
  A: "Absolutely. Aspire would load-balance across them automatically."
- Q: "What if I want to attach a debugger?" 
  A: "Same way: `dotnet run --file AppHost.cs` works with VSCode F5 debugging."

### Transition to Next Lesson

**Recap:** We've built the foundation. Aspire orchestrates our services and provides service discovery automatically.

**Next lesson:** But in production, services fail. The API might go down. The external weather service might be slow. 
How do we know? How do we alert the platform? We'll add health checks so Aspire can detect when dependencies are 
unhealthy — and you'll see how this becomes critical in cloud deployments.

### Fallback (If You Get Stuck)

If the demo breaks:
- Verify .NET version: `dotnet --version` (must be 10.x)
- Check Docker is running: `docker ps`
- Check port conflicts: `netstat -an | findstr :15000`

The completed state for this lesson is in `demo1/`. Copy and continue.
```

---

## Timing Guide

**Total demo time: ~65 minutes + questions**

- Lesson 1: 15 min (Aspire basics + demo)
- Lesson 2: 10 min (health checks + demo)
- Lesson 3: 10 min (caching + demo)
- Lesson 4: 12 min (AI + demo)
- Lesson 5: 12 min (deployment + demo)
- Q&A / transitions: 6 min

This leaves room for audience engagement, technical issues, and natural pace.

---

## Validation Checklist

Before marking a lesson as complete, verify:

- [ ] Learning Objective is one sentence and clear
- [ ] Prerequisites are explicit and testable
- [ ] "What We're Building" frames the business value
- [ ] Step-by-Step Guide is unchanged (or only fixed for technical accuracy)
- [ ] Checkpoint has 3-5 verification items (presenter can check off)
- [ ] "What to show" has specific narration, not just "show X"
- [ ] "Likely questions" covers the most common asks
- [ ] Transition explains why the next lesson is logical
- [ ] Fallback gives presenter a recovery path
- [ ] Total lesson reads as a continuous narrative, not disconnected steps


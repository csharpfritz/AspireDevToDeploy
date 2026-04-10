# Speaker Notes: Aspire From Dev to Deploy

This document provides step-by-step instructions for progressing through the 5 savepoints in the Aspire conference talk, from `start` through `demo1-4` to `complete`.

## Overview

The demo showcases building a weather application called MyWeatherHub using .NET Aspire, demonstrating the journey from a basic web application to a fully distributed, cloud-ready application with AI capabilities.

## Lesson 1: Aspire Basics — Service Discovery & Dashboard

**Goal**: Transform a basic web application into an Aspire-enabled distributed application.

### What to Do:

1. **Add Aspire to Solution**
   - Create a single-file `AppHost.cs` at the solution root (no separate project needed!)
   - Add new `ServiceDefaults` project:
     - `dotnet new aspire-servicedefaults`
     - `dotnet sln add ServiceDefaults`

2. **Install NuGet Packages**

   **AppHost.cs** uses directives instead of a .csproj:
   ```csharp
   #:sdk Aspire.AppHost.Sdk@13.2.2
   #:project ./Api/Api.csproj
   #:project ./MyWeatherHub/MyWeatherHub.csproj
   ```

   **ServiceDefaults.csproj:**
   ```xml
   <PackageReference Include="Microsoft.Extensions.Http.Resilience" Version="10.4.0" />
   <PackageReference Include="Microsoft.Extensions.ServiceDiscovery" Version="10.4.0" />
   <PackageReference Include="OpenTelemetry.Exporter.OpenTelemetryProtocol" Version="1.15.2" />
   <PackageReference Include="OpenTelemetry.Extensions.Hosting" Version="1.15.2" />
   <PackageReference Include="OpenTelemetry.Instrumentation.AspNetCore" Version="1.15.1" />
   <PackageReference Include="OpenTelemetry.Instrumentation.Http" Version="1.15.0" />
   <PackageReference Include="OpenTelemetry.Instrumentation.Runtime" Version="1.15.0" />
   ```

3. **Add Project References**
   - Add ServiceDefaults reference to both Api and MyWeatherHub projects

4. **Update Program.cs Files**
   
   **MyWeatherHub/Program.cs:**
   - Add `builder.AddServiceDefaults();` after creating builder
   - Change HttpClient configuration from configuration-based URL to `"https+http://api"`
   - Add `app.MapDefaultEndpoints();` before mapping components

   **Api/Program.cs:**
   - Add `builder.AddServiceDefaults();` after creating builder  
   - Add `app.MapDefaultEndpoints();` before mapping API endpoints

5. **Create AppHost.cs** (single file at solution root — no AppHost project needed!)

   ```csharp
   #:sdk Aspire.AppHost.Sdk@13.2.2
   #:project ./Api/Api.csproj
   #:project ./MyWeatherHub/MyWeatherHub.csproj

   var builder = DistributedApplication.CreateBuilder(args);

   var theApi = builder.AddProject<Projects.Api>("api");

   var theWeb = builder.AddProject<Projects.MyWeatherHub>("web")
       .WaitFor(theApi)
       .WithReference(theApi)
       .WithExternalHttpEndpoints();

   builder.Build().Run();
   ```

   Run with: `dotnet run --file AppHost.cs` or `aspire run AppHost.cs`

**Key Demo Points:**
- Show Aspire dashboard launching
- Highlight the simplicity of a single-file AppHost — no extra project!
- Highlight service discovery working between web and API
- Show telemetry and logging in the dashboard

---

> **✅ STOP POINT** — Lesson 1 complete. Verify the Aspire dashboard shows both services running with service discovery. Demo savepoint: `demo1/`

---

## Lesson 2: Production Readiness — Health Monitoring

**Goal**: Add NWS External Service, and health monitoring to the API service.

### What to Do:


1. **Update AppHost.cs** - Add external service and health check

    ```csharp
       var nws = builder.AddExternalService("nws", "https://api.weather.gov");
    ```

2. **Install NuGet Package**
   
   **Api.csproj:**
   ```xml
   <PackageReference Include="AspNetCore.HealthChecks.Uris" Version="9.0.0" />
   ```

3. **Update Api/Program.cs**
   - Add health check configuration after `builder.AddServiceDefaults()`:

   ```csharp
   builder.Services.AddHealthChecks()
       .AddUrlGroup(new Uri("https://nws"), "NWS Weather API", HealthStatus.Unhealthy,
           configureClient: (services, client) =>
           {
               client.DefaultRequestHeaders.Add("User-Agent", "Microsoft - .NET Aspire Demo");
           });
   ```

   4. **Update NwsManager.cs**
   - Update NwsManager to use https://nws instead of https://api.weather.gov


   5. Add WithHealthCheck to AppHost.cs

         ```csharp
            var theApi = builder.AddProject<Projects.Api>("api")
            .WithHttpHealthCheck("/health")
            .WithReference(nws);
         ```

**Key Demo Points:**

- Show health check endpoint working
- Demonstrate health status in Aspire dashboard
- Show what happens when external dependency is unhealthy
	- Health check report on the dashboard

---

> **✅ STOP POINT** — Lesson 2 complete. Verify health checks appear in the Aspire dashboard. Demo savepoint: `demo2/`

---

## Lesson 2.5: Break It — Debugging with Health Checks & Copilot

**Goal**: Demonstrate the value of health checks by intentionally breaking the app, then use Copilot with Aspire agent config to diagnose and fix the problem.

### What to Do:

1. **Break the NWS URL**
   - In `apphost.cs`, change the NWS URL from `https://api.weather.gov` to the **incorrect** `https://api.weather.com`
   - Run the app and observe

2. **Show the Failure**
   - Open the Aspire dashboard
   - Show the health check status — the NWS health check should now show as **Unhealthy**
   - Navigate to the weather page and show the broken experience

3. **Use Copilot + Aspire to Diagnose**
   - Open Copilot and use the Aspire agent/skills to inspect the errors
   - Show how Copilot can read the Aspire dashboard health status and structured logs
   - Let Copilot identify the incorrect domain and suggest the fix

4. **Fix and Verify**
   - Apply the fix (revert to `https://api.weather.gov`)
   - Show health checks recovering in the dashboard
   - Confirm the app is working again

**Key Demo Points:**
- Health checks catch configuration errors before users do
- The Aspire dashboard makes failures immediately visible
- Copilot with Aspire skills can inspect live app state and diagnose issues
- This is the inner-loop developer experience — break, detect, fix, verify

---

> **✅ STOP POINT** — Lesson 2.5 complete. Health checks are back to healthy after fixing the URL. The audience has seen the break-detect-fix cycle.

---

## Lesson 3: Performance — Distributed Caching with Redis

**Goal**: Add Redis caching to improve API performance.

### What to Do:

1. **Install NuGet Packages**

   **Api.csproj:**

   ```xml
   <PackageReference Include="Aspire.StackExchange.Redis.OutputCaching" Version="13.2.2" />
   ```

   **AppHost.cs** — Add Redis hosting package directive:

   ```csharp
   #:package Aspire.Hosting.Redis@13.2.2
   ```

2. **Update AppHost.cs**
   - Add Redis resource (external NWS service already exists from Demo1):
   ```csharp
   var redis = builder.AddRedis("cache");

   var theApi = builder.AddProject<Projects.Api>("api")
       .WithHttpHealthCheck("/health")
       .WithReference(redis)
       .WaitFor(redis)
       .WithReference(nws);
   ```

3. **Update Api/Program.cs** (implementation details would be in API service registration)

**Key Demo Points:**
- Show Redis container automatically starting
- Demonstrate caching improving response times
- Show Redis data in Aspire dashboard
- Show RedisInsight
- Highlight external service reference to NWS API

---

> **✅ STOP POINT** — Lesson 3 complete. Verify Redis container is running and caching is working. Demo savepoint: `demo3/`

---

## Lesson 4: Intelligence — AI Integration with GitHub Models

**Goal**: Integrate AI-powered forecast summarization using GitHub Models.

### What to Do:

1. **Install NuGet Packages**
   
   **MyWeatherHub.csproj:**
   ```xml
   <PackageReference Include="Aspire.Azure.AI.Inference" Version="13.2.2-preview.1.26207.2" />
   <PackageReference Include="Microsoft.Extensions.AI" Version="10.4.1" />
   <PackageReference Include="Microsoft.Extensions.AI.OpenAI" Version="10.4.1" />
   ```

2. **Update AppHost.cs**
   - Add GitHub Models hosting package directive and model resource:
   ```csharp
   #:package Aspire.Hosting.GitHub.Models@13.2.2

   var ai = builder.AddGitHubModel("ai-model", "gpt-4o-mini");

   var theWeb = builder.AddProject<Projects.MyWeatherHub>("web")
       .WaitFor(theApi)
       .WithReference(theApi)
       .WithReference(ai)
       .WithExternalHttpEndpoints();
   ```

3. **Copy in ForecastSummarizer.cs**
   - Copy the finalized `ForecastSummarizer.cs` from `demo4/MyWeatherHub/` into your working `MyWeatherHub/` project
   - Walk through the key parts: IChatClient injection, prompt structure, telemetry

4. **Copy in updated Index.razor**
   - Copy the finalized `Index.razor` from `demo4/MyWeatherHub/Components/Pages/` into your working project
   - Highlight the AI summary display and how it calls ForecastSummarizer

**Key Demo Points:**
- Show AI integration working
- Demonstrate forecast summarization
- Show AI metrics and telemetry in dashboard
- Highlight GitHub Models integration

---

> **✅ STOP POINT** — Lesson 4 complete. Verify AI-powered forecast summarization is working. Demo savepoint: `demo4/`

---

## Lesson 5: Deployment — Azure Container Apps

**Goal**: Make the application ready for Azure deployment.

### What to Do:

1. **Add Azure Deployment Configuration**
   
   **Create azure.yaml:**
   ```yaml
   name: complete
   services:  
     app:
       language: dotnet
       project: ./AppHost.cs
       host: containerapp
   ```

2. **Add next-steps.md**
   - Documentation for post-deployment steps
   - Instructions for CI/CD setup
   - Troubleshooting guide

**Key Demo Points:**
- Show `azd init` command
- Demonstrate `azd up` deployment process
- Show running application in Azure
- Highlight Container Apps integration

---

> **✅ STOP POINT** — Lesson 5 complete. Application is deployment-ready with azure.yaml configured. Demo savepoint: `complete/`

---

## Demo Flow Tips

### Recommended Demo Sequence:

1. **Start with "start" folder** - Show basic web app
2. **Move to Lesson 1** - "Let's add Aspire!" - Show service discovery magic
3. **Progress to Lesson 2** - "Now let's add health monitoring"
4. **Lesson 2.5 interlude** - "Let's break something!" - Show health checks catching a bad URL, use Copilot to fix it
5. **Advance to Lesson 3** - "Time for some caching with Redis"
6. **Jump to Lesson 4** - "Let's add AI to make it smart"
7. **Finish with Lesson 5** - "And now let's deploy to Azure"

### Key Talking Points:

- **Single-File AppHost**: No separate project needed — just a `.cs` file with `#:sdk` and `#:package` directives
- **Service Discovery**: No more hardcoded URLs
- **Observability**: Built-in telemetry, logging, and metrics
- **Resource Management**: Automatic container orchestration
- **Health Monitoring**: Built-in health checks and monitoring
- **Scalability**: Redis caching for performance
- **AI Integration**: Modern AI capabilities with GitHub Models
- **Cloud Deployment**: One-command deployment to Azure

### Common Issues to Address:

- Docker Desktop must be running for Redis
- GitHub token needed for AI models
- Azure CLI required for deployment
- Show fallback scenarios when services are unavailable

### Audience Engagement:

- Ask about current microservices pain points
- Show before/after configuration complexity
- Highlight developer productivity improvements
- Demonstrate how Aspire reduces boilerplate code

---

## Prerequisites for Demo

- .NET 10 SDK installed
- Docker Desktop running
- Visual Studio 2026 or VS Code with C# extension
- Azure CLI (for deployment demo)
- GitHub account with access to GitHub Models (for AI demo)

## Backup Plans

- If Docker fails: Skip Redis demo, mention it would work
- If AI fails: Show code structure, mention it would work with proper token
- If Azure deployment fails: Show azure.yaml and explain the process

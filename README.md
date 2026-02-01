# Aspire: From Dev to Deployment

A hands-on workshop demonstrating how to build cloud-ready distributed applications with **.NET Aspire**. This repository contains all materials for a live-coding session that progressively transforms a basic weather application into a fully distributed, observable, and AI-enhanced solution ready for Azure deployment.

## 🎯 What You'll Learn

- Adding .NET Aspire orchestration to existing applications
- Service discovery and inter-service communication
- Built-in observability with the Aspire Dashboard
- Health checks and external service monitoring
- Distributed caching with Redis
- AI integration using GitHub Models
- One-command deployment to Azure Container Apps

## 📁 Repository Structure

| Folder | Description |
|--------|-------------|
| `start/` | Basic MyWeatherHub application - a Blazor frontend with a weather API backend. No Aspire yet. |
| `demo1/` | **Adding Aspire** - Introduces AppHost, ServiceDefaults, service discovery, and the Aspire Dashboard |
| `demo2/` | **Health Checks** - Adds health monitoring for the external NWS Weather API |
| `demo3/` | **Redis Caching** - Integrates Redis for output caching to improve API performance |
| `demo4/` | **AI Integration** - Adds AI-powered forecast summarization using GitHub Models (gpt-4o-mini) |
| `complete/` | **Deployment Ready** - Final application with Azure deployment configuration (`azure.yaml`) |

## 🏗️ Application Architecture

**MyWeatherHub** is a weather application consisting of:

- **MyWeatherHub** - Blazor web frontend that displays weather data
- **Api** - ASP.NET Core backend that fetches weather data from the National Weather Service API
- **AppHost** - .NET Aspire orchestration project (demo1+)
- **ServiceDefaults** - Shared service configuration for telemetry, health checks, and resilience (demo1+)

## 🚀 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (required for Redis in demo3+)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/) with [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit)
- [Azure CLI](https://docs.microsoft.com/cli/azure/install-azure-cli) (for deployment demo)
- [Azure Developer CLI (azd)](https://learn.microsoft.com/azure/developer/azure-developer-cli/install-azd) (for deployment demo)
- GitHub account with [GitHub Models](https://github.com/marketplace/models) access (for AI demo)

### Running a Demo

1. Navigate to the desired demo folder:
   ```bash
   cd demo1
   ```

2. Run the AppHost project:
   ```bash
   dotnet run --project AppHost
   ```

3. Open the Aspire Dashboard URL shown in the console output

> **Note:** For the `start/` folder (before Aspire), run the projects individually or use the solution's multiple startup project configuration.

## 📚 Resources & Documentation

### .NET Aspire
- [Aspire Homepage](https://aspire.dev)
- [.NET Aspire Overview](https://learn.microsoft.com/dotnet/aspire/get-started/aspire-overview)
- [.NET Aspire Documentation](https://learn.microsoft.com/dotnet/aspire/)
- [Aspire GitHub Repository](https://github.com/dotnet/aspire)
- [Aspire Samples](https://github.com/dotnet/aspire-samples)

### Technologies Used
- [ASP.NET Core](https://learn.microsoft.com/aspnet/core/)
- [Blazor](https://learn.microsoft.com/aspnet/core/blazor/)
- [Redis](https://redis.io/) / [Aspire Redis Integration](https://learn.microsoft.com/dotnet/aspire/caching/stackexchange-redis-integration)
- [GitHub Models](https://github.com/marketplace/models)
- [Microsoft.Extensions.AI](https://learn.microsoft.com/dotnet/ai/ai-extensions)

### Azure Deployment
- [Azure Container Apps](https://learn.microsoft.com/azure/container-apps/)
- [Deploy Aspire to Azure](https://learn.microsoft.com/dotnet/aspire/deployment/azure/aca-deployment)
- [Azure Developer CLI](https://learn.microsoft.com/azure/developer/azure-developer-cli/)

### External APIs
- [National Weather Service API](https://www.weather.gov/documentation/services-web-api)

## 🎤 Speaker Notes

Detailed step-by-step instructions for presenting this demo are available in [`speaker-notes.md`](speaker-notes.md).

## 📄 License

See [LICENSE](LICENSE) for details.

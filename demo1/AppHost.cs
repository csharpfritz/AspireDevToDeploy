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

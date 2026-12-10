// The .NET Aspire orchestrator, used for local development only. Running this project starts ApiService and Web
// together, gives each a service-discovery name and opens the Aspire dashboard (logs, traces, metrics).
// It is not deployed: in production each app runs as its own Azure Container App.
// See docs/ARCHITECTURE.md ("Projects") and https://aka.ms/dotnet/aspire.

IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

// The REST API. "apiservice" is the name Web uses to find it (https+http://apiservice), instead of a fixed port.
IResourceBuilder<ProjectResource> apiService = builder.AddProject<Projects.PersonalFinance_ApiService>("apiservice");

// The MVC frontend. WithReference passes it the ApiService address; WaitFor delays its start until ApiService is
// running, so the first page view does not hit an API that is still starting.
builder.AddProject<Projects.PersonalFinance_Web>("web")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();

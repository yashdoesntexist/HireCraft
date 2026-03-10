var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.HireCraft_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.HireCraft_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();

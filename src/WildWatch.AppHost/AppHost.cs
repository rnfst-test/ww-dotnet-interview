var builder = DistributedApplication.CreateBuilder(args);

var sql = builder.AddSqlServer("sql")
    .WithLifetime(ContainerLifetime.Persistent);

var wildwatchDb = sql.AddDatabase("wildwatchdb");

var apiService = builder.AddProject<Projects.WildWatch_ApiService>("apiservice")
    .WithHttpHealthCheck("/health")
    .WithReference(wildwatchDb)
    .WaitFor(wildwatchDb);

builder.AddProject<Projects.WildWatch_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();

var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithImageTag("16-alpine")
    .WithDataVolume();

var database = postgres.AddDatabase("aspiredb");

var api = builder.AddProject<Projects.AspirePoc_Api>("api")
    .WithReference(database)
    .WaitFor(database);

builder.AddProject<Projects.AspirePoc_Web>("webfrontend")
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();

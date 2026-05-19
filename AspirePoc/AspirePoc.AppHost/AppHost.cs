var builder = DistributedApplication.CreateBuilder(args);

var k8s = builder.AddKubernetesEnvironment("k8s");

var postgres = builder.AddPostgres("postgres")
    .WithImageTag("16-alpine")
    .WithDataVolume()
    .WithComputeEnvironment(k8s);

var database = postgres.AddDatabase("aspiredb");

var api = builder.AddProject<Projects.AspirePoc_Api>("api")
    .WithReference(database)
    .WaitFor(database)
    .WithExternalHttpEndpoints()
    .WithComputeEnvironment(k8s);

builder.AddProject<Projects.AspirePoc_Web>("webfrontend")
    .WithReference(api)
    .WaitFor(api)
    .WithExternalHttpEndpoints()
    .WithComputeEnvironment(k8s);

builder.Build().Run();

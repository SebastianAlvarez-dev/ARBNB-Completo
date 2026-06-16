using Projects;

var builder = DistributedApplication.CreateBuilder(args);
var postgres = builder
    .AddPostgres("servidorpostgres")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithPgAdmin(pg => pg.WithLifetime(ContainerLifetime.Persistent).WithHostPort(5555))
    .AddDatabase("BDPostgres");

// _ = builder
//     .AddSqlServer("servidorsqlserver")
//     .WithLifetime(ContainerLifetime.Persistent)
//     .AddDatabase("BDSqlServer");
_ = builder
    .AddProject<Api>("api")
    .WithExternalHttpEndpoints()
    .WithReference(postgres)
    .WaitFor(postgres);

builder.Build().Run();

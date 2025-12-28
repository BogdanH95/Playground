var builder = DistributedApplication.CreateBuilder(args);

var db = builder
    .AddSqlServer("SqlServer")
    .WithLifetime(ContainerLifetime.Persistent)
    .AddDatabase("M1Db");

builder.AddProject<Projects.Micro_M1>("M1")
    .WithReference(db)
    .WaitFor(db);

builder.Build().Run();
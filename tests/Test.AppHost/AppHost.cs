
using Platy.Aspire.Hosting.Azurite;

var builder = DistributedApplication.CreateBuilder(args);

// Adds Azurite instance with default ports
//builder.AddAzuriteInstance();

// Adds Azurite instance with container name
// builder.AddAzuriteInstance(containerName: "test-azurite");

// Adds Azurite instance with ports changed
//builder.AddAzurite("test-container-azurite", 5555, 5556, 55557);


// Adds Azurite instance with persistent lifetime
builder.AddAzuriteInstance(containerName: "test-azurite")
  .WithLifetime(ContainerLifetime.Persistent);

builder.Build().Run();

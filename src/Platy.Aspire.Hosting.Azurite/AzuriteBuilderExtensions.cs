using Azure.Identity;

namespace Platy.Aspire.Hosting.Azurite;

/// <summary>
/// Azurite Builder Extension
/// </summary>
public static class AzuriteBuilderExtensions
{
  /// <summary>
  ///   Adds the azurite instance.
  /// </summary>
  /// <param name="builder">The DistributedApplicationBuilder</param>
  /// <param name="registry">The container registry domain path</param>
  /// <param name="tag">The image tag</param>
  /// <param name="containerName">The name of the container.</param>
  /// <param name="namePrefix">The name prefix.</param>
  /// <returns></returns>
  public static IResourceBuilder<AzuriteResource> AddAzuriteInstance(this IDistributedApplicationBuilder builder,
    string registry = "mcr.microsoft.com",
    string tag = AzuriteContainerImageTags.Tag,
    string containerName = "azurite",
    string namePrefix = "")
  {
    ArgumentNullException.ThrowIfNull(builder);

    var finalContainerName = containerName.GetFinalForm(namePrefix);

    var instance = builder
      .AddAzurite(finalContainerName, registry: registry, tag: tag)
      .WithContainerName(finalContainerName);

    if (builder.KeepContainersRunning())
    {
      instance.WithLifetime(ContainerLifetime.Persistent);
    }

    if (!builder.Volatile())
    {
      instance.WithDataVolume($"{finalContainerName}-data", false);
    }

    return instance;
  }


  /// <summary>
  /// Add Azurite
  /// </summary>
  /// <param name="builder">The Distributed Application Builder</param>
  /// <param name="name">The container name</param>
  /// <param name="blobPort">The blob port</param>
  /// <param name="queuePort">The queue port</param>
  /// <param name="tablePort">The table port</param>
  /// <param name="registry">The container registry</param>
  /// <param name="tag">The Image tag</param>
  /// <returns></returns>
  /// <exception cref="DistributedApplicationException"></exception>
  /// <exception cref="InvalidOperationException"></exception>
  public static IResourceBuilder<AzuriteResource> AddAzurite(this IDistributedApplicationBuilder builder,
    [ResourceName] string name,
    int blobPort = 10000,
    int queuePort = 10001,
    int tablePort = 10002,
    string registry = "mcr.microsoft.com",
    string tag = AzuriteContainerImageTags.Tag)
  {
    ArgumentNullException.ThrowIfNull(builder);
    ArgumentNullException.ThrowIfNull(name);

    var instance = new AzuriteResource(name);

    BlobServiceClient? blobServiceClient = null;

    builder.Eventing.Subscribe<BeforeResourceStartedEvent>(instance, async (@event, ct) =>
    {
      var connectionString = await instance.ConnectionStringExpression.GetValueAsync(ct).ConfigureAwait(false);

      if (connectionString == null)
      {
        throw new DistributedApplicationException(
          $"ConnectionStringAvailableEvent was published for the '{instance.Name}' resource but the connection string was null.");
      }

      blobServiceClient = CreateBlobServiceClient(connectionString);
    });

    var healthCheckKey = $"{instance.Name}_check";

    builder.Services.AddHealthChecks().AddAzureBlobStorage(
      _ => blobServiceClient ?? throw new InvalidOperationException("BlobServiceClient is not initialized."),
      name: healthCheckKey);

    return builder.AddResource(instance)
      .WithHealthCheck(healthCheckKey)
      .WithImage(AzuriteContainerImageTags.Image, tag)
      .WithImageRegistry(registry)
      .WithEndpoint(
        AzuriteResource.BlobEndpointName, annotation =>
        {
          annotation.Port = blobPort;
          annotation.TargetPort = 10000;
          annotation.UriScheme = "http";
          annotation.IsProxied = false;
        })
      .WithEndpoint(
        AzuriteResource.QueueEndpointName, annotation =>
        {
          annotation.Port = queuePort;
          annotation.TargetPort = 10001;
          annotation.UriScheme = "http";
          annotation.IsProxied = false;
        })
      .WithEndpoint(
        AzuriteResource.TableEndpointName, annotation =>
        {
          annotation.Port = tablePort;
          annotation.TargetPort = 10002;
          annotation.UriScheme = "http";
          annotation.IsProxied = false;
        });
  }

  /// <summary>
  /// Add a data volume
  /// </summary>
  /// <param name="builder">The Resource Builder</param>
  /// <param name="name">The name of the data volume</param>
  /// <param name="isReadOnly">IsReadOnly</param>
  /// <returns></returns>
  public static IResourceBuilder<AzuriteResource> WithDataVolume(this IResourceBuilder<AzuriteResource> builder,
    string name, bool isReadOnly = false)
  {
    ArgumentNullException.ThrowIfNull(builder);

    return builder.WithVolume(name, "/data", isReadOnly);
  }

  /// <summary>
  /// With DataBindMount
  /// </summary>
  /// <param name="builder">The builder</param>
  /// <param name="source">The source directory</param>
  /// <param name="isReadOnly">Is ReadOnly</param>
  /// <returns></returns>
  public static IResourceBuilder<AzuriteResource> WithDataBindMount(this IResourceBuilder<AzuriteResource> builder,
    string source, bool isReadOnly = false)
  {
    ArgumentNullException.ThrowIfNull(builder);
    ArgumentNullException.ThrowIfNull(source);

    return builder.WithBindMount(source, "/data", isReadOnly);
  }

  private static BlobServiceClient CreateBlobServiceClient(string connectionString)
  {
    if (Uri.TryCreate(connectionString, UriKind.Absolute, out var uri))
    {
      return new BlobServiceClient(uri, new DefaultAzureCredential());
    }

    return new BlobServiceClient(connectionString);
  }
}

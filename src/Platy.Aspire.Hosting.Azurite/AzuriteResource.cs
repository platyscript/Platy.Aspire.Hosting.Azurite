namespace Platy.Aspire.Hosting.Azurite;

/// <summary>
/// The azurite resource
/// </summary>
/// <param name="name">The name of the container resource</param>
public class AzuriteResource(string name) : ContainerResource(name), IResourceWithConnectionString
{
  internal const string BlobEndpointName = "blob";
  internal const string QueueEndpointName = "queue";
  internal const string TableEndpointName = "table";

  private EndpointReference BlobEndpoint => new(this, BlobEndpointName);
  private EndpointReference QueueEndpoint => new(this, QueueEndpointName);
  private EndpointReference TableEndpoint => new(this, TableEndpointName);

  /// <summary>
  /// The connection string expression
  /// </summary>
  public ReferenceExpression ConnectionStringExpression =>
    AzuriteConnectionString.Create(BlobEndpoint, QueueEndpoint, TableEndpoint);
}

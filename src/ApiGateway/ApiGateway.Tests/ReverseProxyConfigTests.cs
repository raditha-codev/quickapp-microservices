using Microsoft.Extensions.Configuration;
using Xunit;

namespace ApiGateway.Tests;

public class ReverseProxyConfigTests
{
    private static IConfiguration LoadGatewayConfig() =>
        new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

    [Fact]
    public void EveryRouteReferencesAnExistingCluster()
    {
        var config = LoadGatewayConfig();
        var routes = config.GetSection("ReverseProxy:Routes").GetChildren().ToList();
        var clusterIds = config.GetSection("ReverseProxy:Clusters")
            .GetChildren()
            .Select(c => c.Key)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        Assert.NotEmpty(routes);
        Assert.NotEmpty(clusterIds);

        foreach (var route in routes)
        {
            var clusterId = route["ClusterId"];
            Assert.False(string.IsNullOrWhiteSpace(clusterId), $"Route '{route.Key}' is missing a ClusterId.");
            Assert.Contains(clusterId, clusterIds);
        }
    }

    [Fact]
    public void EveryClusterHasAtLeastOneDestination()
    {
        var config = LoadGatewayConfig();
        var clusters = config.GetSection("ReverseProxy:Clusters").GetChildren().ToList();

        Assert.NotEmpty(clusters);

        foreach (var cluster in clusters)
        {
            var destinations = cluster.GetSection("Destinations").GetChildren().ToList();
            Assert.True(destinations.Count > 0, $"Cluster '{cluster.Key}' must have at least one destination.");

            foreach (var destination in destinations)
            {
                var address = destination["Address"];
                Assert.False(
                    string.IsNullOrWhiteSpace(address),
                    $"Destination '{destination.Key}' in cluster '{cluster.Key}' is missing an Address.");
                Assert.True(
                    Uri.TryCreate(address, UriKind.Absolute, out _),
                    $"Destination '{destination.Key}' in cluster '{cluster.Key}' has an invalid Address '{address}'.");
            }
        }
    }
}

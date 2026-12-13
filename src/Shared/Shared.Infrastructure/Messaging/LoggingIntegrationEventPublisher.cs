using System.Text.Json;
using Microsoft.Extensions.Logging;
using Shared.Contracts.Events;

namespace Shared.Infrastructure.Messaging;

/// <summary>
/// Publishes integration events to the structured log. Stand-in until a message broker
/// (e.g. RabbitMQ) publisher is registered in its place.
/// </summary>
public class LoggingIntegrationEventPublisher(ILogger<LoggingIntegrationEventPublisher> logger)
    : IIntegrationEventPublisher
{
    public Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
        where TEvent : class
    {
        logger.LogInformation("Integration event {EventType} published: {Payload}",
            typeof(TEvent).Name, JsonSerializer.Serialize(integrationEvent));

        return Task.CompletedTask;
    }
}

using Azure.Messaging.ServiceBus;
using Datum.Shared.Domain;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Datum.Shared.Infrastructure.MessageBus;

/// <summary>
/// Azure Service Bus implementation of IMessageBus.
/// Publishes integration events to Azure Service Bus topics.
/// </summary>
public class AzureServiceBusMessageBus : IMessageBus, IAsyncDisposable
{
    private readonly ServiceBusClient _client;
    private readonly ServiceBusSender _sender;
    private readonly ILogger<AzureServiceBusMessageBus> _logger;
    private readonly string _sourceService;

    public AzureServiceBusMessageBus(
        IConfiguration configuration,
        ILogger<AzureServiceBusMessageBus> logger)
    {
        _logger = logger;
        _sourceService = configuration["ServiceName"] ?? "Unknown";

        var connectionString = configuration.GetConnectionString("ServiceBus");
        if (string.IsNullOrEmpty(connectionString))
        {
            _logger.LogWarning("ServiceBus connection string not configured. Integration events will not be published.");
            // Create a no-op client if connection string is not configured
            // This allows services to run locally without Service Bus
            return;
        }

        _client = new ServiceBusClient(connectionString);
        _sender = _client.CreateSender("integration-events");
    }

    public async Task PublishAsync(IIntegrationEvent integrationEvent, CancellationToken ct = default)
    {
        if (_sender == null)
        {
            _logger.LogDebug("ServiceBus not configured. Skipping event: {EventType}", integrationEvent.GetType().Name);
            return;
        }

        try
        {
            var eventType = integrationEvent.GetType().Name;
            var body = System.Text.Json.JsonSerializer.Serialize(integrationEvent, integrationEvent.GetType());
            
            var message = new ServiceBusMessage(body)
            {
                MessageId = integrationEvent.EventId.ToString(),
                Subject = eventType,
                ContentType = "application/json",
                ApplicationProperties =
                {
                    ["EventType"] = eventType,
                    ["SourceService"] = integrationEvent.SourceService,
                    ["OccurredOn"] = integrationEvent.OccurredOn.ToString("O")
                }
            };

            await _sender.SendMessageAsync(message, ct);
            _logger.LogInformation(
                "Published integration event: {EventType} (EventId: {EventId})",
                eventType,
                integrationEvent.EventId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Failed to publish integration event: {EventType} (EventId: {EventId})",
                integrationEvent.GetType().Name,
                integrationEvent.EventId);
            throw;
        }
    }

    public async Task PublishBatchAsync(IEnumerable<IIntegrationEvent> integrationEvents, CancellationToken ct = default)
    {
        if (_sender == null)
        {
            _logger.LogDebug("ServiceBus not configured. Skipping batch publish.");
            return;
        }

        var events = integrationEvents.ToList();
        if (!events.Any())
            return;

        try
        {
            using var messageBatch = await _sender.CreateMessageBatchAsync(ct);
            
            foreach (var integrationEvent in events)
            {
                var eventType = integrationEvent.GetType().Name;
                var body = System.Text.Json.JsonSerializer.Serialize(integrationEvent, integrationEvent.GetType());
                
                var message = new ServiceBusMessage(body)
                {
                    MessageId = integrationEvent.EventId.ToString(),
                    Subject = eventType,
                    ContentType = "application/json",
                    ApplicationProperties =
                    {
                        ["EventType"] = eventType,
                        ["SourceService"] = integrationEvent.SourceService,
                        ["OccurredOn"] = integrationEvent.OccurredOn.ToString("O")
                    }
                };

                if (!messageBatch.TryAddMessage(message))
                {
                    // Batch is full, send current batch and create new one
                    await _sender.SendMessagesAsync(messageBatch, ct);
                    var newBatch = await _sender.CreateMessageBatchAsync(ct);
                    newBatch.TryAddMessage(message);
                }
            }

            if (messageBatch.Count > 0)
            {
                await _sender.SendMessagesAsync(messageBatch, ct);
            }

            _logger.LogInformation(
                "Published {Count} integration events in batch",
                events.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish batch of integration events");
            throw;
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_sender != null)
        {
            await _sender.DisposeAsync();
        }
        if (_client != null)
        {
            await _client.DisposeAsync();
        }
    }
}


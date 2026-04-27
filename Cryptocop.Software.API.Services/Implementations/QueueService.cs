using System.Text.Json;
using RabbitMQ.Client;
using Cryptocop.Software.API.Services.Interfaces;

namespace Cryptocop.Software.API.Services.Implementations;

public class QueueService : IQueueService, IDisposable
{
    private readonly IConnectionFactory _connectionFactory;
    private List<IConnection> _connections = [];
    private List<IChannel> _subscriberChannels = [];

    public QueueService(IConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task PublishMessageAsync(string routingKey, object body)
    {
        await using var connection = await _connectionFactory.CreateConnectionAsync();
        _connections.Add(connection);
        await using var channel = await connection.CreateChannelAsync();
        _subscriberChannels.Add(channel);

        await channel.ExchangeDeclareAsync(exchange: "cryptocop-message", type: ExchangeType.Topic, durable: true, autoDelete: false);
        await channel.BasicPublishAsync(exchange: "cryptocop-message", routingKey, body: JsonSerializer.SerializeToUtf8Bytes(body));
    }

    public async void Dispose()
    {
        foreach (var channel in _subscriberChannels)
        {
            try
            {
                if (channel.IsOpen)
                    await channel.CloseAsync();
                await channel.DisposeAsync();
            }
            catch
            {
                // ignored
            }
        }
        _subscriberChannels.Clear();

        foreach (var connection in _connections)
        {
            try
            {
                if (connection.IsOpen)
                    await connection.CloseAsync();
                await connection.DisposeAsync();
            }
            catch
            {
                // ignored
            }
        }
        _connections.Clear();
    }
}
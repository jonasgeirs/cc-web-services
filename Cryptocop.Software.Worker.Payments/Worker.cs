using System.Text;
using System.Text.Json;
using CreditCardValidator;
using Cryptocop.Software.Shared.Contracts.Dtos;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Cryptocop.Software.Worker.Payments;

public class Worker(ILogger<Worker> logger, IConnectionFactory connectionFactory) : BackgroundService
{
    private readonly ILogger<Worker> _logger = logger;
    private readonly IConnectionFactory _connectionFactory = connectionFactory;
    private  IConnection? _connection;
    private  IChannel? _channel;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (_logger.IsEnabled(LogLevel.Information))
        {
            _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
        }

        _connection = await _connectionFactory.CreateConnectionAsync();
        _channel = await _connection.CreateChannelAsync();

        await _channel.ExchangeDeclareAsync(exchange: "cryptocop-message", type: ExchangeType.Topic, durable: true, autoDelete: false);

        await _channel.QueueDeclareAsync(queue: "payment-queue", durable: true, exclusive: false, autoDelete: false, arguments: null);

        await _channel.QueueBindAsync(queue: "payment-queue", exchange: "cryptocop-message", routingKey: "create-order");

        await _channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false);

        _logger.LogInformation("{Consumer} listening on queue: {Queue}", GetType().Name, "payment-queue");

        _logger.LogInformation("[*] Waiting for messages.");

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.ReceivedAsync += async (model, ea) =>
        {
            byte[] body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);

            _logger.LogInformation($"[!] Received {message}");

            var order = JsonSerializer.Deserialize<OrderDto>(message);

            if (order == null)
            {
                await _channel.BasicNackAsync(deliveryTag: ea.DeliveryTag, multiple: false, requeue: false);
                return;
            }

            _logger.LogInformation($"[°] Validating credit card number: {order.CreditCard} for order id: {order.Id}");

            CreditCardDetector detector = new CreditCardDetector(order.CreditCard);

            _logger.LogInformation($"[?] Credit card number is valid: {detector.IsValid()}");

            if (!detector.IsValid())
            {
                _logger.LogInformation($"[x] Credit card number is invalid, sending negative acknowledgement");
                await _channel.BasicNackAsync(deliveryTag: ea.DeliveryTag, multiple: false, requeue: false);
                
                return;
            }

            _logger.LogInformation($"[+] Successfully validated credit card number from message!");

            await _channel.BasicAckAsync(deliveryTag: ea.DeliveryTag, multiple: false);
        };

        await _channel.BasicConsumeAsync(queue: "payment-queue", autoAck: false, consumer: consumer);


        await Task.Delay(Timeout.Infinite, stoppingToken);  
    }

    
    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_channel != null)
        {
            await _channel.CloseAsync();
            await _channel.DisposeAsync();
        }

        if (_connection != null)
        {
            await _connection.CloseAsync();
            await _connection.DisposeAsync();
        }

        await base.StopAsync(cancellationToken);
    }
}

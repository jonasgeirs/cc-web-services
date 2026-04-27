using System.Net;
using System.Text;
using System.Text.Json;
using Cryptocop.Software.Shared.Contracts.Dtos;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace Cryptocop.Software.Worker.Emails;
public class Worker(ILogger<Worker> logger, IConnectionFactory connectionFactory) : BackgroundService
{
    private readonly ILogger<Worker> _logger = logger;
    private readonly IConnectionFactory _connectionFactory = connectionFactory;
    private IConnection? _connection;
    private IChannel? _channel;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (_logger.IsEnabled(LogLevel.Information))
        {
            _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
        }

        _connection = await _connectionFactory.CreateConnectionAsync();
        _channel = await _connection.CreateChannelAsync();

        await _channel.ExchangeDeclareAsync(exchange: "cryptocop-message", type: ExchangeType.Topic, durable: true, autoDelete: false);

        await _channel.QueueDeclareAsync(queue: "email-queue", durable: true, exclusive: false, autoDelete: false, arguments: null);

        await _channel.QueueBindAsync(queue: "email-queue", exchange: "cryptocop-message", routingKey: "create-order");

        await _channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false);

        _logger.LogInformation("{Consumer} listening on queue: {Queue}", GetType().Name, "email-queue");

        _logger.LogInformation("[*] Waiting for messages.");

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.ReceivedAsync += async (model, ea) =>
        {
            try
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
                var apiKey = Environment.GetEnvironmentVariable("SENDGRID_API_KEY");

                if (string.IsNullOrEmpty(apiKey))
                {
                    _logger.LogInformation("SendGrid API key not found");
                    await _channel.BasicNackAsync(deliveryTag: ea.DeliveryTag, multiple: false, requeue: false);
                    return;
                }

                _logger.LogInformation($"[°] Sending email to {order.Email}");

                var client = new SendGridClient(apiKey);
                var from = new EmailAddress("insert sender email address", "CryptoCop");
                var subject = "Order Created Successfully";
                var to = new EmailAddress(order.Email, order.FullName);

                var plainTextContent = $@"
                Thank you for your order!
                Order details
                Name: {order.FullName}
                Address: {order.StreetName} {order.HouseNumber}
                City: {order.City}
                Zip code: {order.ZipCode}
                Country: {order.Country}
                Date of order: {order.OrderDate:dd.MM.yyyy}
                Total price: {order.TotalPrice}
                Order items:
                {string.Join("\n", order.OrderItems.Select(i => $@"
                    {i.ProductIdentifier}
                    Quantity: {i.Quantity}
                    Unit price: {i.UnitPrice}
                    Total price: {i.TotalPrice}
                "))}";

                var htmlContent = $@"
                <!DOCTYPE html>
                <html>
                    <head>
                        <meta charset='utf-8'>
                    </head>
                    <body>
                        <h1>Thank you for your order!</h1>
                        <h3>Order details</h3>
                        <p>Name: {order.FullName}</p>
                        <p>Address: {order.StreetName} {order.HouseNumber}</p>
                        <p>City: {order.City}</p>
                        <p>Zip code: {order.ZipCode}</p>
                        <p>Country: {order.Country}</p>
                        <p>Date of order: {order.OrderDate:dd/MM/yyyy}</p>
                        <p>Total price: {order.TotalPrice}</p>
                        <p>Order items:</p>
                        {string.Join("\n", order.OrderItems.Select(i => $@"
                            <ul>
                                <li>
                                    {i.ProductIdentifier}
                                </li>
                                <li>
                                    Quantity: {i.Quantity}
                                </li>
                                <li>
                                    Unit price: {i.UnitPrice}
                                </li>
                                <li>
                                    Total price: {i.TotalPrice}
                                </li>
                            </ul>
                        "))}
                    </body>
                </html>";
                
                var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);
                var response = await client.SendEmailAsync(msg);

                if (response.StatusCode == HttpStatusCode.Accepted)
                {
                    _logger.LogInformation($"[+] Email sent successfully");
                }
                else
                {
                    _logger.LogInformation($"[x] Email not sent, status code: {response.StatusCode}");
                    await _channel.BasicNackAsync(deliveryTag: ea.DeliveryTag, multiple: false, requeue: false);
                    
                    return;
                }

                await _channel.BasicAckAsync(deliveryTag: ea.DeliveryTag, multiple: false);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        };

        await _channel.BasicConsumeAsync(queue: "email-queue", autoAck: false, consumer: consumer);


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

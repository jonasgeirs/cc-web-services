using Cryptocop.Software.Worker.Payments;
using RabbitMQ.Client;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

builder.Services.AddSingleton<IConnectionFactory>(_ => new ConnectionFactory
{
    HostName = builder.Configuration.GetValue<string>("RabbitMQ:Host") ?? "",
    UserName = builder.Configuration.GetValue<string>("RabbitMQ:User") ?? "",
    Password = builder.Configuration.GetValue<string>("RabbitMQ:Password") ?? ""
});

var host = builder.Build();
host.Run();

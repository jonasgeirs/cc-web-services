using System.Text;
using System.Text.Json.Serialization;
using Cryptocop.Software.API.Repositories.Contexts;
using Cryptocop.Software.API.Repositories.Implementations;
using Cryptocop.Software.API.Repositories.Interfaces;
using Cryptocop.Software.API.Services.Implementations;
using Cryptocop.Software.API.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RabbitMQ.Client;

var builder = WebApplication.CreateBuilder(args);

//HttpClients for Cryptocurrency, Exchange and Shopping cart services
//Client is mock API for messari.io, base url in appsettings.json
builder.Services.AddHttpClient<ICryptoCurrencyService, CryptoCurrencyService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration.GetValue<string>("MessariApiBaseUrl") ?? "");
});
builder.Services.AddHttpClient<IExchangeService, ExchangeService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration.GetValue<string>("MessariApiBaseUrl") ?? "");
});
builder.Services.AddHttpClient<IShoppingCartService, ShoppingCartService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration.GetValue<string>("MessariApiBaseUrl") ?? "");
});

//RabbitMQ connection factory, values in appsettings.json
builder.Services.AddSingleton<IConnectionFactory>(_ => new ConnectionFactory
{
    HostName = builder.Configuration.GetValue<string>("RabbitMQ:Host") ?? "",
    UserName = builder.Configuration.GetValue<string>("RabbitMQ:User") ?? "",
    Password = builder.Configuration.GetValue<string>("RabbitMQ:Password") ?? ""
});

//Queue
builder.Services.AddScoped<IQueueService, QueueService>();
//Account/User
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
//Token
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<ITokenRepository, TokenRepository>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
//Shopping cart
builder.Services.AddScoped<IShoppingCartRepository, ShoppingCartRepository>();
//Address
builder.Services.AddScoped<IAddressService, AddressService>();
builder.Services.AddScoped<IAddressRepository, AddressRepository>();
//Payment
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
//Order
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

//DbContext, connection string in appsettings.json
builder.Services.AddDbContext<CryptoCopDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DatabaseConnectionString") ?? throw new InvalidOperationException("DatabaseConnectionString is not set"),
        b => b.MigrationsAssembly("Cryptocop.Software.API")
    )
);

//JWT bearer token validation
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
	    options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            //Values in appsettings.json
            ValidIssuer = builder.Configuration.GetValue<string>("TokenAuthentication:Authority"),
            ValidAudience = builder.Configuration.GetValue<string>("TokenAuthentication:Audience"),
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration.GetValue<string>("TokenAuthentication:SigningKey") ?? ""))
        };

        options.MapInboundClaims = false;

        //OnTokenValidated event
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var claimsPrincipal = context.Principal;
                
                var tokenId = claimsPrincipal?.FindFirst("TokenId")?.Value ?? "0";

                if (tokenId == "0")
                {
                    Console.WriteLine("TokenId not found");
                    context.Fail("TokenId not found");
                }

                var jwtTokenService = context.HttpContext.RequestServices.GetRequiredService<IJwtTokenService>();

                if (await jwtTokenService.IsTokenBlacklistedAsync(int.Parse(tokenId)))
                {
                    Console.WriteLine("Token is blacklisted");
                    context.Fail("Token is blacklisted");
                }
            }
        };
    }
);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

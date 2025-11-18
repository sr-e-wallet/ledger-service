using Serilog;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Confluent.Kafka;
using StackExchange.Redis;
using Nest;
using Prometheus;
using Ledger.Infrastructure.Persistence;
using Ledger.Domain.Repositories;
using Ledger.Infrastructure.Repositories;
using Ledger.Infrastructure.Messaging;
using Ledger.Infrastructure.Messaging.Kafka;
using Ledger.Infrastructure.Caching;
using Ledger.Infrastructure.Locking;
using Ledger.Infrastructure.Search;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/ledger-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Ledger Service API",
        Version = "v1",
        Description = "E-Wallet Ledger Service - Double-Entry Bookkeeping System"
    });
});

// Database
builder.Services.AddDbContext<LedgerDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("LedgerDatabase"),
        npgsqlOptions => npgsqlOptions.EnableRetryOnFailure(3)
    )
);

// Repositories
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<ILedgerEntryRepository, LedgerEntryRepository>();

// MediatR
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(Ledger.Application.Commands.Accounts.CreateAccountCommand).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(Ledger.Infrastructure.EventHandlers.TransactionCompletedEventHandler).Assembly);
});

// Kafka
var kafkaConfig = new ProducerConfig
{
    BootstrapServers = builder.Configuration["Kafka:BootstrapServers"]
};
builder.Services.AddSingleton<IProducer<string, string>>(new ProducerBuilder<string, string>(kafkaConfig).Build());
builder.Services.AddSingleton<IEventPublisher, KafkaEventPublisher>();

// Redis
var redisConnection = ConnectionMultiplexer.Connect(builder.Configuration["Redis:ConnectionString"]!);
builder.Services.AddSingleton<IConnectionMultiplexer>(redisConnection);
builder.Services.AddSingleton<ICacheService, RedisCacheService>();
builder.Services.AddSingleton<IDistributedLockService, RedisDistributedLockService>();

// Elasticsearch
var elasticSettings = new ConnectionSettings(new Uri(builder.Configuration["Elasticsearch:Url"]!))
    .DefaultIndex("transaction-history");
builder.Services.AddSingleton<IElasticClient>(new ElasticClient(elasticSettings));
builder.Services.AddSingleton<ITransactionSearchService, ElasticsearchTransactionSearchService>();

// Health checks
builder.Services.AddHealthChecks()
    .AddNpgSql(builder.Configuration.GetConnectionString("LedgerDatabase")!)
    .AddRedis(builder.Configuration["Redis:ConnectionString"]!);

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();

app.UseHttpsRedirection();

app.UseAuthorization();

// Prometheus metrics
app.UseMetricServer();
app.UseHttpMetrics();

app.MapControllers();

app.MapHealthChecks("/health");

app.Run();

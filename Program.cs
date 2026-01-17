using DescargaPdfWorker.Application.Services;
using DescargaPdfWorker.Common.Options;
using DescargaPdfWorker.Infrastructure.Http;
using DescargaPdfWorker.Infrastructure.Persistence;
using DescargaPdfWorker.Infrastructure.Storage;
using DescargaPdfWorker.Infrastructure.Time;
using DescargaPdfWorker;

var builder = Host.CreateApplicationBuilder(args);

// Agregamos configuracion tipada (App section)
builder.Services.Configure<AppOptions>(builder.Configuration.GetSection("App"));

// HttpClient eficiente y timeout
builder.Services.AddHttpClient(HttpDownloader.NamedClient)
    .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
    {
        PooledConnectionLifetime = TimeSpan.FromMinutes(5),
        MaxConnectionsPerServer = 50
    })
    .SetHandlerLifetime(TimeSpan.FromMinutes(10));

// DI (Implementaciones y Abstracciones)
builder.Services.AddSingleton<SystemClock>();
builder.Services.AddSingleton<InstanceToken>();
builder.Services.AddSingleton<HttpDownloader>();
builder.Services.AddSingleton<FileSystemStorage>();
builder.Services.AddSingleton<MySqlDocumentRepository>();
builder.Services.AddSingleton<DocumentDownloadService>();

// Worker
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
await host.RunAsync();

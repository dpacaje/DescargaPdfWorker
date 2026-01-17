using DescargaPdfWorker.Application.Services;
using DescargaPdfWorker.Common.Options;
using Microsoft.Extensions.Options;

namespace DescargaPdfWorker;

internal class Worker : BackgroundService
{
    private readonly DocumentDownloadService _service;
    private readonly AppOptions _cfg;
    private readonly ILogger<Worker> _log;

    public Worker(
        DocumentDownloadService service,
        IOptions<AppOptions> cfg,
        ILogger<Worker> log)
    {
        _service = service;
        _cfg = cfg.Value;
        _log = log;
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        _log.LogInformation("Worker iniciado. Modo RunOnce={RunOnce}", _cfg.RunOnce);

        do
        {
            var count = await _service.ProcessOneBatchAsync(ct);

            if (count == 0)
            {
                if (_cfg.RunOnce)
                {
                    _log.LogInformation("No hay pendientes. Finalizando (run-once).");
                    break;
                }

                await Task.Delay(TimeSpan.FromSeconds(_cfg.PollIntervalSeconds), ct);
            }

            // si hubo trabajo, intenta inmediatamente otro lote (hasta vaciar)
        } while (!ct.IsCancellationRequested);

        _log.LogInformation("Worker detenido.");
    }
}

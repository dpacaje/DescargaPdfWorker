using DescargaPdfWorker.Common.Abstractions;
using DescargaPdfWorker.Common.Models;
using DescargaPdfWorker.Common.Options;
using DescargaPdfWorker.Infrastructure.Http;
using DescargaPdfWorker.Infrastructure.Persistence;
using DescargaPdfWorker.Infrastructure.Storage;
using Microsoft.Extensions.Options;

namespace DescargaPdfWorker.Application.Services;

internal class DocumentDownloadService
{
    private readonly MySqlDocumentRepository _repo;
    private readonly HttpDownloader _downloader;
    private readonly FileSystemStorage _storage;
    private readonly AppOptions _cfg;
    private readonly ILogger<DocumentDownloadService> _log;

    public DocumentDownloadService(
        MySqlDocumentRepository repo,
        HttpDownloader downloader,
        FileSystemStorage storage,
        IOptions<AppOptions> cfg,
        ILogger<DocumentDownloadService> log)
    {
        _repo = repo;
        _downloader = downloader;
        _storage = storage;
        _cfg = cfg.Value;
        _log = log;
    }

    public async Task<int> ProcessOneBatchAsync(CancellationToken ct)
    {
        var items = await _repo.TakeAndLockBatchAsync(_cfg.BatchSize, ct);
        if (items.Count == 0) return 0;

        _log.LogInformation("Procesando lote de {Count} documentos...", items.Count);

        await Parallel.ForEachAsync(
            items,
            new ParallelOptions { MaxDegreeOfParallelism = _cfg.MaxParallelism, CancellationToken = ct },
            async (doc, token) => await ProcessOneAsync(doc, token));

        return items.Count;
    }

    private async Task ProcessOneAsync(Document d, CancellationToken ct)
    {
        try
        {
            var safeName = NameSanitizer.MakeSafe($"{d.Id}_{d.Cliente}_{d.Concepto}_{d.Nombre}.pdf");
            using var mem = new MemoryStream();
            await _downloader.DownloadToStreamAsync(d.Url, mem, TimeSpan.FromSeconds(_cfg.HttpTimeoutSeconds), ct);
            mem.Position = 0;

            await _storage.SaveAsync(safeName, mem, ct);
            await _repo.MarkSuccessAsync(d.Id, ct);
        }
        catch (Exception ex)
        {
            await _repo.MarkFailureAsync(d.Id, ex.Message, ct);
        }
    }
}

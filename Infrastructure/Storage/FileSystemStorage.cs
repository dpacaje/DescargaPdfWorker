using DescargaPdfWorker.Common.Options;
using Microsoft.Extensions.Options;

namespace DescargaPdfWorker.Infrastructure.Storage;

internal class FileSystemStorage
{
    private readonly string _outputDir;
    private readonly ILogger<FileSystemStorage> _log;

    public FileSystemStorage(IOptions<AppOptions> cfg, ILogger<FileSystemStorage> log)
    {
        _outputDir = cfg.Value.OutputDir;
        _log = log;
        Directory.CreateDirectory(_outputDir);
    }

    public async Task SaveAsync(string fileName, Stream content, CancellationToken ct)
    {
        var path = Path.Combine(_outputDir, fileName);
        await using var fs = File.Create(path);
        await content.CopyToAsync(fs, ct);
        _log.LogDebug("Guardado: {Path}", path);
    }
}

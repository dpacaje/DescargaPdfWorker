namespace DescargaPdfWorker.Infrastructure.Http;

public sealed class HttpDownloader
{
    public const string NamedClient = "downloader";
    private readonly IHttpClientFactory _factory;
    private readonly ILogger<HttpDownloader> _log;

    public HttpDownloader(IHttpClientFactory factory, ILogger<HttpDownloader> log)
    {
        _factory = factory; _log = log;
    }

    public async Task DownloadToStreamAsync(string url, Stream destination, TimeSpan timeout, CancellationToken ct)
    {
        var client = _factory.CreateClient(NamedClient);
        client.Timeout = timeout;

        using var resp = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct);
        resp.EnsureSuccessStatusCode();

        await using var src = await resp.Content.ReadAsStreamAsync(ct);
        await src.CopyToAsync(destination, ct);
    }
}

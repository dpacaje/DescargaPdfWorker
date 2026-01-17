namespace DescargaPdfWorker.Common.Options;

internal class AppOptions
{
    public string ConnectionString { get; set; } = "";
    public string OutputDir { get; set; } = "";
    public int BatchSize { get; set; } = 150;
    public int MaxParallelism { get; set; } = 15;
    public int PollIntervalSeconds { get; set; } = 60;
    public int HttpTimeoutSeconds { get; set; } = 90;
    public bool RunOnce { get; set; } = false;
    public string? InstanceId { get; set; }
    public int LockStaleMinutes { get; set; } = 30;
}

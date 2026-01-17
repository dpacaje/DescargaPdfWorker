using DescargaPdfWorker.Common.Options;
using Microsoft.Extensions.Options;

namespace DescargaPdfWorker.Infrastructure.Time;

internal sealed class InstanceToken
{
    public string Value { get; }

    public InstanceToken(IOptions<AppOptions> opts)
    {
        Value = string.IsNullOrWhiteSpace(opts.Value.InstanceId)
            ? $"wrk-{Guid.NewGuid():N}"
            : opts.Value.InstanceId!;
    }

    public override string ToString() => Value;
}

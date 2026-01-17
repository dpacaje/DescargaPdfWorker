using Dapper;
using DescargaPdfWorker.Infrastructure.Time;
using DescargaPdfWorker.Common.Models;
using DescargaPdfWorker.Common.Options;
using Microsoft.Extensions.Options;
using MySqlConnector;

namespace DescargaPdfWorker.Infrastructure.Persistence;

internal class MySqlDocumentRepository
{
    private readonly string _cs;
    private readonly InstanceToken _token;
    private readonly AppOptions _cfg;

    public MySqlDocumentRepository(
    IOptions<AppOptions> cfg,
    InstanceToken token)
    {
        _cs = cfg.Value.ConnectionString;
        _cfg = cfg.Value;
        _token = token;
    }

    public async Task<IReadOnlyList<Document>> TakeAndLockBatchAsync(int batchSize, CancellationToken ct)
    {
        using var con = new MySqlConnection(_cs);
        await con.OpenAsync(ct);
        using var tx = await con.BeginTransactionAsync(ct);

        await con.ExecuteAsync(
            @"UPDATE documentos
            SET locked_at=NULL, locked_by=NULL
            WHERE locked_at IS NOT NULL
            AND locked_at < (NOW() - INTERVAL @stale MINUTE)
            AND estado=0;",
        new { stale = _cfg.LockStaleMinutes }, tx);

        var affected = await con.ExecuteAsync(
            @$"UPDATE documentos
            SET locked_at = NOW(), locked_by = @token
            WHERE estado = 0
            AND (locked_at IS NULL OR locked_at < (NOW() - INTERVAL @stale MINUTE))
            ORDER BY id
            LIMIT {batchSize};",
        new { token = _token.Value, stale = _cfg.LockStaleMinutes }, tx);

        if (affected == 0)
        {
            await tx.CommitAsync(ct);
            return Array.Empty<Document>();
        }

        var rows = (await con.QueryAsync<Document>(
            @"SELECT id AS Id, cliente AS Cliente, concepto AS Concepto, nombre AS Nombre, url AS Url
            FROM documentos
            WHERE locked_by = @token;",
        new { token = _token.Value }, tx)).ToList();

        await tx.CommitAsync(ct);
        return rows;
    }

    public async Task MarkSuccessAsync(ulong id, CancellationToken ct)
    {
        using var con = new MySqlConnection(_cs);
        await con.ExecuteAsync(
            @"UPDATE documentos
            SET estado=1, updated_at=NOW(), locked_at=NULL, locked_by=NULL, last_error=NULL
            WHERE id=@id;",
        new { id });
    }

    public async Task MarkFailureAsync(ulong id, string? error, CancellationToken ct)
    {
        using var con = new MySqlConnection(_cs);
        var err = (error ?? "");
        if (err.Length > 900) err = err[..900];

        await con.ExecuteAsync(
            @"UPDATE documentos
            SET intentos=COALESCE(intentos,0)+1,
                last_error=@err,
                updated_at=NOW(),
                locked_at=NULL,
                locked_by=NULL
            WHERE id=@id;",
        new { id, err });
    }
}

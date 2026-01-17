namespace DescargaPdfWorker.Common.Models;

public sealed record Document(ulong Id, string Cliente, string Concepto, string Nombre, string Url);

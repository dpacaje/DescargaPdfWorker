using System.Text;

namespace DescargaPdfWorker.Common.Abstractions;

internal class NameSanitizer
{
    public static string MakeSafe(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var sb = new StringBuilder(name.Length);
        foreach (var ch in name)
        {
            sb.Append(invalid.Contains(ch) ? '_' : ch);
        }
        return sb.ToString();
    }
}

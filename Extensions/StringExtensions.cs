namespace VsCodeInstallerHelper.Extensions;
internal static class StringExtensions
{
    internal static bool HasContent(this string? source, out string content)
    {

        if (string.IsNullOrWhiteSpace(source))
        {
            content = string.Empty;
            return false;
        }

        content = source;
        return true;
    }
}

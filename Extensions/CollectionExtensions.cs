namespace VsCodeInstallerHelper.Extensions;
internal static class CollectionExtensions
{
    internal static bool HasContent<T>(this ICollection<T>? source, out ICollection<T> content)
    {
        if (source is null)
        {
            content = [];
            return false;
        }
        content = source;

        return content.Count > 0;
    }

    internal static bool HasContent<T>(this IReadOnlyCollection<T>? source, out IReadOnlyCollection<T> content)
    {
        if (source is null)
        {
            content = [];
            return false;
        }
        content = source;

        return content.Count > 0;
    }

    internal static bool IsEmpty<T>(this ICollection<T>? source) => !(source is not null && source.Count > 0);
    internal static bool IsEmpty<T>(this IReadOnlyCollection<T>? source) => !(source is not null && source.Count > 0);

}

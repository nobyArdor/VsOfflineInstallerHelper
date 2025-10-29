namespace VsCodeInstallerHelper.Extensions;
internal static class BoolExtensions
{
    internal static bool? Or(this bool? x, bool? y) => (x, y) switch
    {
        (null, null) => null,
        (not null, null) => x,
        (null, not null) => y,
        (not null, not null) => x.Value || y.Value
    };
}

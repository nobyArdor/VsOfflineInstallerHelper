using VYaml.Annotations;

namespace VsCodeInstallerHelper.ConfigModels;

[YamlObject(NamingConvention.UpperCamelCase)]
public partial record TopConfig(
    ConfigureConfig? Configure,
    string? Executing,
    IReadOnlyList<string>? ExecuteParams
);


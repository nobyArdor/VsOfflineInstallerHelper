using VYaml.Annotations;

namespace VsCodeInstallerHelper.ConfigModels;

[YamlObject(NamingConvention.UpperCamelCase)]
public partial record LoadFileConfig(
    ConfigureConfig? Configure,
    string? Executing,
    IReadOnlyList<string>? ExecuteParams,
    IReadOnlyList<string>? Include) : TopConfig(Configure, Executing, ExecuteParams);


using VYaml.Annotations;

namespace VsCodeInstallerHelper.ConfigModels;

[YamlObject(NamingConvention.UpperCamelCase)]
public partial record ConfigureConfig(
    bool? ResolveFullPath,
    bool? CheckFileExists);

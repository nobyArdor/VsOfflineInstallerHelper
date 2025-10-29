using Utf8Json;
using VsCodeInstallerHelper.ConfigModels;
using VsCodeInstallerHelper.Extensions;
using VYaml.Serialization;

namespace VsCodeInstallerHelper;
internal static class ConfigLoading
{
    internal static async Task<LoadFileConfig?> LoadFileConfig(string configFile)
    {
        if (!File.Exists(configFile))
        {
            Error($"Config file '{configFile}' does not exist.");
            return null;
        }

        if (!Path.HasExtension(configFile))
            return await LoadAny(configFile);

        var extension = Path.GetExtension(configFile);
        return extension switch
        {
            ".yaml" or ".yml" => await LoadYaml(configFile),
            ".json" => await LoadJson(configFile),
            _ => NullError(configFile)
        };
    }


    internal static LoadFileConfig? NullError(string fileName)
    {
        Error($"Config file '{fileName}' has not supported extensions.");
        return null;
    }

    internal static async Task<LoadFileConfig?> LoadYaml(string filePath)
    {

        try
        {
            var fileStream = File.OpenRead(filePath);
            await using var stream = fileStream.ConfigureAwait(false);
            var config = await YamlSerializer.DeserializeAsync<LoadFileConfig>(fileStream);
            return config;
        }
        catch (Exception ex)
        {
            Error($"Failed to load configuration from '{filePath}': {ex.Message}");
            return null;
        }
    }

    static async Task<LoadFileConfig?> LoadJson(string filePath)
    {

        try
        {
            var fileStream = File.OpenRead(filePath);
            await using var stream = fileStream.ConfigureAwait(false);
            var config = await JsonSerializer.DeserializeAsync<LoadFileConfig?>(fileStream);
            return config;
        }
        catch (Exception ex)
        {
            Error($"Failed to load configuration from '{filePath}': {ex.Message}");
            return null;
        }
    }

    static async Task<LoadFileConfig?> LoadAny(string filePath)
    {

        try
        {
            var config = await LoadYaml(filePath);
            return config;
        }
        catch (Exception ex)
        {
            try
            {
                var config = await LoadJson(filePath);
                return config;
            }
            catch (Exception ex2)
            {
                Error($"Failed to load configuration from '{filePath}': {ex.Message} -- {ex2.Message}");
                return null;
            }
        }
    }

    internal static async Task LoadConfigs(IEnumerable<string> configPaths, List<LoadFileConfig> loadedConfigs)
    {
        while (true)
        {
            var nextParseConfigPaths = new List<string>();
            foreach (var configFilePath in configPaths)
            {
                var fileConfig = await ConfigLoading.LoadFileConfig(configFilePath);

                if (fileConfig is null)
                {
                    Error($"Config file '{configFilePath}' has parsing error");
                    return;
                }

                loadedConfigs.Add(fileConfig);
                if (!fileConfig.Include.HasContent(out var include))
                    continue;

                var workDir = Path.IsPathFullyQualified(configFilePath) ? Path.GetDirectoryName(configFilePath) : Directory.GetCurrentDirectory();
                include = include.Select(configPath =>
                        FileLikeArgsProcessing.UpdateFileSystemPath(configPath, workDir, true, true))
                    .ToArray();

                nextParseConfigPaths.AddRange(include);
            }

            if (nextParseConfigPaths.Count > 0)
            {
                configPaths = nextParseConfigPaths;
                continue;
            }

            break;
        }
    }
    
}

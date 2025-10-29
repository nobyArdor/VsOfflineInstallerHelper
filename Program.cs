using HostApi;
using VsCodeInstallerHelper;
using VsCodeInstallerHelper.ConfigModels;


// Build a dotnet solution or project
switch (Args.Count)
{
    case 0:
        Error("No arguments provided. Please specify a config file in Yaml or Json format.");
        return 1;
    case > 1:
        Error("To much arguments provided. Please specify a config file in Yaml or Json format.");
        return 1;
}

var argConfigFile = Args [0];
ArgumentException.ThrowIfNullOrWhiteSpace(argConfigFile);
var configFilePath = argConfigFile;
var loadedConfigs = new List<LoadFileConfig>();


await ConfigLoading.LoadConfigs([configFilePath], loadedConfigs);

var mergedConfig = ConfigMerging.Merge(loadedConfigs);
if (mergedConfig is null)
{
    Error("Merged config is null. Please check your config files.");
    return 1;
}

if (mergedConfig.Executing is null)
{
    Error("No 'Executing' field found in the merged config. Please specify the executable to run.");
    return 1;
}
var workingDirectory = Path.IsPathFullyQualified(argConfigFile) ? Path.GetDirectoryName(argConfigFile) : Directory.GetCurrentDirectory();
if (workingDirectory is null)
{
    Error("Failed to determine the working directory.");
    return 1;
}
var resolveFullPath = mergedConfig.Configure?.ResolveFullPath ?? false;
var checkFileExists = mergedConfig.Configure?.CheckFileExists ?? false;
var executing = FileLikeArgsProcessing.UpdateFileSystemPath(mergedConfig.Executing, workingDirectory, true, false);
var executingParams = FileLikeArgsProcessing.UpdateFileArgs(mergedConfig.ExecuteParams, workingDirectory,
    resolveFullPath, checkFileExists).ToArray();
var commandLine = new CommandLine(executing)
    .WithWorkingDirectory(workingDirectory)
    .WithArgs(executingParams)
    .WithShortName(mergedConfig.Executing);
var result = await commandLine.RunAsync();
_ = result.EnsureSuccess();

return 0;
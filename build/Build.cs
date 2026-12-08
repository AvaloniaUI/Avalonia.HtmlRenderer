using System;
using System.Linq;
using Nuke.Common;
using Nuke.Common.IO;
using Nuke.Common.Tooling;
using Nuke.Common.Tools.DotNet;
using NukeExtensions;
using Serilog;
using static Nuke.Common.Tools.DotNet.DotNetTasks;

class Build : NukeBuild
{
    const string PackageId = "Avalonia.HtmlRenderer";

    // Upstream commit that external/HtmlRenderer was forked from.
    const string HtmlRendererCommit = "a004aefeb87b5226aece75c49e84040dbaf9f3e0";

    public static int Main() => IsLocalBuild ?
        Execute<Build>(x => x.CopyPackagesToNuGetCache) :
        Execute<Build>(x => x.CreateNugetPackages);

    [NuGetPackage("CycloneDX", "CycloneDX.dll", Framework = "net10.0")] readonly Tool CycloneDx = null!;

    [Parameter("Configuration to build - Default is 'Release'")]
    readonly Configuration Configuration = Configuration.Release;
    [Parameter]
    readonly AbsolutePath Output = RootDirectory / "artifacts" / "packages";

    // The library and the desktop demo. The other demo heads need workloads that CI doesn't install.
    readonly AbsolutePath SolutionFile = RootDirectory / "Avalonia.HtmlRenderer.ci.slnf";

    Target OutputParameters => _ => _
        .Executes(() =>
        {
            Log.Information("Configuration: {Configuration}", Configuration);
            Log.Information("Output: {AbsolutePath}", Output);
            Log.Information("Version: {GetVersion}", GetVersion());
        });

    Target Compile => _ => _
        .DependsOn(OutputParameters)
        .Executes(() => DotNetBuild(c => c
            .SetProjectFile(SolutionFile)
            .SetVersion(GetVersion())
            .SetConfiguration(Configuration)
        ));

    Target CreateNugetPackages => _ => _
        .DependsOn(OutputParameters)
        .DependsOn(Compile)
        .Executes(() =>
        {
            // CopyPackagesToNuGetCache globs this directory, so drop stale versions.
            Output.CreateOrCleanDirectory();
            // Packs only the projects that import PackEnable.targets.
            DotNetPack(c => c
                .SetProject(SolutionFile)
                .SetNoBuild(true)
                .SetNoRestore(true)
                .SetContinuousIntegrationBuild(true)
                .AddProperty("PackageVersion", GetVersion())
                .SetConfiguration(Configuration)
                .SetOutputDirectory(Output)
            );
        });

    // Runs whenever packages are produced (TriggeredBy), so the default CI target
    // 'CreateNugetPackages' generates and embeds the SBOM without workflow changes.
    Target CreateSbom => _ => _
        .DependsOn(CreateNugetPackages)
        .TriggeredBy(CreateNugetPackages)
        .Executes(() =>
        {
            var sbomRoot = RootDirectory / "artifacts" / "sbom";
            sbomRoot.CreateOrCleanDirectory();

            var version = GetVersion();
            SbomGenerator.GenerateForPackage(
                CycloneDx,
                RootDirectory,
                Output / $"{PackageId}.{version}.nupkg",
                sbomRoot,
                version,
                PackageId,
                [PackageId],
                vendoredComponents:
                [
                    new SbomVendoredComponent(
                        Name: "HTML-Renderer",
                        Version: HtmlRendererCommit,
                        Purl: $"pkg:github/arthurhub/html-renderer@{HtmlRendererCommit}",
                        LicenseExpression: "BSD-3-Clause",
                        RepositoryUrl: "https://github.com/ArthurHub/HTML-Renderer",
                        Notes: "Core and Adapters source code, modified and compiled into Avalonia.HtmlRenderer.dll.")
                ]);
        });

    Target CopyPackagesToNuGetCache => _ => _
        .DependsOn(CreateNugetPackages)
        // CreateSbom embeds the SBOM into the .nupkg, so copy to the cache only afterwards.
        .After(CreateSbom)
        .Executes(() => NugetCache.InstallLibraryToNuGetCache(
            Output.GlobFiles("*.nupkg"),
            RootDirectory,
            GetVersion()));

    string GetVersion() => VersionResolver
        .GetGitHubVersion(
            baseVersionNumber: new Version(12, 0, 999),
            isPackingToLocalCache: RunningTargets.Concat(ScheduledTargets)
                .Any(t => t.Name == nameof(CopyPackagesToNuGetCache)))
        .ToString();
}

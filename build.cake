// Load the recipe
#load nuget:?package=NUnit.Cake.Recipe&version=2.0.0-beta.6
// Comment out above line and uncomment below for local tests of recipe changes
//#load ../NUnit.Cake.Recipe/recipe/*.cake

BuildSettings.Initialize
(
    context: Context,
    title: "Net90PluggableAgent",
    solutionFile: "net90-pluggable-agent.slnx",
    unitTests: "**/*.tests.exe",
    githubOwner: "NUnit",
    githubRepository: "net90-pluggable-agent",
    exemptFiles: new[] { "ProcessUtils.cs" }
);

var PackageTests = new PackageTest[] {
    new PackageTest(1, "Net90PackageTest")
    {
        Description = "Run mock-assembly.dll targeting .NET 9.0",
        Arguments = "testdata/net9.0/mock-assembly.dll",
        ExpectedResult = new ExpectedResult("Failed")
        {
            Total = 35, Passed = 21, Failed = 5, Warnings = 1, Inconclusive = 1, Skipped = 7,
            Assemblies = new ExpectedAssemblyResult[] { new ExpectedAssemblyResult("mock-assembly.dll") }
        }
    },
    new PackageTest(1, "Net80PackageTest")
    {
        Description = "Run mock-assembly.dll targeting .NET 8.0",
        Arguments = "testdata/net8.0/mock-assembly.dll",
        ExpectedResult = new ExpectedResult("Failed")
        {
            Total = 35, Passed = 21, Failed = 5, Warnings = 1, Inconclusive = 1, Skipped = 7,
            Assemblies = new ExpectedAssemblyResult[] { new ExpectedAssemblyResult("mock-assembly.dll") }
        }
    },
    new PackageTest(1, "Net70PackageTest")
    {
        Description = "Run mock-assembly.dll targeting .NET 7.0",
        Arguments = "testdata/net7.0/mock-assembly.dll",
        ExpectedResult = new ExpectedResult("Failed")
        {
            Total = 35, Passed = 21, Failed = 5, Warnings = 1, Inconclusive = 1, Skipped = 7,
            Assemblies = new ExpectedAssemblyResult[] { new ExpectedAssemblyResult("mock-assembly.dll") }
        }
    },
    new PackageTest(1, "Net60PackageTest")
    {
        Description = "Run mock-assembly.dll targeting .NET 6.0",
        Arguments = "testdata/net6.0/mock-assembly.dll",
        ExpectedResult = new ExpectedResult("Failed")
        {
            Total = 35, Passed = 21, Failed = 5, Warnings = 1, Inconclusive = 1, Skipped = 7,
            Assemblies = new ExpectedAssemblyResult[] { new ExpectedAssemblyResult("mock-assembly.dll") }
        }
    },
    new PackageTest(1, "AspNetCore90Test")
    {
        Description = "Run test using AspNetCore targeting .NET 9.0",
        Arguments = "testdata/net9.0/aspnetcore-test.dll",
        ExpectedResult = new ExpectedResult("Passed")
        {
            Total = 2, Passed = 2, Failed = 0, Warnings = 0, Inconclusive = 0, Skipped = 0,
            Assemblies = new ExpectedAssemblyResult[] { new ExpectedAssemblyResult("aspnetcore-test.dll") }
        }
    },
    new PackageTest(1, "AspNetCore80Test")
    {
        Description = "Run test using AspNetCore targeting .NET 8.0",
        Arguments = "testdata/net8.0/aspnetcore-test.dll",
        ExpectedResult = new ExpectedResult("Passed")
        {
            Total = 2, Passed = 2, Failed = 0, Warnings = 0, Inconclusive = 0, Skipped = 0,
            Assemblies = new ExpectedAssemblyResult[] { new ExpectedAssemblyResult("aspnetcore-test.dll") }
        }
    },
    new PackageTest(1, "AspNetCore60Test")
    {
        Description = "Run test using AspNetCore targeting .NET 6.0",
        Arguments = "testdata/net6.0/aspnetcore-test.dll",
        ExpectedResult = new ExpectedResult("Passed")
        {
            Total = 2, Passed = 2, Failed = 0, Warnings = 0, Inconclusive = 0, Skipped = 0,
            Assemblies = new ExpectedAssemblyResult[] { new ExpectedAssemblyResult("aspnetcore-test.dll") }
        }
    },
    new PackageTest(1, "Net90WindowsFormsTest")
    {
        Description = "Run test using windows forms under .NET 9.0",
        Arguments = "testdata/net9.0-windows/windows-test.dll",
        ExpectedResult = new ExpectedResult("Passed")
        {
            Total = 2, Passed = 2, Failed = 0, Warnings = 0, Inconclusive = 0, Skipped = 0,
            Assemblies = new ExpectedAssemblyResult[] { new ExpectedAssemblyResult("windows-test.dll") }
        }
    },
    new PackageTest(1, "Net80WindowsFormsTest")
    {
        Description = "Run test using windows forms under .NET 8.0",
        Arguments = "testdata/net8.0-windows/windows-test.dll",
        ExpectedResult = new ExpectedResult("Passed")
        {
            Total = 2, Passed = 2, Failed = 0, Warnings = 0, Inconclusive = 0, Skipped = 0,
            Assemblies = new ExpectedAssemblyResult[] { new ExpectedAssemblyResult("windows-test.dll") }
        }
    },
    new PackageTest(1, "Net60WindowsFormsTest")
    {
        Description = "Run test using windows forms under .NET 6.0",
        Arguments = "testdata/net6.0-windows/windows-test.dll",
        ExpectedResult = new ExpectedResult("Passed")
        {
            Total = 2, Passed = 2, Failed = 0, Warnings = 0, Inconclusive = 0, Skipped = 0,
            Assemblies = new ExpectedAssemblyResult[] { new ExpectedAssemblyResult("windows-test.dll") }
        }
    }
};

BuildSettings.Packages.Add(new NuGetPackage(
    id: "NUnit.Extension.Net90PluggableAgent",
    source: BuildSettings.NuGetDirectory + "Net90PluggableAgent.nuspec",
    checks: new PackageCheck[]
    {
        HasFiles("LICENSE.txt", "README.md", "nunit_256.png"),
        HasDirectory("tools/agent").WithFiles(
            "nunit-agent-net90.dll", "nunit.engine.api.dll", "nunit.common.dll",
            "nunit.extensibility.api.dll", "nunit.extensibility.dll", "nunit.agent.core.dll",
            "TestCentric.Metadata.dll", "Microsoft.Extensions.DependencyModel.dll"),
        HasDirectory("tools/net462").WithFiles(
            "nunit-agent-launcher-net90.dll", "nunit.engine.api.dll"),
        HasDirectory("tools/net10.0").WithFiles(
            "nunit-agent-launcher-net90.dll", "nunit.engine.api.dll")
    },
    testRunner: new AgentRunner(
        BuildSettings.NuGetTestDirectory + "NUnit.Extension.Net90PluggableAgent." + BuildSettings.PackageVersion + "/tools/agent/nunit-agent-net90.dll"),
    tests: PackageTests
    ));

// The Chocolatey package is built, tested and pushed to MyGet in every run except
// tagged releases. It stays out of releases until the Chocolatey key can publish
// to the community feed (nunit/nunit-console#1958): Release.yml doesn't pass
// CHOCO_API_KEY, and CheckRelease would stop a release that included it.
// IsPublishToChocolateyEnabled is true only for tagged releases on main. Remove
// this condition, and add CHOCO_API_KEY to Release.yml, to publish it.
var ChocolateyAgentPackage = new ChocolateyPackage(
    "nunit-extension-net90-pluggable-agent",
    source: BuildSettings.ChocolateyDirectory + "net90-pluggable-agent.nuspec",
    checks: new PackageCheck[]
    {
        HasDirectory("tools").WithFiles(
            "LICENSE.txt", "README.md", "nunit_256.png", "VERIFICATION.txt"),
        HasDirectory("tools/agent").WithFiles(
            "nunit-agent-net90.dll", "nunit.engine.api.dll", "nunit.common.dll",
            "nunit.extensibility.api.dll", "nunit.extensibility.dll", "nunit.agent.core.dll",
            "TestCentric.Metadata.dll", "Microsoft.Extensions.DependencyModel.dll"),
        HasDirectory("tools/net462").WithFiles(
            "nunit-agent-launcher-net90.dll", "nunit.engine.api.dll"),
        HasDirectory("tools/net10.0").WithFiles(
            "nunit-agent-launcher-net90.dll", "nunit.engine.api.dll")
    },
    testRunner: new AgentRunner(
        BuildSettings.ChocolateyTestDirectory + "nunit-extension-net90-pluggable-agent." + BuildSettings.PackageVersion + "/tools/agent/nunit-agent-net90.dll"),
    tests: PackageTests);

if (!BuildSettings.IsPublishToChocolateyEnabled)
    BuildSettings.Packages.Add(ChocolateyAgentPackage);

//////////////////////////////////////////////////////////////////////
// EXECUTION
//////////////////////////////////////////////////////////////////////

Build.Run();

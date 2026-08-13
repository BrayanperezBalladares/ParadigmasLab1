using System.Xml.Linq;
using Xunit;
namespace LibraryService.Architecture.Tests;

public class ArchitectureTests
{
    private static readonly string Root = FindRoot();
    [Theory]
    [InlineData("LibraryService.Api")]
    [InlineData("LibraryService.BusinessLogic")]
    [InlineData("LibraryService.DataAccess")]
    [InlineData("LibraryService.Entities")]
    public void Layer_projects_target_net8(string project)
    {
        var path = ProjectPath(project); Assert.True(File.Exists(path), $"Missing {path}");
        Assert.Equal("net8.0", XDocument.Load(path).Descendants("TargetFramework").Single().Value);
    }
    [Fact]
    public void Project_references_are_acyclic_and_planned()
    {
        AssertReferences("LibraryService.Entities");
        AssertReferences("LibraryService.BusinessLogic", "LibraryService.Entities");
        AssertReferences("LibraryService.DataAccess", "LibraryService.BusinessLogic", "LibraryService.Entities");
        AssertReferences("LibraryService.Api", "LibraryService.BusinessLogic", "LibraryService.DataAccess", "LibraryService.Entities");
    }
    [Fact]
    public void Inner_projects_have_no_framework_or_ef_packages()
    {
        var entities = File.ReadAllText(ProjectPath("LibraryService.Entities")); var business = File.ReadAllText(ProjectPath("LibraryService.BusinessLogic"));
        Assert.DoesNotContain("Microsoft.AspNetCore", entities); Assert.DoesNotContain("EntityFrameworkCore", entities);
        Assert.DoesNotContain("Microsoft.AspNetCore", business); Assert.DoesNotContain("EntityFrameworkCore", business);
    }
    private static void AssertReferences(string project, params string[] expected)
    { var actual = XDocument.Load(ProjectPath(project)).Descendants("ProjectReference").Select(x => Path.GetFileNameWithoutExtension((string?)x.Attribute("Include"))).OrderBy(x => x).ToArray(); Assert.Equal(expected.OrderBy(x => x), actual); }
    private static string ProjectPath(string p) => Path.Combine(Root, p, $"{p}.csproj");
    private static string FindRoot() { var d = new DirectoryInfo(AppContext.BaseDirectory); while (d is not null && !File.Exists(Path.Combine(d.FullName, "HackerRank1.sln"))) d = d.Parent; return d?.FullName ?? throw new InvalidOperationException(); }
}
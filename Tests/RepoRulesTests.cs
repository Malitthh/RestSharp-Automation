using System.Text.RegularExpressions;
using RestSharpAutomation.Support;
using Xunit.Sdk;

namespace RestSharpAutomation.Tests;

/// <summary>The repo checks itself: code style, and that every test serves a risk in the strategy.</summary>
[Trait("Category", "Rules")]
public sealed partial class RepoRulesTests
{
    private static readonly string Root = FindRoot();

    [Fact]
    public void Source_files_follow_the_writing_rules()
    {
        var problems = Directory.EnumerateFiles(Root, "*.cs", SearchOption.AllDirectories)
            .Select(path => Path.GetRelativePath(Root, path))
            .Where(path => !BuildOutput().IsMatch(path))
            .SelectMany(path => CodeRules.Check(path, File.ReadAllLines(Path.Combine(Root, path))));

        Assert.Empty(problems);
    }

    [Theory]
    [InlineData("// one\n// two\n// three\nvar x = 1;", "comment of 3 lines")]
    [InlineData("// TODO later\nvar x = 1;", "leftover")]
    [InlineData("// var x = 1;\nvar y = 2;", "leftover")]
    [InlineData("// a\n// b\n// c\n// d\n// e\n// f\nclass A;", "comment of 6 lines")]
    public void Writing_rules_catch_bad_code(string code, string expected) =>
        Assert.Contains(expected, Assert.Single(CodeRules.Check("Sample.cs", code.Split('\n'))));

    [Fact]
    public async Task Known_issue_turns_red_when_the_fault_is_gone()
    {
        var error = await Assert.ThrowsAnyAsync<XunitException>(
            () => KnownIssue.ExpectFailureAsync("BOOK-0", () => Task.CompletedTask));

        Assert.Contains("BOOK-0 looks fixed", error.Message);
    }

    [Fact]
    public void Every_risk_has_a_test_and_every_test_has_a_risk()
    {
        var strategy = File.ReadAllText(Path.Combine(Root, "docs", "TEST-STRATEGY.md"));
        var risks = RiskRow().Matches(strategy).Select(row => row.Groups[1].Value);
        var tests = typeof(RepoRulesTests).Assembly.GetTypes()
            .Where(type => type != typeof(RepoRulesTests))
            .SelectMany(type => type.GetMethods())
            .Where(method => method.IsDefined(typeof(FactAttribute), true))
            .ToList();

        Assert.All(tests, test => Assert.NotEmpty(RisksOf(test)));
        Assert.Equal(risks.Order(), tests.SelectMany(RisksOf).Distinct().Order());
    }

    private static IEnumerable<string> RisksOf(System.Reflection.MethodInfo test) =>
        test.GetCustomAttributesData().Concat(test.DeclaringType!.GetCustomAttributesData())
            .Where(data => data.AttributeType == typeof(TraitAttribute))
            .Where(data => (string?)data.ConstructorArguments[0].Value == "Risk")
            .Select(data => (string)data.ConstructorArguments[1].Value!);

    private static string FindRoot()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && folder.GetFiles("*.csproj").Length == 0)
            folder = folder.Parent;
        return folder?.FullName ?? throw new DirectoryNotFoundException("No .csproj above " + AppContext.BaseDirectory);
    }

    [GeneratedRegex(@"^(bin|obj)[\\/]")]
    private static partial Regex BuildOutput();

    [GeneratedRegex(@"^\| (R\d+) \|", RegexOptions.Multiline)]
    private static partial Regex RiskRow();
}

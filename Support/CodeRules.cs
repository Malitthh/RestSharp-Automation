using System.Text.RegularExpressions;

namespace RestSharpAutomation.Support;

/// <summary>
/// The writing rules of this repo, as code. A comment has at most 2 lines, or 5 above a type.
/// Every line has at most 120 characters. No TODOs and no switched-off code.
/// </summary>
public static partial class CodeRules
{
    private const int MaxLineLength = 120;
    private const int MaxCommentLines = 2;
    private const int MaxTypeCommentLines = 5;

    public static IEnumerable<string> Check(string file, string[] lines)
    {
        var comment = new List<string>();
        for (var i = 0; i <= lines.Length; i++)
        {
            var line = i < lines.Length ? lines[i].Trim() : "";
            if (i < lines.Length && lines[i].Length > MaxLineLength)
                yield return $"{file}:{i + 1} has {lines[i].Length} characters, the limit is {MaxLineLength}";

            if (line.StartsWith("//"))
            {
                comment.Add(XmlTag().Replace(line.TrimStart('/'), "").Trim());
                continue;
            }

            var text = comment.Where(words => words != "").ToList();
            var limit = TypeDeclaration().IsMatch(line) ? MaxTypeCommentLines : MaxCommentLines;
            if (text.Count > limit)
                yield return $"{file}:{i} has a comment of {text.Count} lines, the limit is {limit}";
            foreach (var words in text.Where(words => Forbidden().IsMatch(words)))
                yield return $"{file}:{i} has a leftover: {words}";
            comment.Clear();
        }
    }

    [GeneratedRegex("</?(summary|remarks)>")]
    private static partial Regex XmlTag();

    [GeneratedRegex(@"\b(class|record|interface|enum|struct)\b")]
    private static partial Regex TypeDeclaration();

    [GeneratedRegex(@"\b(TODO|FIXME|HACK)\b|[;{}]$")]
    private static partial Regex Forbidden();
}

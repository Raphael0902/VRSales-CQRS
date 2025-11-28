using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LibGit2Sharp;
using MessagePack;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Xml.Linq;

public class Program
{
    public static void Main(string[] args)
    {
        var startPath = Directory.GetCurrentDirectory();
        var repoPath = FindRepoRoot(startPath);
        if (repoPath == null)
        {
            Console.Error.WriteLine($"Could not find .git directory starting from {startPath}");
            Environment.Exit(1);
        }

        var outputDir = Path.Combine(repoPath, ".web-book");
        var gitRef = args.Length > 0 ? args[0] : "HEAD";
        if (gitRef != "HEAD")
        {
            outputDir = Path.Combine(outputDir, "public/versions", gitRef);
        }
        else
        {
            outputDir = Path.Combine(outputDir, "public");
        }

        Directory.CreateDirectory(outputDir);

        Console.WriteLine($"Repository path: {repoPath}");
        Console.WriteLine($"Output directory: {outputDir}");

        using (var repo = new Repository(repoPath))
        {
            var currentBranch = repo.Head;
            try
            {
                if (gitRef != "HEAD")
                {
                    Commands.Checkout(repo, gitRef);
                }

                if (gitRef == "HEAD")
                {
                    var gitInfo = GetGitInfo(repo);
                    var gitInfoPack = MessagePackSerializer.Serialize(gitInfo);
                    File.WriteAllBytes(Path.Combine(outputDir, "git-versions.mpack"), gitInfoPack);
                }

                var srcPath = Path.Combine(repoPath, "src");
                var codeIndex = AnalyzeSourceCode(srcPath, repoPath);
                var codeIndexPack = MessagePackSerializer.Serialize(codeIndex);
                File.WriteAllBytes(Path.Combine(outputDir, "code-index.mpack"), codeIndexPack);
                Console.WriteLine($"Found {codeIndex.Count} methods for ref {gitRef}.");
            }
            finally
            {
                Commands.Checkout(repo, currentBranch);
            }
        }
    }

    private static string? FindRepoRoot(string startPath)
    {
        var currentPath = startPath;
        while (currentPath != null)
        {
            if (Directory.Exists(Path.Combine(currentPath, ".git")))
            {
                return currentPath;
            }
            currentPath = Directory.GetParent(currentPath)?.FullName;
        }
        return null;
    }

    private static GitInfo GetGitInfo(Repository repo)
    {
        var tags = repo.Tags.Select(t => t.FriendlyName).ToList();
        var commits = repo.Commits.QueryBy(new CommitFilter { SortBy = CommitSortStrategies.Topological | CommitSortStrategies.Time })
            .Take(100)
            .Select(c => new { c.Sha, Message = c.MessageShort })
            .ToList();

        return new GitInfo { Tags = tags, Commits = commits.Select(c => new CommitInfo { Sha = c.Sha, Message = c.Message }).ToList() };
    }

    private static List<MethodInfo> AnalyzeSourceCode(string srcPath, string repoPath)
    {
        var methods = new List<MethodInfo>();
        var csFiles = Directory.GetFiles(srcPath, "*.cs", SearchOption.AllDirectories);
        Console.WriteLine($"Found {csFiles.Length} C# files to analyze.");

        foreach (var file in csFiles)
        {
            var content = File.ReadAllText(file);
            var tree = CSharpSyntaxTree.ParseText(content);
            var root = tree.GetCompilationUnitRoot();

            var methodDeclarations = root.DescendantNodes().OfType<MethodDeclarationSyntax>();
            foreach (var method in methodDeclarations)
            {
                var summary = GetSummaryFromXml(method.GetLeadingTrivia());
                methods.Add(new MethodInfo
                {
                    Name = method.Identifier.ValueText,
                    Summary = summary,
                    FilePath = Path.GetRelativePath(repoPath, file),
                    LineNumber = method.GetLocation().GetLineSpan().StartLinePosition.Line + 1
                });
            }
        }
        return methods;
    }

    private static string GetSummaryFromXml(SyntaxTriviaList triviaList)
    {
        var xmlTrivia = triviaList.FirstOrDefault(t => t.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) || t.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia));
        if (xmlTrivia.ToFullString() == "") return "";

        try
        {
            var xmlString = string.Join("\n", xmlTrivia.ToFullString().Split('\n').Select(s => s.Trim().Replace("///", "")));
            var xml = XDocument.Parse("<root>" + xmlString + "</root>");
            return xml.Descendants("summary").FirstOrDefault()?.Value.Trim() ?? "";
        }
        catch
        {
            return "";
        }
    }
}

[MessagePackObject]
public class GitInfo
{
    [Key(0)]
    public List<string> Tags { get; set; } = new();
    [Key(1)]
    public List<CommitInfo> Commits { get; set; } = new();
}

[MessagePackObject]
public class CommitInfo
{
    [Key(0)]
    public string Sha { get; set; } = "";
    [Key(1)]
    public string Message { get; set; } = "";
}

[MessagePackObject]
public class MethodInfo
{
    [Key(0)]
    public string Name { get; set; } = "";
    [Key(1)]
    public string Summary { get; set; } = "";
    [Key(2)]
    public string FilePath { get; set; } = "";
    [Key(3)]
    public int LineNumber { get; set; }
}

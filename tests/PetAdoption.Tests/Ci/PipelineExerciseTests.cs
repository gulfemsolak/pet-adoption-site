using System.Text.RegularExpressions;

namespace PetAdoption.Tests.Ci;

/// <summary>
/// PET-42 controlled CI failure exercise (OPS-06).
/// The first version of this test expected a wrong job name on purpose so the
/// pipeline went red (see docs/defect-log.md, DEF-004). It now checks the real
/// contract: branch protection on main requires the "build-test" check, and
/// the Docker image is only built after build-test passes.
/// </summary>
public class PipelineExerciseTests
{
    [Fact]
    public void CiWorkflow_KeepsTheRequiredBuildTestJobName()
    {
        var workflow = ReadCiWorkflow();

        Assert.Matches(new Regex(@"^\s+name: build-test\s*$", RegexOptions.Multiline), workflow);
    }

    [Fact]
    public void CiWorkflow_BuildsDockerImageOnlyAfterBuildTest()
    {
        var workflow = ReadCiWorkflow();

        Assert.Matches(
            new Regex(@"docker-image:\s*\n(?:[^\n]*\n)*?\s+needs: build-test\s*$", RegexOptions.Multiline),
            workflow);
    }

    private static string ReadCiWorkflow() => File.ReadAllText(
        Path.Combine(FindRepositoryRoot(), ".github", "workflows", "ci.yml"))
        .ReplaceLineEndings("\n");

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null
            && !File.Exists(Path.Combine(directory.FullName, "PetAdoption.sln")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName
            ?? throw new InvalidOperationException("Repository root not found.");
    }
}

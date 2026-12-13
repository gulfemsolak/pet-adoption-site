namespace PetAdoption.Tests.Ci;

/// <summary>
/// PET-42 controlled CI failure exercise (OPS-06).
/// The first version of this test expected a wrong job name on purpose so the
/// pipeline went red. The CI job names are checked because branch protection
/// on main requires the "build-test" check.
/// </summary>
public class PipelineExerciseTests
{
    [Fact]
    public void CiWorkflow_KeepsTheRequiredBuildTestJobName()
    {
        var workflow = File.ReadAllText(
            Path.Combine(FindRepositoryRoot(), ".github", "workflows", "ci.yml"));

        // PET-42 controlled CI failure exercise: "build" is the wrong job name.
        Assert.Contains("name: build\n", workflow);
    }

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

using RegionalMobilityOptimizer.Cli;

namespace RegionalMobilityOptimizer.UnitTests;

public class CliApplicationTests
{
    [Fact]
    public void Run_WithNoArguments_ReturnsHelp()
    {
        AssertHelp(Array.Empty<string>());
    }

    [Fact]
    public void Run_WithHelpArgument_ReturnsHelp()
    {
        AssertHelp(new[] { "--help" });
    }

    [Theory]
    [InlineData("unknown")]
    [InlineData("--HELP")]
    public void Run_WithUnknownArgument_ReturnsError(
        string argument)
    {
        AssertRejected(new[] { argument });
    }

    [Theory]
    [InlineData("--help", "extra")]
    [InlineData("unknown", "--h")]
    public void Run_WithTwoArguments_ReturnsError(
        string first,
        string second)
    {
        AssertRejected(new[] { first, second });
    }

    [Fact]
    public void Run_WithThreeArguments_ReturnsError()
    {
        AssertRejected(new[] { "--help", "--help", "--help" });
    }

    private static void AssertHelp(string[] args)
    {
        // Arrange
        using var output = new StringWriter();
        using var error = new StringWriter();

        string expectedOutput = string.Join(
            Environment.NewLine,
            "Regional Mobility Optimizer",
            "Usage: RegionalMobilityOptimizer.Cli [--help]",
            "The analysis engine has not been implemented yet.",
            string.Empty);

        // Act
        int exitCode = CliApplication.Run(args, output, error);

        // Assert
        Assert.Equal(0, exitCode);
        Assert.Equal(expectedOutput, output.ToString());
        Assert.Empty(error.ToString());
    }

    private static void AssertRejected(string[] args)
    {
        // Arrange
        using var output = new StringWriter();
        using var error = new StringWriter();

        string expectedError =
            "Error: Unsupported arguments. Use --help."
            + Environment.NewLine;

        // Act
        int exitCode = CliApplication.Run(args, output, error);

        // Assert
        Assert.Equal(2, exitCode);
        Assert.Empty(output.ToString());
        Assert.Equal(expectedError, error.ToString());
    }
}

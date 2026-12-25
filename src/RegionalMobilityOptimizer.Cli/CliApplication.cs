namespace RegionalMobilityOptimizer.Cli;

internal static class CliApplication
{
    internal static int Run(
        string[] args,
        TextWriter output,
        TextWriter error)
    {
        if (args.Length == 0 || (args.Length == 1 && args[0] == "--help"))
        {
            output.WriteLine("Regional Mobility Optimizer");
            output.WriteLine("Usage: RegionalMobilityOptimizer.Cli [--help]");
            output.WriteLine("The analysis engine has not been implemented yet.");

            return 0;
        }
        error.WriteLine("Error: Unsupported arguments. Use --help.");
        return 2;
    }
}

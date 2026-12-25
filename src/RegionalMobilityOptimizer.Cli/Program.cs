namespace RegionalMobilityOptimizer.Cli;


internal static class Program
{
    private static int Main(string[] args)
    {
        TextWriter output = Console.Out;
        TextWriter error = Console.Error;

        return CliApplication.Run(args, output, error);
    }
}

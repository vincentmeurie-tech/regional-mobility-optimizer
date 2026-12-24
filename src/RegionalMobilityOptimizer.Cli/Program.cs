internal static class Program
{
    private static int Main(string[] args)
    {
        if (args.Length == 0 ||
            (args.Length == 1 && args[0] == "--help"))
        {
            Console.WriteLine("Regional Mobility Optimizer");
            Console.WriteLine("Usage: RegionalMobilityOptimizer.Cli [--help]");
            Console.WriteLine("The analysis engine has not been implemented yet.");

            return 0;
        }

        Console.Error.WriteLine("Error: Unsupported arguments. Use --help.");

        return 2;
    }
}

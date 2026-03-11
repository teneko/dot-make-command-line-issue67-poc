using CommandLineIssue67Poc.Commands;
using DotMake.CommandLine;
using DotMake.CommandLine.Help;
using Microsoft.Extensions.DependencyInjection;
using System.CommandLine.Help;

namespace CommandLineIssue67Poc;

public static class CommandChainRunner
{
    public static int Run(string[] args)
    {
        var session = new PipelineSession();
        IServiceCollection services = new ServiceCollection();
        services.AddSingleton(session);

        using var serviceProvider = services.BuildServiceProvider();
        Cli.Ext.SetServiceProvider(serviceProvider);

        session.Reset();

        try
        {
            var parser = Cli.GetParser<IssueAuthorCli>();

            if (args.Length == 0) {
                return parser.Run(args);
            }

            var currentArgs = args;
            int lastResultCode;

            do
            {
                var result = parser.Parse(currentArgs);
                var isParseResultCircuitBreaking = result.ParseResult.Errors.Count > 0
                    || result.ParseResult.Action is HelpAction or CustomHelpAction;

                var calledCommand = !isParseResultCircuitBreaking ? result.BindCalled() : null;
                lastResultCode = result.Run();
                if (isParseResultCircuitBreaking || lastResultCode != 0) {
                    break;
                }

                if (calledCommand is IChainableCommand { ForwardedArguments.Length: > 0 } chainableCommand) {
                    currentArgs = chainableCommand.ForwardedArguments!;
                    continue;
                }

                break;
            } while (true);

            return lastResultCode;
        }
        finally
        {
            Cli.Ext.SetServiceProvider(null!);
        }
    }
}

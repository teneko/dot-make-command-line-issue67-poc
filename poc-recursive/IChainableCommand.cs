using DotMake.CommandLine;

namespace CommandLineIssue67Poc;

public interface IChainableCommand
{
    [CliArgument(Required = false, Description = "Everything after '--' is reparsed as the next command in the chain.")]
    string[]? ForwardedArguments { get; set; }
}

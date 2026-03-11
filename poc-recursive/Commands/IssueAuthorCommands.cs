using DotMake.CommandLine;

namespace CommandLineIssue67Poc.Commands;

[CliCommand]
public class IssueAuthorCli
{
    [CliCommand]
    public class AuthenticateCommand
    {
        [CliCommand(Name = "api-key")]
        public sealed class AuthenticateApiKeyCommand : IChainableCommand
        {
            private readonly PipelineSession session;

            public AuthenticateApiKeyCommand(PipelineSession session)
            {
                this.session = session;
            }

            [CliArgument]
            public string ApiKey { get; set; } = null!;

            public string[]? ForwardedArguments { get; set; }

            public void Run()
            {
                session.Authenticate("api-key", ApiKey);
            }
        }

        [CliCommand(Name = "token")]
        public sealed class AuthenticateTokenCommand : IChainableCommand
        {
            private readonly PipelineSession session;

            public AuthenticateTokenCommand(PipelineSession session)
            {
                this.session = session;
            }

            [CliArgument]
            public string Token { get; set; } = null!;

            public string[]? ForwardedArguments { get; set; }

            public void Run()
            {
                session.Authenticate("token", Token);
            }
        }
    }

    [CliCommand]
    public class ReportCommand
    {
        [CliCommand(Name = "json")]
        public sealed class ReportJsonCommand
        {
            private readonly PipelineSession session;

            public ReportJsonCommand(PipelineSession session)
            {
                this.session = session;
            }

            public void Run(CliContext context)
            {
                context.ShowValues();
                context.Output.WriteLine($"{session.AuthenticationMode}:{session.AuthenticationCredential}");
            }
        }

        [CliCommand(Name = "xml")]
        public sealed class ReportXmlCommand
        {
            private readonly PipelineSession session;

            public ReportXmlCommand(PipelineSession session)
            {
                this.session = session;
            }

            public void Run(CliContext context)
            {
                context.ShowValues();
                context.Output.WriteLine($"{session.AuthenticationMode}:{session.AuthenticationCredential}");
            }
        }
    }
}

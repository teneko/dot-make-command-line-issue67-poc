using DotMake.CommandLine;

namespace CommandLineIssues67Poc2.Commands;

[CliCommand(Children = new[] { typeof(AuthenticateCommand) })]
public class IssueAuthorCli;

[CliCommand(Name = "authenticate", Children = new[] { typeof(AuthenticateApiKeyCommand), typeof(AuthenticateTokenCommand) })]
public class AuthenticateCommand;

[CliCommand(Name = "api-key", Children = new[] { typeof(ReportCommand) })]
public class AuthenticateApiKeyCommand
{
    [CliArgument]
    public string ApiKey { get; set; } = null!;
}

[CliCommand(Name = "token", Children = new[] { typeof(ReportCommand) })]
public class AuthenticateTokenCommand
{
    [CliArgument]
    public string Token { get; set; } = null!;
}

[CliCommand(Name = "report", Children = new[] { typeof(ReportJsonCommand), typeof(ReportXmlCommand) })]
public class ReportCommand;

[CliCommand(Name = "json")]
public class ReportJsonCommand
{
    public AuthenticateApiKeyCommand? ApiKeyParent { get; set; }
    public AuthenticateTokenCommand? TokenParent { get; set; }

    public void Run(CliContext context)
    {
        context.ShowValues();

        if (ApiKeyParent is not null) {
            context.Output.WriteLine($"ApiKey = {ApiKeyParent.ApiKey}");
        }

        if (TokenParent is not null) {
            context.Output.WriteLine($"Token = {TokenParent.Token}");
        }
    }
}

[CliCommand(Name = "xml")]
public class ReportXmlCommand
{
    public AuthenticateApiKeyCommand? ApiKeyParent { get; set; }
    public AuthenticateTokenCommand? TokenParent { get; set; }

    public void Run(CliContext context)
    {
        context.ShowValues();

        if (ApiKeyParent is not null) {
            context.Output.WriteLine($"ApiKey = {ApiKeyParent.ApiKey}");
        }

        if (TokenParent is not null) {
            context.Output.WriteLine($"Token = {TokenParent.Token}");
        }
    }
}

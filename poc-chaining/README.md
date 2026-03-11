# PoC (Chaining)

This PoC keeps the graph in `DotMake.CommandLine` itself:

- `authenticate api-key <api-key> report json`
- `authenticate token <token> report xml`

It uses:

- `AuthenticateApiKeyCommand`
- `AuthenticateTokenCommand`
- `ReportJsonCommand`
- `ReportXmlCommand`
- `Children = new[] { typeof(...) }`
- one shared `ReportCommand`
- one shared `ReportJsonCommand`
- one shared `ReportXmlCommand`
- parent-command properties to access `AuthenticateApiKeyCommand` or `AuthenticateTokenCommand`

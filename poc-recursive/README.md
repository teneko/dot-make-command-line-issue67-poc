# PoC (Recursive)

This PoC follows the issue-author shape with command chaining:

- `authenticate api-key <api-key> -- report json`
- `authenticate token <token> -- report xml`

It uses:

- `AuthenticateApiKeyCommand`
- `AuthenticateTokenCommand`
- `ReportJsonCommand`
- `ReportXmlCommand`
- `IChainableCommand`, `ForwardedArguments`, and a shared session

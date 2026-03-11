namespace CommandLineIssue67Poc;

public sealed class PipelineSession
{
    public string? AuthenticationMode { get; private set; }
    public string? AuthenticationCredential { get; private set; }

    public void Reset()
    {
        AuthenticationMode = null;
        AuthenticationCredential = null;
    }

    public void Authenticate(string mode, string credential)
    {
        AuthenticationMode = mode;
        AuthenticationCredential = credential;
    }
}

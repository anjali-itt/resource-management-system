namespace PRM.Client;

public sealed class ClientOptions
{
    public const string SectionName = "Server";

    public string BaseUrl { get; init; } = "http://localhost:5050";
}

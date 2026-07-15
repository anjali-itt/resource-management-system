namespace PRM.Client.Authentication;

internal sealed class InMemoryTokenStore : ITokenStore
{
    private string? _token;

    public string? Current => _token;
    public void Set(string token) => _token = token;
    public void Clear() => _token = null;
}

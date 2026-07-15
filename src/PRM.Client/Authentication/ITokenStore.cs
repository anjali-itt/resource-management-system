namespace PRM.Client.Authentication;

public interface ITokenStore
{
    string? Current { get; }
    void Set(string token);
    void Clear();
}

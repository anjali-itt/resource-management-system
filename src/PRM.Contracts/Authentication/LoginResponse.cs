namespace PRM.Contracts.Authentication;

public sealed record LoginResponse(string Token, AuthenticatedUser User);

namespace PRM.Application.Email;

public sealed record EmailMessage(string ToAddress, string Subject, string Body);

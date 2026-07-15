using System.Net.Mail;

namespace PRM.Application.Users;

internal static class EmailFormat
{
    public static bool IsValid(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || email.Contains(' '))
            return false;

        try
        {
            var address = new MailAddress(email);
            return address.Address == email;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}

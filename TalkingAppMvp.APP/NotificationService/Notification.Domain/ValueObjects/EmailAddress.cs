using TalkingAppMvp.APP.Notification.Domain.Exceptions;

namespace TalkingAppMvp.APP.Notification.Domain.ValueObjects;

public class EmailAddress
{
    public string Value { get; private set; }

    public EmailAddress(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new InvalidEmailException(nameof(EmailAddress), nameof(EmailAddress));

        if (!IsValidEmail(email))
            throw new InvalidEmailException(nameof(EmailAddress), nameof(EmailAddress));

        Value = email.ToLowerInvariant();
    }

    private bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    public override bool Equals(object? obj)
    {
        if (obj is not EmailAddress other)
            return false;

        return Value == other.Value;
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    public static implicit operator string(EmailAddress emailAddress) => emailAddress.Value;
}

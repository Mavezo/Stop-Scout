using System.Text;

namespace StopScout.Domain.Rules;

public static class CredentialRules
{
    public const int MinUsernameLength = 3;

    public const int MaxUsernameLength = 30;

    public const int MinPasswordLength = 8;

    /// <summary>BCrypt silently ignores everything past this many bytes, so longer passwords are refused.</summary>
    public const int MaxPasswordBytes = 72;

    public static bool IsValidUsername(string username) =>
        username.Length is >= MinUsernameLength and <= MaxUsernameLength
        && username.All(character => char.IsLetterOrDigit(character) || character is '.' or '_' or '-');

    public static bool IsPasswordTooShort(string password) => password.Length < MinPasswordLength;

    public static bool IsPasswordTooLong(string password) => Encoding.UTF8.GetByteCount(password) > MaxPasswordBytes;
}

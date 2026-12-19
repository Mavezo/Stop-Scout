namespace StopScout.Application;

public enum AccountError
{
    InvalidUsername,
    UsernameTaken,
    PasswordTooShort,
    PasswordTooLong,
    WrongCredentials
}

/// <summary>Registration or login was refused; <see cref="Error"/> tells the UI what to advise.</summary>
public sealed class AccountException : Exception
{
    public AccountException(AccountError error)
        : base($"Account operation refused: {error}.")
    {
        Error = error;
    }

    public AccountError Error { get; }
}

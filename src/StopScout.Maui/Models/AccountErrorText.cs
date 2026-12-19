using StopScout.Application;
using StopScout.Domain.Rules;

namespace StopScout.Maui.Models;

public static class AccountErrorText
{
    public const string PasswordsDiffer = "Hasła nie są takie same.";

    public const string StorageFailed = "Nie udało się odczytać danych w telefonie. Spróbuj ponownie.";

    public static string For(AccountError error) => error switch
    {
        AccountError.InvalidUsername =>
            $"Nazwa musi mieć od {CredentialRules.MinUsernameLength} do {CredentialRules.MaxUsernameLength} znaków: litery, cyfry, kropka, myślnik lub podkreślenie.",
        AccountError.UsernameTaken => "Ta nazwa jest już zajęta.",
        AccountError.PasswordTooShort => $"Hasło musi mieć co najmniej {CredentialRules.MinPasswordLength} znaków.",
        AccountError.PasswordTooLong => "To hasło jest za długie.",
        _ => "Nieprawidłowa nazwa użytkownika lub hasło."
    };
}

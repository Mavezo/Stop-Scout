using StopScout.Application;

namespace StopScout.Maui.Models;

public static class ErrorText
{
    public static string Title(DataSourceError error) => error switch
    {
        DataSourceError.Offline => "Brak połączenia z internetem",
        DataSourceError.Timeout => "Serwer ZTM nie odpowiada",
        _ => "Dane ZTM są chwilowo niedostępne"
    };

    public static string Advice(DataSourceError error) => error switch
    {
        DataSourceError.Offline => "Sprawdź Wi-Fi lub dane komórkowe i spróbuj ponownie.",
        DataSourceError.Timeout => "Połączenie trwało zbyt długo. Spróbuj ponownie za chwilę.",
        _ => "Problem leży po stronie serwera. Spróbuj ponownie za kilka minut."
    };
}

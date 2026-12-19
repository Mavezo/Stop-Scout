namespace StopScout.Domain.Formatting;

public static class CountdownFormatter
{
    /// <summary>Rounds down, so the passenger is never told there is more time than there is.</summary>
    public static string Format(DateTimeOffset departure, DateTimeOffset now)
    {
        var left = departure - now;
        if (left < TimeSpan.Zero)
        {
            return "odjechał";
        }

        return left < TimeSpan.FromMinutes(1) ? "<1 min" : $"{(int)left.TotalMinutes} min";
    }
}

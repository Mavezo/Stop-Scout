namespace StopScout.Domain.Formatting;

public static class PoleCountFormatter
{
    public static string Format(int count)
    {
        var isFew = count % 10 is >= 2 and <= 4 && count % 100 is not (>= 12 and <= 14);
        return count == 1 ? "1 słupek" : $"{count} {(isFew ? "słupki" : "słupków")}";
    }
}

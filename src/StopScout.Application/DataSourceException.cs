namespace StopScout.Application;

public enum DataSourceError
{
    Offline,
    Timeout,
    Unauthorized,
    ServerError,
    InvalidResponse
}

/// <summary>A remote source failed; <see cref="Error"/> tells the UI what to advise.</summary>
public sealed class DataSourceException : Exception
{
    public DataSourceException(DataSourceError error, string message, Exception? innerException = null)
        : base(message, innerException)
    {
        Error = error;
    }

    public DataSourceError Error { get; }
}

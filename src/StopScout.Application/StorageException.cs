namespace StopScout.Application;

/// <summary>Data on the device could not be read or written.</summary>
public sealed class StorageException : Exception
{
    public StorageException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}

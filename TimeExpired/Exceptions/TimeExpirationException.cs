namespace TimeExpired.Exceptions;

public class TimeExpirationException : Exception
{
    public TimeExpirationException(string message, Exception? innerException = null)
    : base(message, innerException)
    {
    }
}

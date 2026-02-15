namespace HuduDotNet.Exceptions;

/// <summary>
/// Exception thrown when rate limit is exceeded.
/// </summary>
public class HuduRateLimitException : HuduException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="HuduRateLimitException"/> class.
    /// </summary>
    public HuduRateLimitException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="HuduRateLimitException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public HuduRateLimitException(string message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="HuduRateLimitException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    public HuduRateLimitException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
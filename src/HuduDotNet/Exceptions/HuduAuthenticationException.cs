namespace HuduDotNet.Exceptions;

/// <summary>
/// Exception thrown when authentication fails.
/// </summary>
public class HuduAuthenticationException : HuduException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="HuduAuthenticationException"/> class.
    /// </summary>
    public HuduAuthenticationException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="HuduAuthenticationException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public HuduAuthenticationException(string message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="HuduAuthenticationException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    public HuduAuthenticationException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
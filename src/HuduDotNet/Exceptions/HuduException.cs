namespace HuduDotNet.Exceptions;

/// <summary>
/// Base exception for Hudu API errors.
/// </summary>
public class HuduException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="HuduException"/> class.
    /// </summary>
    public HuduException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="HuduException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public HuduException(string message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="HuduException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    public HuduException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
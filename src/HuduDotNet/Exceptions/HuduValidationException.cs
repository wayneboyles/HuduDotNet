namespace HuduDotNet.Exceptions;

/// <summary>
/// Exception thrown when validation fails.
/// </summary>
public class HuduValidationException : HuduException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="HuduValidationException"/> class.
    /// </summary>
    public HuduValidationException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="HuduValidationException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public HuduValidationException(string message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="HuduValidationException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    public HuduValidationException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
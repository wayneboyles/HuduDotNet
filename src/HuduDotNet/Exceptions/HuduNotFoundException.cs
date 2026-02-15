namespace HuduDotNet.Exceptions;

/// <summary>
/// Exception thrown when a resource is not found.
/// </summary>
public class HuduNotFoundException : HuduException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="HuduNotFoundException"/> class.
    /// </summary>
    public HuduNotFoundException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="HuduNotFoundException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public HuduNotFoundException(string message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="HuduNotFoundException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    public HuduNotFoundException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
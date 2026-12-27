namespace Application.Exceptions;

/// <summary>
///     Raised when a requested aggregate cannot be found.
///     Maps to HTTP 404 Not Found in the global exception handling middleware.
/// </summary>
public class NotFoundException(string message) : ApplicationLayerException(message)
{
}

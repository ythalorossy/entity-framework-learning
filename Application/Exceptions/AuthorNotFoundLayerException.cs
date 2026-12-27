namespace Application.Exceptions;

public class AuthorNotFoundLayerException(Guid authorId)
    : NotFoundException($"Author with ID '{authorId}' was not found.");

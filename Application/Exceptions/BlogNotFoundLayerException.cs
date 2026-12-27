namespace Application.Exceptions;

public class BlogNotFoundLayerException(Guid blogId)
    : NotFoundException($"BLog with ID '{blogId}' was not found.");

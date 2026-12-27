using Domain.Posts;

namespace Application.Exceptions;

public class PostNotFoundException(Guid postId)
    : NotFoundException($"Post with ID '{postId}' was not found");

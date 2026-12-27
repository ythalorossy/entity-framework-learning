namespace Application.Exceptions;

public class CategoryNotFoundException(Guid categoryId)
    : NotFoundException($"Category with ID '{categoryId}' was not found");

using Application.Exceptions;
using Application.Interfaces;
using Domain.Authors;

namespace Application.Services;

public class AuthorValidateService(IAuthorRepository<AuthorId, Author> authorRepository) : IAuthorValidateService
{
    public async Task ValidateAuthor(Author author)
    {
        ArgumentNullException.ThrowIfNull(author);

        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(author.Name))
            errors.Add("Name is required.");
        if (string.IsNullOrWhiteSpace(author.Email))
            errors.Add("Email is required.");

        if (errors.Count > 0)
            throw new ValidationException(errors);

        var existingAuthor = await authorRepository.GetAuthorByNameAndEmailAsync(author.Name, author.Email);

        if (existingAuthor != null)
            throw new InvalidOperationException("An author with the same name and email already exists.");
    }
}

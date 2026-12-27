using Domain.Authors;

namespace Application.Interfaces;

public interface IAuthorValidateService
{
    Task ValidateAuthor(Author author);
}
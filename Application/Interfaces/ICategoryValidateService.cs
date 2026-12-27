using Domain.Categories;

namespace Application.Interfaces;

public interface ICategoryValidateService
{
    Task ValidateCategory(Category category);
}
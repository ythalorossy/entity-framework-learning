using Application.Exceptions;
using Application.Interfaces;
using Domain.Categories;

namespace Application.Services;

public class CategoryValidateService(
    ICategoryRepository categoryRepository) : ICategoryValidateService
{
    public async Task ValidateCategory(Category category)
    {
        ArgumentNullException.ThrowIfNull(category);

        if (string.IsNullOrWhiteSpace(category.Name))
            throw new ValidationException(["Name is required."]);

        var existingCategory = await categoryRepository.GetByNameAsync(category.Name);

        if (existingCategory != null)
            throw new ValidationException(["A category with the same name already exists."]);
    }
}

using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.DTOs.Categories;
using InventoryManagement.Application.Exceptions;
using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Services;

public class CategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        ArgumentNullException.ThrowIfNull(categoryRepository);

        _categoryRepository = categoryRepository;
    }

    public CreateCategoryResult CreateCategory(CreateCategoryRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var category = new Category(
            request.Name,
            request.Description);

        if (_categoryRepository.ExistsByName(category.Name))
        {
            throw new DuplicateCategoryNameException(category.Name);
        }

        _categoryRepository.Add(category);

        return new CreateCategoryResult(
            category.Id,
            category.Name,
            category.Description,
            category.IsActive);
    }


    public void RenameCategory(Guid categoryId, string newName)
    {
        var category = GetCategoryOrThrow(categoryId);

        var normalizedName = newName?.Trim() ?? string.Empty;

        if (_categoryRepository.ExistsByName(normalizedName, categoryId))
        {
            throw new DuplicateCategoryNameException(normalizedName);
        }

        category.Rename(newName);

        _categoryRepository.Update(category);
    }

    public void UpdateCategoryDescription(
        Guid categoryId,
        string? description)
    {
        var category = GetCategoryOrThrow(categoryId);

        category.UpdateDescription(description);

        _categoryRepository.Update(category);
    }

    public void ActivateCategory(Guid categoryId)
    {
        var category = GetCategoryOrThrow(categoryId);

        category.Activate();

        _categoryRepository.Update(category);
    }

    public void DeactivateCategory(Guid categoryId)
    {
        var category = GetCategoryOrThrow(categoryId);

        category.Deactivate();

        _categoryRepository.Update(category);
    }

    private Category GetCategoryOrThrow(Guid categoryId)
    {
        if (categoryId == Guid.Empty)
        {
            throw new ArgumentException(
                "Category ID cannot be empty.",
                nameof(categoryId));
        }

        return _categoryRepository.GetById(categoryId)
               ?? throw new CategoryNotFoundException(categoryId);
    }
}
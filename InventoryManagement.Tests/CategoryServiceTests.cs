using InventoryManagement.Application.DTOs.Categories;
using InventoryManagement.Application.Exceptions;
using InventoryManagement.Application.Services;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Infrastructure.Persistence;

namespace InventoryManagement.Tests;

public class CategoryServiceTests
{
    [Fact]
    public void CreateCategory_WhenRequestIsValid_AddsCategoryAndReturnsResult()
    {
        // Arrange
        var categoryRepository = new InMemoryCategoryRepository();

        var service = new CategoryService(categoryRepository);

        var request = new CreateCategoryRequest(
            "  Electronics  ",
            "  Electronic products  ");

        // Act
        var result = service.CreateCategory(request);

        // Assert
        var category = Assert.Single(categoryRepository.GetAll());

        Assert.Equal(category.Id, result.CategoryId);
        Assert.Equal("Electronics", result.Name);
        Assert.Equal("Electronic products", result.Description);
        Assert.True(result.IsActive);

        Assert.Equal(category.Name, result.Name);
    }

    [Fact]
    public void CreateCategory_WhenCategoryNameAlreadyExists_ThrowsDuplicateCategoryNameException()
    {
        // Arrange
        var categoryRepository = new InMemoryCategoryRepository();

        var existingCategory = new Category("Electronics");
        categoryRepository.Add(existingCategory);

        var service = new CategoryService(categoryRepository);

        var request = new CreateCategoryRequest("Electronics");

        // Act
        var exception = Assert.Throws<DuplicateCategoryNameException>(
            () => service.CreateCategory(request));

        // Assert
        Assert.Equal("Electronics", exception.CategoryName);
        Assert.Single(categoryRepository.GetAll());
    }


    [Fact]
    public void CreateCategory_WhenRequestIsNull_ThrowsArgumentNullException()
    {
        // Arrange
        var categoryRepository = new InMemoryCategoryRepository();

        var service = new CategoryService(categoryRepository);

        // Act
        var exception = Assert.Throws<ArgumentNullException>(
            () => service.CreateCategory(null!));

        // Assert
        Assert.Equal("request", exception.ParamName);
        Assert.Empty(categoryRepository.GetAll());
    }


    [Fact]
    public void Constructor_WhenCategoryRepositoryIsNull_ThrowsArgumentNullException()
    {
        // Act
        var exception = Assert.Throws<ArgumentNullException>(
            () => new CategoryService(null!));

        // Assert
        Assert.Equal("categoryRepository", exception.ParamName);
    }


    [Fact]
    public void RenameCategory_WhenCategoryExists_UpdatesCategoryName()
    {
        // Arrange
        var repository = new InMemoryCategoryRepository();
        var category = new Category("Electronics");

        repository.Add(category);

        var service = new CategoryService(repository);

        // Act
        service.RenameCategory(category.Id, "Hardware");

        // Assert
        Assert.Equal("Hardware", repository.GetById(category.Id)!.Name);
    }


    [Fact]
    public void RenameCategory_WhenNameAlreadyExists_ThrowsDuplicateCategoryNameExceptionWithoutChangingCategory()
    {
        // Arrange
        var repository = new InMemoryCategoryRepository();

        var existingCategory = new Category("Electronics");
        var categoryToRename = new Category("Hardware");

        repository.Add(existingCategory);
        repository.Add(categoryToRename);

        var service = new CategoryService(repository);

        // Act
        var exception = Assert.Throws<DuplicateCategoryNameException>(
            () => service.RenameCategory(
                categoryToRename.Id,
                "Electronics"));

        // Assert
        Assert.Equal("Electronics", exception.CategoryName);
        Assert.Equal("Hardware", repository.GetById(categoryToRename.Id)!.Name);
        Assert.Equal(2, repository.GetAll().Count);
    }



    [Fact]
    public void RenameCategory_WhenCategoryDoesNotExist_ThrowsCategoryNotFoundException()
    {
        // Arrange
        var repository = new InMemoryCategoryRepository();
        var service = new CategoryService(repository);

        // Act
        Assert.Throws<CategoryNotFoundException>(
            () => service.RenameCategory(Guid.NewGuid(), "Hardware"));
    }


    [Fact]
    public void RenameCategory_WhenCategoryIdIsEmpty_ThrowsArgumentException()
    {
        // Arrange
        var repository = new InMemoryCategoryRepository();
        var service = new CategoryService(repository);

        // Act
        var exception = Assert.Throws<ArgumentException>(
            () => service.RenameCategory(Guid.Empty, "Hardware"));

        // Assert
        Assert.Equal("categoryId", exception.ParamName);
    }


    [Fact]
    public void RenameCategory_WhenKeepingSameName_DoesNotThrowDuplicateCategoryNameException()
    {
        // Arrange
        var repository = new InMemoryCategoryRepository();

        var category = new Category("Electronics");
        repository.Add(category);

        var service = new CategoryService(repository);

        // Act
        service.RenameCategory(category.Id, " Electronics ");

        // Assert
        Assert.Equal(
            "Electronics",
            repository.GetById(category.Id)!.Name);
    }


    [Fact]
    public void UpdateCategoryDescription_WhenCategoryExists_UpdatesDescription()
    {
        // Arrange
        var repository = new InMemoryCategoryRepository();
        var category = new Category("Electronics", "Old description");

        repository.Add(category);

        var service = new CategoryService(repository);

        // Act
        service.UpdateCategoryDescription(
            category.Id,
            "New description");

        // Assert
        Assert.Equal(
            "New description",
            repository.GetById(category.Id)!.Description);
    }


    [Fact]
    public void ActivateCategory_WhenCategoryIsInactive_ActivatesCategory()
    {
        // Arrange
        var repository = new InMemoryCategoryRepository();
        var category = new Category("Electronics");

        category.Deactivate();
        repository.Add(category);

        var service = new CategoryService(repository);

        // Act
        service.ActivateCategory(category.Id);

        // Assert
        Assert.True(repository.GetById(category.Id)!.IsActive);
    }


    [Fact]
    public void DeactivateCategory_WhenCategoryIsActive_DeactivatesCategory()
    {
        // Arrange
        var repository = new InMemoryCategoryRepository();
        var category = new Category("Electronics");

        repository.Add(category);

        var service = new CategoryService(repository);

        // Act
        service.DeactivateCategory(category.Id);

        // Assert
        Assert.False(repository.GetById(category.Id)!.IsActive);
    }




}
using InventoryManagement.Domain.Entities;
using InventoryManagement.Infrastructure.Persistence;
using Xunit;

namespace InventoryManagement.Tests;

public class InMemoryCategoryRepositoryTests
{
    private static Category CreateCategory()
    {
        return new Category(
            "Electrical Components",
            "Electrical components"
        );
    }

    // -----------------------------
    // Add Tests
    // -----------------------------

    [Fact]
    public void Add_WithValidCategory_ShouldMakeCategoryRetrievable()
    {
        // Arrange
        InMemoryCategoryRepository repository =
            new InMemoryCategoryRepository();

        Category category = CreateCategory();

        // Act
        repository.Add(category);

        // Assert
        Category? result = repository.GetById(category.Id);

        Assert.NotNull(result);
        Assert.Same(category, result);
        Assert.Single(repository.GetAll());
    }

    [Fact]
    public void Add_WithNullCategory_ShouldThrowArgumentNullException()
    {
        // Arrange
        InMemoryCategoryRepository repository =
            new InMemoryCategoryRepository();

        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => repository.Add(null!)
        );

        // Assert
        Assert.Equal("category", exception.ParamName);
        Assert.Empty(repository.GetAll());
    }

    [Fact]
    public void Add_WithDuplicateId_ShouldThrowArgumentException()
    {
        // Arrange
        InMemoryCategoryRepository repository =
            new InMemoryCategoryRepository();

        Category category = CreateCategory();

        repository.Add(category);

        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => repository.Add(category)
        );
        
        Category? result = repository.GetById(category.Id);

        // Assert
        Assert.Same(category, result);
        Assert.Single(repository.GetAll());
        Assert.Equal("category", exception.ParamName);
        Assert.NotNull(result);
    }
    
    // -----------------------------
    // Get By Id tests
    // -----------------------------
    
    [Fact]
    public void GetById_WithExistingId_ShouldReturnCategory()
    {
        // Arrange
        InMemoryCategoryRepository repository =
            new InMemoryCategoryRepository();

        Category category = CreateCategory();

        repository.Add(category);

        // Act
        Category? result = repository.GetById(category.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Same(category, result);
    }
    
    
    [Fact]
    public void GetById_WithNonExistingId_ShouldReturnNull()
    {
        // Arrange
        InMemoryCategoryRepository repository =
            new InMemoryCategoryRepository();

        Guid nonExistingId = Guid.NewGuid();

        // Act
        Category? result = repository.GetById(nonExistingId);

        // Assert
        Assert.Null(result);
    }
    
    
    [Fact]
    public void GetById_WithEmptyId_ShouldThrowArgumentException()
    {
        // Arrange
        InMemoryCategoryRepository repository =
            new InMemoryCategoryRepository();

        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => repository.GetById(Guid.Empty)
        );

        // Assert
        Assert.Equal("id", exception.ParamName);
        Assert.Empty(repository.GetAll());
    }
    
    
    // -----------------------------
    // Get All tests
    // -----------------------------
    
    
    
    [Fact]
    public void GetAll_WhenRepositoryIsEmpty_ShouldReturnEmptyCollection()
    {
        // Arrange
        InMemoryCategoryRepository repository =
            new InMemoryCategoryRepository();

        // Act
        IReadOnlyCollection<Category> result = repository.GetAll();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }
    
    
    
    [Fact]
    public void GetAll_WhenRepositoryHasCategories_ShouldReturnAllCategories()
    {
        // Arrange
        InMemoryCategoryRepository repository =
            new InMemoryCategoryRepository();

        Category category1 = new Category("Electrical");
        Category category2 = new Category("Mechanical");
        Category category3 = new Category("Industrial");

        repository.Add(category1);
        repository.Add(category2);
        repository.Add(category3);

        // Act
        IReadOnlyCollection<Category> result = repository.GetAll();

        // Assert
        Assert.Equal(3, result.Count);

        Assert.Contains(category1, result);
        Assert.Contains(category2, result);
        Assert.Contains(category3, result);
    }
    
    
    
    [Fact]
    public void GetAll_ShouldReturnSnapshotOfCategories()
    {
        // Arrange
        InMemoryCategoryRepository repository =
            new InMemoryCategoryRepository();

        Category category1 = new Category("Electrical");
        Category category2 = new Category("Mechanical");

        repository.Add(category1);
        repository.Add(category2);

        // Act
        IReadOnlyCollection<Category> result = repository.GetAll();

        Category category3 = new Category("Industrial");

        repository.Add(category3);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.DoesNotContain(category3, result);

        IReadOnlyCollection<Category> updatedResult = repository.GetAll();

        Assert.Equal(3, updatedResult.Count);
        Assert.Contains(category3, updatedResult);
    }
    
    
    // -----------------------------
    // Exists By Name tests
    // -----------------------------

    [Fact]
    public void ExistsByName_WithExistingName_ShouldReturnTrue()
    {
        // Arrange
        InMemoryCategoryRepository repository =
            new InMemoryCategoryRepository();

        Category category = CreateCategory();

        repository.Add(category);

        // Act
        bool result = repository.ExistsByName("Electrical Components");

        // Assert
        Assert.True(result);
    }
    
    
    [Fact]
    public void ExistsByName_WithNonExistingName_ShouldReturnFalse()
    {
        // Arrange
        InMemoryCategoryRepository repository =
            new InMemoryCategoryRepository();

        Category category = CreateCategory();

        repository.Add(category);

        // Act
        bool result = repository.ExistsByName("Mechanical");

        // Assert
        Assert.False(result);
    }
    
    
    [Theory]
    [InlineData("ELECTRICAL COMPONENTS")]
    [InlineData("electrical components")]
    [InlineData("eLeCtRiCaL cOmPoNeNtS")]
    public void ExistsByName_ShouldIgnoreCase(string name)
    {
        // Arrange
        InMemoryCategoryRepository repository =
            new InMemoryCategoryRepository();

        Category category = CreateCategory();

        repository.Add(category);

        // Act
        bool result = repository.ExistsByName(name);

        // Assert
        Assert.True(result);
    }
    
    
    [Fact]
    public void ExistsByName_WithWhitespace_ShouldReturnTrue()
    {
        // Arrange
        InMemoryCategoryRepository repository =
            new InMemoryCategoryRepository();

        Category category = CreateCategory();

        repository.Add(category);

        // Act
        bool result = repository.ExistsByName(
            "  Electrical Components  "
        );

        // Assert
        Assert.True(result);
    }
    
    
    [Fact]
    public void ExistsByName_WithExcludedCategoryId_ShouldReturnFalse()
    {
        // Arrange
        InMemoryCategoryRepository repository =
            new InMemoryCategoryRepository();

        Category category = CreateCategory();

        repository.Add(category);

        // Act
        bool result = repository.ExistsByName(
            "Electrical Components",
            category.Id
        );

        // Assert
        Assert.False(result);
    }
    
    
    [Fact]
    public void ExistsByName_WithExcludedCategoryIdAndAnotherMatchingCategory_ShouldReturnTrue()
    {
        // Arrange
        InMemoryCategoryRepository repository =
            new InMemoryCategoryRepository();

        Category category1 = new Category("Electrical");
        Category category2 = new Category("Electrical");

        repository.Add(category1);
        repository.Add(category2);

        // Act
        bool result = repository.ExistsByName(
            "Electrical",
            category1.Id
        );

        // Assert
        Assert.True(result);
    }
    
    
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void ExistsByName_WithInvalidName_ShouldThrowArgumentException(
        string? name)
    {
        // Arrange
        InMemoryCategoryRepository repository =
            new InMemoryCategoryRepository();

        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => repository.ExistsByName(name!)
        );

        // Assert
        Assert.Equal("name", exception.ParamName);
    }
    
    
    [Fact]
    public void ExistsByName_WhenRepositoryIsEmpty_ShouldReturnFalse()
    {
        // Arrange
        InMemoryCategoryRepository repository =
            new InMemoryCategoryRepository();

        // Act
        bool result = repository.ExistsByName("Electrical");

        // Assert
        Assert.False(result);
    }
    
    
    [Fact]
    public void ExistsByName_WithNonExistingExcludedCategoryId_ShouldReturnTrue()
    {
        // Arrange
        InMemoryCategoryRepository repository =
            new InMemoryCategoryRepository();

        Category category = new Category("Electrical");

        repository.Add(category);

        Guid nonExistingId = Guid.NewGuid();

        // Act
        bool result = repository.ExistsByName(
            "Electrical",
            nonExistingId
        );

        // Assert
        Assert.True(result);
    }
    
    
    
    // -----------------------------
    // Update tests
    // -----------------------------
    
    
    
    [Fact]
    public void Update_WithNullCategory_ShouldThrowArgumentNullException()
    {
        // Arrange
        InMemoryCategoryRepository repository =
            new InMemoryCategoryRepository();

        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => repository.Update(null!)
        );

        // Assert
        Assert.Equal("category", exception.ParamName);
        Assert.Empty(repository.GetAll());
    }
    
    
    [Fact]
    public void Update_WithNonExistingCategory_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        InMemoryCategoryRepository repository =
            new InMemoryCategoryRepository();

        Category category = CreateCategory();

        // Act
        KeyNotFoundException exception = Assert.Throws<KeyNotFoundException>(
            () => repository.Update(category)
        );

        // Assert
        Assert.Empty(repository.GetAll());
    }
    
    
    [Fact]
    public void Update_WithExistingCategory_ShouldCompleteSuccessfully()
    {
        // Arrange
        InMemoryCategoryRepository repository =
            new InMemoryCategoryRepository();

        Category category = CreateCategory();

        repository.Add(category);

        category.Rename("Electronic Components");

        // Act
        repository.Update(category);

        // Assert
        Category? result = repository.GetById(category.Id);

        Assert.NotNull(result);
        Assert.Same(category, result);
        Assert.Equal("Electronic Components", result.Name);
        Assert.Single(repository.GetAll());
    }
}
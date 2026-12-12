using InventoryManagement.Domain.Entities;
using Xunit;

namespace InventoryManagement.Tests;

public class CategoryTests
{
    // Helper method
    private static Category CreateCategory()
    {
        return new Category(
            "Electrical Components",
            "Electrical and electronic components"
        );
    }

    // -----------------------------
    // Constructor Tests
    // -----------------------------

    [Fact]
    public void Constructor_WithValidData_ShouldCreateCategory()
    {
        Category category = new Category(
            " Electrical Components ",
            " Electrical and electronic components "
        );

        Assert.NotEqual(Guid.Empty, category.Id);
        Assert.Equal("Electrical Components", category.Name);
        Assert.Equal(
            "Electrical and electronic components",
            category.Description
        );
        Assert.True(category.IsActive);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null)]
    public void Constructor_WithInvalidName_ShouldThrowArgumentException(
        string? name)
    {
        Assert.Throws<ArgumentException>(() =>
            new Category(name!, "Valid description"));
    }

    [Fact]
    public void Constructor_WithoutDescription_ShouldSetDescriptionToNull()
    {
        Category category = new Category("Electrical Components");

        Assert.Null(category.Description);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Constructor_WithNullOrWhitespaceDescription_ShouldSetDescriptionToNull(
        string? description)
    {
        Category category = new Category(
            "Electrical Components",
            description
        );

        Assert.Null(category.Description);
    }

    // -----------------------------
    // Rename Tests
    // -----------------------------

    [Fact]
    public void Rename_WithValidName_ShouldUpdateName()
    {
        Category category = CreateCategory();

        category.Rename(" Electronic Components ");

        Assert.Equal("Electronic Components", category.Name);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null)]
    public void Rename_WithInvalidName_ShouldThrowArgumentException(
        string? newName)
    {
        Category category = CreateCategory();

        string originalName = category.Name;

        Assert.Throws<ArgumentException>(() =>
            category.Rename(newName!));

        Assert.Equal(originalName, category.Name);
    }

    // -----------------------------
    // Activate / Deactivate Tests
    // -----------------------------

    [Fact]
    public void Deactivate_ShouldSetIsActiveToFalse()
    {
        Category category = CreateCategory();

        Assert.True(category.IsActive);

        category.Deactivate();

        Assert.False(category.IsActive);
    }

    [Fact]
    public void Activate_ShouldSetIsActiveToTrue()
    {
        Category category = CreateCategory();

        category.Deactivate();

        Assert.False(category.IsActive);

        category.Activate();

        Assert.True(category.IsActive);
    }

    [Fact]
    public void Deactivate_CalledMultipleTimes_ShouldRemainInactive()
    {
        Category category = CreateCategory();

        category.Deactivate();
        category.Deactivate();
        category.Deactivate();

        Assert.False(category.IsActive);
    }

    [Fact]
    public void Activate_CalledMultipleTimes_ShouldRemainActive()
    {
        Category category = CreateCategory();

        category.Deactivate();

        category.Activate();
        category.Activate();
        category.Activate();

        Assert.True(category.IsActive);
    }

    // -----------------------------
    // Equality Tests
    // -----------------------------

    [Fact]
    public void Equals_WithSameObject_ShouldReturnTrue()
    {
        Category category = CreateCategory();

        Assert.True(category.Equals(category));
    }

    [Fact]
    public void Equals_WithDifferentCategories_ShouldReturnFalse()
    {
        Category category1 = CreateCategory();
        Category category2 = CreateCategory();

        Assert.NotEqual(category1.Id, category2.Id);
        Assert.False(category1.Equals(category2));
    }

    [Fact]
    public void Equals_WithNull_ShouldReturnFalse()
    {
        Category category = CreateCategory();

        Assert.False(category.Equals((Category?)null));
    }

    [Fact]
    public void Equals_WithNullObject_ShouldReturnFalse()
    {
        Category category = CreateCategory();

        Assert.False(category.Equals((object?)null));
    }

    [Fact]
    public void Equals_WithDifferentObjectType_ShouldReturnFalse()
    {
        Category category = CreateCategory();

        object other = new object();

        Assert.False(category.Equals(other));
    }

    // -----------------------------
    // GetHashCode Tests
    // -----------------------------

    [Fact]
    public void GetHashCode_ShouldRemainUnchanged_WhenCategoryPropertiesChange()
    {
        Category category = CreateCategory();

        int originalHashCode = category.GetHashCode();

        category.Rename("Electronic Components");
        category.Deactivate();
        category.Activate();

        int updatedHashCode = category.GetHashCode();

        Assert.Equal(originalHashCode, updatedHashCode);
    }
    
    
    [Fact]
    public void UpdateDescription_WithValidDescription_ShouldUpdateDescription()
    {
        // Arrange
        Category category = CreateCategory();

        // Act
        category.UpdateDescription(" Electronic components ");

        // Assert
        Assert.Equal("Electronic components", category.Description);
    }
    
    
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void UpdateDescription_WithNullOrWhitespace_ShouldSetDescriptionToNull(
        string? newDescription)
    {
        // Arrange
        Category category = CreateCategory();

        // Act
        category.UpdateDescription(newDescription);

        // Assert
        Assert.Null(category.Description);
    }
}
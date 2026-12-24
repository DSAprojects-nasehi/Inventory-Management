namespace InventoryManagement.Application.Exceptions;

public sealed class DuplicateCategoryNameException : Exception
{
    public string CategoryName { get; }

    public DuplicateCategoryNameException(string categoryName)
        : base($"A category with name '{categoryName}' already exists.")
    {
        CategoryName = categoryName;
    }
}
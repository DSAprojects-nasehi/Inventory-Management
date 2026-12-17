namespace InventoryManagement.Application.Exceptions;

public sealed class InactiveCategoryException : Exception
{
    public Guid CategoryId { get; }

    public InactiveCategoryException(Guid categoryId)
        : base($"Category with ID '{categoryId}' is inactive.")
    {
        CategoryId = categoryId;
    }
}
public sealed class CategoryNotFoundException : Exception
{
    public Guid CategoryId { get; }

    public CategoryNotFoundException(Guid categoryId)
        : base($"Category with ID '{categoryId}' was not found.")
    {
        CategoryId = categoryId;
    }
}
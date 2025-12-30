namespace Domain;
public interface ICategoryService
{
    public void AddCategory(Category category);
    public List<Category> GetCategories();
    public Category? GetCategoryById(int categoryId);
    public string? UpdateCategory(int categoryId,string newName);
    public string? DeleteCategory(int categoryId);
}
namespace Domain.Models;

public interface ICategoryRepository
{
    public void AddCategory(Category category);
    public void UpdateCategory(Category category);
    public void DeleteCategory(int Id);
    public Category GetCategoryById(int Id);
    public List<Category> GetAllCategories();
}

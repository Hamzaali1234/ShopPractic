using Dapper;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    public void AddCategory(Category category)
    {
        using var connection = Database.Connection();
        connection.Open();
        var sql = "insert into categories(name) values(@name)";
        connection.Execute(sql, new {category.Name});
    }
    public void DeleteCategory(int id)
    {
        using var connection = Database.Connection();
        connection.Open();
        var sql = "delete from categories where id=@id";
        connection.Execute(sql, new {id});
    }

    public List<Category> GetAllCategories()
    {
        throw new NotImplementedException();
    }


    public List<Category> GetCategories()
    {
        using var conn = Database.Connection();
        conn.Open();
        var sql = "select * from categories";
        var categories = conn.Query<Category>(sql).ToList();
        return categories;
    }

    public Category GetCategory(int id)
    {
        using var conn = Database.Connection();
        conn.Open();
        var sql = "select * from categories where id=@id";
        var category = conn.QueryFirstOrDefault(sql, new {id});
        return category!;
    }

    public Category GetCategoryById(int Id)
    {
        throw new NotImplementedException();
    }


    public void UpdateCategory(Category category)
    {
        using var conn = Database.Connection();
        conn.Open();
        var sql = "update categories set name=@name where id=@id";
        conn.Execute(sql, category);
    }

}

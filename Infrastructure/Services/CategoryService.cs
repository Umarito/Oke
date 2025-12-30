using Dapper;
using Domain;
using Microsoft.VisualBasic;
using Npgsql;
namespace Infrastructure;
public class CategoryService : ApplicationDB_
{
    public void AddCategory(Category category)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        var query = "insert into categories(name) values(@name)";
        conn.Execute(query,new {name = category.Name});
    }
    public List<Category> GetCategories()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        string sql = "select * from categories";
        return conn.Query<Category>(sql).ToList();
    }
    public Category? GetCategoryById(int categoryId)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        string sql = "select * from categories where id = @id";
        return conn.QueryFirstOrDefault<Category>(sql, new {id = categoryId});
    }
    public string? UpdateCategory(int categoryId,string newName)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        string sql = "update categories set name = @name where id = @id";
        var res = conn.Execute(sql,new{name = newName,id = categoryId});
        return res==0?"Couldn't update category":"Category was updated successfully";
    }
    public string? DeleteCategory(int categoryId)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        string sql = "delete from categories where id = @id";
        var res = conn.Execute(sql,new{id = categoryId});
        return res==0?"Couldn't delete category":"Category was deleted successfully";
    }
}
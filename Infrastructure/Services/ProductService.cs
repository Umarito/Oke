using Domain;
using Dapper;
using Npgsql;
namespace Infrastructure;
public class ProductService : ApplicationDB_
{
    public void AddProduct(Product product)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        var query = "insert into products(name,description,price,category_id) values(@name,@des,@price,@c_id)";
        conn.Execute(query,new {name = product.Name,des = product.Description,c_id = product.Category_id,price = product.Price});
    }
    public List<Product> GetProducts()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        string sql = "select * from products";
        return conn.Query<Product>(sql).ToList();
    }
    public Product? GetProductById(int productId)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        string sql = "select * from products where id = @id";
        return conn.QueryFirstOrDefault<Product>(sql, new {id = productId});
    }
    public string? UpdateProduct(int ProductId,decimal newPrice)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        string sql = "update products set price = @price where id = @id";
        var res = conn.Execute(sql,new{price = newPrice,id = ProductId});
        return res==0?"Couldn't update product":"Product was updated successfully";
    }
    public string? DeleteProduct(int productId)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        string sql = "delete from products where id = @id";
        var res = conn.Execute(sql,new{id = productId});
        return res==0?"Couldn't delete product":"Product was deleted successfully";
    }
}
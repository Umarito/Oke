using Domain;
using Dapper;
using Npgsql;

namespace Infrastructure;

public class OrderService : ApplicationDB_,IOrderService
{
    public void AddOrder(Order order)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        var query = "insert into orders(product_id) values(@p_id)";
        conn.Execute(query, new {p_id = order.Product_id});
    }

    public List<Order> GetOrders()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        string sql = "select * from orders";
        return conn.Query<Order>(sql).ToList();
    }

    public Order? GetOrderById(int orderId)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        string sql = "select * from orders where id = @id";
        return conn.QueryFirstOrDefault<Order>(sql, new { id = orderId });
    }

    public string? UpdateOrder(int orderId, int productId)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        string sql = "update orders set product_id = @pId where id = @id";
        var res = conn.Execute(sql, new { pId = productId, id = orderId });
        return res == 0 ? "Couldn't update order" : "Order was updated successfully";
    }

    public string? DeleteOrder(int orderId)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        string sql = "delete from orders where id = @id";
        var res = conn.Execute(sql, new { id = orderId });
        return res == 0 ? "Couldn't delete order" : "Order was deleted successfully";
    }
}

using Domain;
using Dapper;
using Npgsql;

namespace Infrastructure;

public class OrderItemService : ApplicationDB_,IOrderItemService
{
    public void AddOrderItem(OrderItem order)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        var query = "insert into order_items(product_id,order_id,amount) values(@p_id,@o_id,@amount)";
        conn.Execute(query, new {p_id = order.Product_id,o_id = order.Order_id,amount = order.Amount});
    }

    public List<OrderItem> GetOrderItems()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        string sql = "select * from order_items";
        return conn.Query<OrderItem>(sql).ToList();
    }

    public OrderItem? GetOrderItemById(int orderId)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        string sql = "select * from order_items where id = @id";
        return conn.QueryFirstOrDefault<OrderItem>(sql, new { id = orderId });
    }

    public string? UpdateOrderItem(int orderId, int productId)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        string sql = "update order_items set product_id = @pId where id = @id";
        var res = conn.Execute(sql, new { pId = productId, id = orderId });
        return res == 0 ? "Couldn't update order" : "Order was updated successfully";
    }

    public string? DeleteOrderItem(int orderId)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        string sql = "delete from order_items where id = @id";
        var res = conn.Execute(sql, new { id = orderId });
        return res == 0 ? "Couldn't delete order" : "Order was deleted successfully";
    }
}

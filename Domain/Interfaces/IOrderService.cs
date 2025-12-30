namespace Domain;
public interface IOrderService
{
    public void AddOrder(Order order);
    public List<Order> GetOrders();
    public Order? GetOrderById(int orderId);
    public string? UpdateOrder(int orderId, int productId);
    public string? DeleteOrder(int orderId);
}
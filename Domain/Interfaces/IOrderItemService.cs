namespace Domain;
public interface IOrderItemService
{
    public void AddOrderItem(OrderItem order);
    public List<OrderItem> GetOrderItems();
    public OrderItem? GetOrderItemById(int orderId);
    public string? UpdateOrderItem(int orderId, int productId);
    public string? DeleteOrderItem(int orderId);
}
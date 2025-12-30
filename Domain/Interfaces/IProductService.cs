namespace Domain;
public interface IProductService
{
    public void AddProduct(Product product);
    public List<Product> GetProducts();
    public Product? GetProductById(int productId);
    public string? UpdateProduct(int ProductId,decimal newPrice);
    public string? DeleteProduct(int productId);
}
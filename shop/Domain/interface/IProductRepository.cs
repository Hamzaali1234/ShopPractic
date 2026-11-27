namespace Domain.Models;

public interface IProductRepository
{
    void AddProduct(Product product);
    void UpdateProduct(Product product);
    void DeleteProduct(int Id);
    Product GetProductById(int Id);
    List<Product> GetAllProducts();
}

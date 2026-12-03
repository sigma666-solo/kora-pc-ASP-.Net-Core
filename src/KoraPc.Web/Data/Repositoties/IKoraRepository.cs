using KoraPc.Web.Models;

namespace KoraPc.Web.Data.Repositories;

public interface IKoraRepository
{

     Task<List<Product>> GetProductAsync(List<int> productIds);
    Task<List<Category>> GetCategoriesAsync();
    Task<List<Product>> GetProductsByCategoryAsync(int categoryId);
    Task<Product?> GetProductAsync(int productId);
    Task<List<Product>> SearchProductsAsync(string query);
    Task<Product> AddProductAsync(Product product);
    Task UpdateProductAsync(Product product);
    Task<bool> DeleteProductAsync(Product product);
}
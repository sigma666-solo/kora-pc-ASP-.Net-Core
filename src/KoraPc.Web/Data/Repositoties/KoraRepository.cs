using KoraPc.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace KoraPc.Web.Data.Repositories;

public class KoraRepository : IKoraRepository
{
    private readonly KoraDbContext _context;

    public KoraRepository(KoraDbContext context)
    {
        _context = context;
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        return await _context.Categories
            .AsNoTracking()
            .OrderBy(category => category.SortOrder)
            .ToListAsync();
    }

    public async Task<List<Product>> GetProductsByCategoryAsync(int categoryId)
    {
        return await _context.Products
            .AsNoTracking()
            .Where(product => product.CategoryId == categoryId)
            .OrderBy(product => product.Name)
            .ToListAsync();
    }

    public async Task<Product?> GetProductAsync(int productId)
    {
        return await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(product => product.Id == productId);
    }


    public async Task<List<Product>> GetProductAsync(List<int> productIds)
    {
        return await _context.Products
            .AsNoTracking()
            .Where(x=> productIds.Contains(x.Id))
            .ToListAsync();
    }

    public async Task<List<Product>> SearchProductsAsync (string searchQuery)
    {
        var query = _context.Products.AsNoTracking();

        if(!string.IsNullOrWhiteSpace(searchQuery))
        {
            var pattern = $"%{searchQuery.Trim()}%";

            query = query.Where(product => EF.Functions.ILike(product.Name, pattern) ||
                                       EF.Functions.ILike(product.Brand, pattern) ||
                                       EF.Functions.ILike(product.Description, pattern));
        }

        return await query
            .OrderBy(product=>product.Name)
            .ToListAsync();
    }

    public async Task<Product> AddProductAsync(Product product)
    {
        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task UpdateProductAsync (Product product)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteProductAsync(Product product)
    {
        _context.Products.Remove(product);
        return await _context.SaveChangesAsync()>0;
    }

}

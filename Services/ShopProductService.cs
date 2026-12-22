using ShopApi.Database;
using ShopApi.Dtos;
using ShopApi.Interfaces;

namespace ShopApi.Services;

public class ShopProductService : IShopProductService
{
    private readonly ShopDbContext _db;

    public ShopProductService(ShopDbContext db)
    {
        _db = db;
    }

    public List<ProductDto> GetProductsByShop(int shopId)
    {
        return _db.Products.Where(p => p.ShopId == shopId).Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            Currency = p.Currency
        }).ToList();
    }

    public bool IsProductInShop(int shopId, int productId)
    {
        return _db.Products.Any(p => p.Id == productId && p.ShopId == shopId);
    }

    public void AddProductToShop(int shopId, int productId)
    {
        var product = _db.Products.Find(productId);
        if (product == null)
        {
            throw new InvalidOperationException($"No product found with ID '{productId}'.");
        }

        product.ShopId = shopId;
        _db.SaveChanges();
    }

    public void RemoveProductFromShop(int shopId, int productId)
    {
        var product = _db.Products.FirstOrDefault(p => p.Id == productId && p.ShopId == shopId);
        if (product != null)
        {
            product.ShopId = null;
            _db.SaveChanges();
        }
    }
}

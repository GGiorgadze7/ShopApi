using ShopApi.Dtos;

namespace ShopApi.Interfaces;

public interface IShopProductService
{
    List<ProductDto> GetProductsByShop(int shopId);
    bool IsProductInShop(int shopId, int productId);
    void AddProductToShop(int shopId, int productId);
    void RemoveProductFromShop(int shopId, int productId);
}

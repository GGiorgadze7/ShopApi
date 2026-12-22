using Microsoft.AspNetCore.Mvc;
using ShopApi.Interfaces;

namespace ShopApi.Controllers;

[Route("api/shop/{shopId}/products")]
[ApiController]
public class ShopProductsController : ControllerBase
{
    private readonly IShopProductService _shopProductService;
    private readonly IShopService _shopService;
    private readonly IProductService _productService;

    public ShopProductsController(
        IShopProductService shopProductService,
        IShopService shopService,
        IProductService productService)
    {
        _shopProductService = shopProductService;
        _shopService = shopService;
        _productService = productService;
    }

    // Returns an empty list when the shop exists but has no products.
    [HttpGet]
    public IActionResult GetAll(int shopId)
    {
        try
        {
            if (_shopService.GetShopById(shopId) == null)
            {
                return NotFound("no shop found");
            }

            return Ok(_shopProductService.GetProductsByShop(shopId));
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    // A product belongs to one shop, so this moves it if it is already in another.
    [HttpPut("{productId}")]
    public IActionResult AddProductToShop(int shopId, int productId)
    {
        try
        {
            if (_shopService.GetShopById(shopId) == null)
            {
                return NotFound("no shop found");
            }

            if (_productService.GetProductById(productId) == null)
            {
                return NotFound("no product found");
            }

            _shopProductService.AddProductToShop(shopId, productId);
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    // Only detaches the product from the shop; the product itself is not deleted.
    [HttpDelete("{productId}")]
    public IActionResult RemoveProductFromShop(int shopId, int productId)
    {
        try
        {
            if (!_shopProductService.IsProductInShop(shopId, productId))
            {
                return NotFound("no product found in this shop");
            }

            _shopProductService.RemoveProductFromShop(shopId, productId);
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}

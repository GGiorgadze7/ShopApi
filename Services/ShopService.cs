using Microsoft.EntityFrameworkCore;
using ShopApi.Database;
using ShopApi.Dtos;
using ShopApi.Interfaces;

namespace ShopApi.Services
{
    public class ShopService : IShopService
    {
        private readonly ShopDbContext _db;

        public ShopService(ShopDbContext db)
        {
            _db = db;
        }
        public void AddShop(ShopDto shop)
        {
            var existingShop = _db.Shops.FirstOrDefault(s => s.Name == shop.Name);
            if (existingShop != null)
            {
                throw new InvalidOperationException($"A shop with the name '{shop.Name}' already exists.");
            }
            _db.Shops.Add(new Models.ShopModel
            {
                Address = shop.Address,
                ContactPhone = shop.ContactPhone,
                Name = shop.Name,
            });
            _db.SaveChanges();
        }

        public void DeleteShop(int id)
        {
            // Products are loaded so EF clears their ShopId; otherwise the foreign key blocks the delete.
            var shop = _db.Shops.Include(s => s.Products).FirstOrDefault(s => s.Id == id);
            if (shop != null)
            {
                _db.Shops.Remove(shop);
                _db.SaveChanges();
            }
        }

        public List<ShopDto> GetAllShops()
        {
            return _db.Shops.Select(s => new ShopDto
            {
                Id = s.Id,
                Name = s.Name,
                Address = s.Address,
                ContactPhone = s.ContactPhone
            }).ToList();
        }

        public ShopDto? GetShopById(int id)
        {
            return _db.Shops.Where(s => s.Id == id).Select(s => new ShopDto
            {
                Id = s.Id,
                Name = s.Name,
                Address = s.Address,
                ContactPhone = s.ContactPhone
            }).FirstOrDefault();
        }

        public void UpdateShop(int id, ShopDto shop)
        {
            var existingShop = _db.Shops.Find(id);
            if (existingShop != null)
            {
                existingShop.Name = shop.Name;
                existingShop.Address = shop.Address;
                existingShop.ContactPhone = shop.ContactPhone;
                _db.SaveChanges();
            }
        }
    }
}

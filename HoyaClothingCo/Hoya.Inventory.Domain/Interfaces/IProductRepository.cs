using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hoya.Inventory.Domain.DTO;
using Hoya.Inventory.Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace Hoya.Inventory.Domain.Interfaces
{
    public interface IProductRepository
    {
        Task AddAsync(Product product);
        Task<List<Product>> GetAllAsync();
        Task<Product> GetProductByIdAsync(string id);
        Task<bool> IsExist(string name,string code);
        Task UpdateAsync(Product product, string id);
        Task<List<string>> SaveImagesAsync(string productId,List<IFormFile> files);
        Task<string> DeleteImageAsync(string productId,string imageUrl);
        Task<ProductDto> GetShopProductAsync(string id);
        Task<List<ProductDto>> GetAllShopProductsAsync();
    }
}

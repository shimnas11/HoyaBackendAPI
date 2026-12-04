using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Hoya.Inventory.Domain.Configurations;
using Hoya.Inventory.Domain.DTO;
using Hoya.Inventory.Domain.Entities;
using Hoya.Inventory.Domain.Interfaces;
using Hoya.Inventory.Infrastructure.Mongo;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Hoya.Inventory.Infrastructure.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly IMongoCollection<Product> _collection;
        private readonly IWebHostEnvironment _environment;

        private static readonly string[] AllowedExtensions =
        {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    };
        private string webRootPath = null;
        private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB
        public ProductRepository(MongoDbContext context, IOptions<MongoDbSettings> settings,
            IWebHostEnvironment environment)
        {
            _collection = context.Database
                .GetCollection<Product>("Products");
            _environment = environment;
            webRootPath = _environment.WebRootPath
                  ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            if (string.IsNullOrWhiteSpace(webRootPath))
            {
                webRootPath = Path.Combine(
                    _environment.ContentRootPath,
                    "wwwroot"
                );
            }
        }

        public async Task AddAsync(Product product)
        {
            await _collection.InsertOneAsync(product);
        }

        public Task<string> DeleteImageAsync(string productId, string imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
                return Task.FromResult(string.Empty);

            var fileName =
                Path.GetFileName(imageUrl);
            var webRootPath = _environment.WebRootPath;
            if (string.IsNullOrEmpty(webRootPath))
            {
                webRootPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot"
                );
            }

            var filePath = Path.Combine(
               webRootPath,
                "images",
                "products",
                productId,
                fileName);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            return Task.FromResult("File deleted successfully");

        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _collection.Find(x => x.IsActive && !x.IsDeleted).ToListAsync();
        }

        public async Task<Product> GetProductByIdAsync(string id)
        {
            return await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
        }

        //public async Task<ProductDto> GetShopProductAsync(string id)
        //{
        //    var product = await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
        //    if (product != null)
        //    {


        //        var productDto = new ProductDto
        //        {
        //            Id = product.Id,
        //            Name = product.Name,
        //            Code = product.Code,
        //            Description = product.Description,
        //            SellingPrice = product.SellingPrice,
        //            Sizes = product.Sizes.ToList().Select(x => new ProductSizeDto
        //            {
        //                Size = x.Size,
        //                Quantity = x.Quantity
        //            }).ToList(),
        //            Images = product.Images.Select(x => new ProductImageDto
        //            {
        //                ImageUrl = (x.ImageUrl),
        //                IsPrimary = x.IsPrimary,
        //                SortOrder = x.SortOrder
        //            }).ToList()
        //        };
        //        return productDto;
        //    }
        //    else
        //    {
        //        return null;
        //    }
        //}

        public async Task<bool> IsExist(string name, string code)
        {
            return await _collection
                 .Find(x => x.Code.ToLower() == code.ToLower())
                    .AnyAsync();
        }

        public async Task<List<string>> SaveImagesAsync(string productId, List<IFormFile> files)
        {
            var result = new List<string>();

            if (files == null || files.Count == 0)
                return result;


            var uploadPath = Path.Combine(
                webRootPath,
                "images",
                "products",
                productId
            );

            Directory.CreateDirectory(uploadPath);


            foreach (var file in files)
            {
                if (file.Length == 0)
                    continue;

                if (file.Length > MaxFileSize)
                {
                    throw new InvalidOperationException(
                        $"Image '{file.FileName}' exceeds the maximum size of 5 MB.");
                }

                var extension =
                    Path.GetExtension(file.FileName).ToLowerInvariant();

                if (!AllowedExtensions.Contains(extension))
                {
                    throw new InvalidOperationException(
                        $"Image type '{extension}' is not supported.");
                }

                var fileName =
                    $"{Guid.NewGuid():N}{extension}";

                var filePath = Path.Combine(
                    uploadPath,
                    fileName);


                await using var stream =
                    new FileStream(
                        filePath,
                        FileMode.Create);

                await file.CopyToAsync(stream);

                var imageUrl =
                    $"/images/products/{productId}/{fileName}";

                result.Add(imageUrl);
            }

            return result;
        }

        public async Task UpdateAsync(Product product, string id)
        {
            var filter = Builders<Product>.Filter.Eq(x => x.Id, id);

            await _collection.ReplaceOneAsync(filter, product);
        }

        //public async Task<List<ProductDto>> GetAllShopProductsAsync()
        //{
        //    var productDtos = new List<ProductDto>();
        //    var results = await _collection.Find(x => x.IsActive && !x.IsDeleted)
        //        .ToListAsync();
        //    foreach (var item in results)
        //    {
        //        if (item.Sizes.Count > 0)
        //        {
        //            return productDtos = results.Select(product => new ProductDto
        //            {
        //                Id = product.Id,
        //                Name = product.Name,
        //                Code = product.Code,
        //                Description = product.Description,
        //                SellingPrice = product.SellingPrice,
        //                Sizes = product.Sizes.ToList().Select(x => new ProductSizeDto
        //                {
        //                    Size = x.Size,
        //                    Quantity = x.Quantity
        //                }).ToList(),
        //                Images = product.Images.Select(x => new ProductImageDto
        //                {
        //                    ImageUrl = (x.ImageUrl),
        //                    IsPrimary = x.IsPrimary,
        //                    SortOrder = x.SortOrder
        //                }).ToList()
        //            }).ToList();
        //        }
        //    }
        //    return productDtos;
        //}
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Hoya.Inventory.Domain.DTO
{
    public class ProductImageDto
    {
        public string Id { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        public bool IsPrimary { get; set; }

        public int SortOrder { get; set; }
    }
    public class ProductDto
    {
        public string Id { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public string Color { get; set; } = string.Empty;

        public decimal Cost { get; set; }

        public decimal SellingPrice { get; set; }

        public List<ProductSizeDto> Sizes { get; set; } = new();

        public int TotalQuantity { get; set; }

        public List<ProductImageDto> Images { get; set; } = new();

        public bool IsActive { get; set; }
    }
    public class ProductSizeDto
    {
        public string Size { get;  set; }
        public int Quantity { get;  set; }

    }

    public class UploadProductImagesRequest
    {
        public List<IFormFile> Images { get; set; } = new();
    }
}

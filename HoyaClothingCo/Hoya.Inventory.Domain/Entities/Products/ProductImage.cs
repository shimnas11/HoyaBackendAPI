namespace Hoya.Inventory.Domain.Entities
{
    public class ProductImage :AggregateRoot
    {
        public ProductImage(string imageUrl,bool isPrimary,int sortOrder)
        {
            Id = Guid.NewGuid().ToString();
            ImageUrl = imageUrl;
            IsPrimary = isPrimary;
            SortOrder = sortOrder;
        }
        public string ImageUrl { get; private set; } = string.Empty;

        public bool IsPrimary { get; private set; }

        public int SortOrder { get; private set; }

    }
}
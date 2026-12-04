using System.Drawing;
using System.Xml.Linq;
using Hoya.Inventory.Domain.Entities;
using Hoya.Inventory.Domain.Enums;
using Hoya.Inventory.Domain.Interfaces;
using MediatR;

namespace Hoya.Inventory.Application.BusinessLogic.Products
{
    public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, string>
    {
        private readonly IProductRepository _repo;

        public UpdateProductHandler(IProductRepository repo)
        {
            _repo = repo;
        }

        public async Task<string> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _repo.GetProductByIdAsync(request.Id);

            if (product == null)
                return null;

            // 2️⃣ Prepare sizes
            var sizes = new List<ProductSize>();

            foreach (var item in request.sizes)
            {
                sizes.Add(new Domain.Entities.ProductSize(item.size, item.quantity));
            }
            if (product.Sizes?.Count > 0)
            {
                var ids = sizes.Select(x => x.Size).ToList();

               var productsToDelete = product.Sizes.ToList().Where(x => !ids.Contains(x.Size)).ToList();
                foreach (var item in productsToDelete)
                {
                    product.RemoveSize(item.Size);
                }
            }
            product.UpdateAdditionalType(
               Enum.Parse<MaterialType>(request.materialType),
               Enum.Parse<SetType>(request.setType),
               Enum.Parse<WorkType>(request.workType));
            // 3️⃣ Update product fields
            product.UpdateDetails(request.name, request.code,request.color, request.cost, request.sellingPrice);

            // 4️⃣ Update sizes / quantity
            product.UpdateSizes(sizes);
            product.SetDescription(request.description);
            // 5️⃣ Save changes
            await _repo.UpdateAsync(product, request.Id);

            return product.Id;
        }

       


    }
}

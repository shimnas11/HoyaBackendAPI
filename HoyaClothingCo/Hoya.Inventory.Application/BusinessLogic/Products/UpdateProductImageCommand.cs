//using Hoya.Inventory.Domain.Entities;
//using Hoya.Inventory.Domain.Interfaces;
//using MediatR;
//using Microsoft.AspNetCore.Http;

//namespace Hoya.Inventory.Application.BusinessLogic.Products
//{
//    public record UpdateProductImageCommand(string id, List<IFormFile> images) : IRequest<string>;
//    public class UpdateProductImageCommandHandler : IRequestHandler<UpdateProductImageCommand, string>
//    {
//        private readonly IProductRepository _repo;

//        public UpdateProductImageCommandHandler(IProductRepository repo)
//        {
//            _repo = repo;
//        }

//        public async Task<string> Handle(UpdateProductImageCommand request, CancellationToken cancellationToken)
//        {
//            var product =
//                await _repo.GetProductByIdAsync(request.id);

//            if (product == null)
//            {
//                return null;
//            }

           
//                var imageUrls =
//                    await _repo.SaveImagesAsync(
//                        request.id,
//                        request.images);

//                var startingSortOrder =
//                    product.Images.Count == 0
//                        ? 1
//                        : product.Images.Max(x => x.SortOrder) + 1;
//            var images = new List<ProductImage>();
//            for (var i = 0; i < imageUrls.Count; i++)
//                {


//                images.Add(new ProductImage(
//                           imageUrls[i],
//                             product.Images.Count == 0 && i == 0,
//                           startingSortOrder + i
//                        ));
//                }
//                product.AddImages(images);

//            await _repo.UpdateAsync(product, request.id);

//                return "Images uploaded successfully.";
//            }
//    }
//}

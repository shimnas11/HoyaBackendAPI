using Hoya.Inventory.Application.BusinessLogic.Masters;
using Hoya.Inventory.Application.BusinessLogic.Products;
using Hoya.Inventory.Application.DTOs;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hoya.Inventory.API.Controllers
{
    [ApiController]
    [Route("api/Products")]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductRequestDto request)
        {

            var command = request.Adapt<CreateProductCommand>();

            var id = await _mediator.Send(command);
            return Ok(id);
            
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _mediator.Send(new GetProductQuery());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var result = await _mediator.Send(new GetProductByIdQuery(id));
            return Ok(result);
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(string id,[FromBody] ProductUpdateRequestDto request)
        {
            var command = request.Adapt<UpdateProductCommand>();
            
            var response = await _mediator.Send(command);
            return Ok(response);

        }

       // [HttpPost("{productId}/images")]
       // [RequestSizeLimit(30 * 1024 * 1024)]
       // public async Task<IActionResult> UploadImages(
       //string productId,
       //[FromForm] UploadProductImagesRequest request)
       // {
       //     if (request.Images == null ||
       //         request.Images.Count == 0)
       //     {
       //         return BadRequest(new
       //         {
       //             message = "Please select at least one image."
       //         });
       //     }

       //     var command = new UpdateProductImageCommand(
       //         productId,
       //         request.Images);

       //     var result = await _mediator.Send(command);
       //     if (result == null)
       //     {
       //         return NotFound(new
       //         {
       //             message = "Product not found."
       //         });
       //     }
       //     return Ok(result);



       // }


        //[AllowAnonymous]
        //[HttpGet("GetShopProducts")]
        //public async Task<IActionResult> GetShopProducts()
        //{
        //    var result = await _mediator.Send(new GetShopProductsQuery());

        //    return Ok(result);
        //}

        //[AllowAnonymous]
        //[HttpGet("GetShopProductById/{id}")]
        //public async Task<IActionResult> GetShopProductById(string id)
        //{
        //    var result = await _mediator.Send(new GetShopProductByIdQuery(id));

        //    return Ok(result);
        //}
    }

    

    
}

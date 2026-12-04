using Hoya.Inventory.Application.BusinessLogic.Masters;
using Hoya.Inventory.Application.BusinessLogic.Products;
using Hoya.Inventory.Application.DTOs;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hoya.Inventory.API.Controllers
{
    [Route("api/Masters")]
    [ApiController]
    [Authorize]
    public class MastersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MastersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("Catagory")]
        public async Task<IActionResult> Create([FromBody] CategoryCreateDTO request)
        {

            var command = request.Adapt<CreateCategoryCommand>();

            var id = await _mediator.Send(command);
            return Ok(id);

        }

        [HttpGet("Catagory")]
        public async Task<IActionResult> Get()
        {
            var result = await _mediator.Send(new GetProductQuery());
            return Ok(result);
        }

        [HttpPost("AdditionalExpenses")]
        public async Task<IActionResult> AdditionalExpenses([FromBody] CreateAdditionalExpenseDTO request)
        {

            var command = request.Adapt<CreateAdditionalExpenseCommand>();

            var id = await _mediator.Send(command);
            return Ok(id);

        }

        [HttpGet("GetAdditionalExpenses")]
        public async Task<IActionResult> GetAdditionalExpenses()
        {
            return Ok(await _mediator.Send(new GetAdditionalExpenseQuery()));
        }

        [HttpGet("GetMasterList")]
        public async Task<IActionResult> GetMasterList()
        {
            return Ok(await _mediator.Send(new GetMasterQuery()));
        }
    }
}

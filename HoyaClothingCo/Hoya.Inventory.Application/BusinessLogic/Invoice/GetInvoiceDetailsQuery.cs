using Hoya.Inventory.Domain.DTO;
using MediatR;


namespace Hoya.Inventory.Application.BusinessLogic
{
    public record GetInvoiceDetailsQuery(string id) : IRequest<InvoiceDetailDto>;

}

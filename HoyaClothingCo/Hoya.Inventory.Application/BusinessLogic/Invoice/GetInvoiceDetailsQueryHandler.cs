
using Hoya.Inventory.Domain.DTO;
using Hoya.Inventory.Domain.Interfaces;
using MediatR;

namespace Hoya.Inventory.Application.BusinessLogic.Invoice
{
    public class GetInvoiceDetailsQueryHandler : IRequestHandler<GetInvoiceDetailsQuery, InvoiceDetailDto>
    {
        private readonly IInvoiceRepository _repo;

        public GetInvoiceDetailsQueryHandler(IInvoiceRepository repo)
        {
            _repo = repo;
        }

        public Task<InvoiceDetailDto> Handle(GetInvoiceDetailsQuery request, CancellationToken cancellationToken)
        {
            return _repo.GetInvoiceByIdAsync(request.id);
        }
    }
}

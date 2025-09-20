using InvoiceSystem.Application.DTOs;
using MediatR;

namespace InvoiceSystem.Application.Queries
{
    public class GetAllInvoicesQuery : IRequest<IEnumerable<InvoiceDto>>
    {
    }
}

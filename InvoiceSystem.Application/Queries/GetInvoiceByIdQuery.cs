using InvoiceSystem.Application.DTOs;
using MediatR;

namespace InvoiceSystem.Application.Queries
{
    public class GetInvoiceByIdQuery : IRequest<InvoiceDto>
    {
        public int Id { get; set; }
    }
}

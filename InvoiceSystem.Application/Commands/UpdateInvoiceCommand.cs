using InvoiceSystem.Application.DTOs;
using MediatR;

namespace InvoiceSystem.Application.Commands
{
    public class UpdateInvoiceCommand : IRequest<InvoiceDto>
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public List<InvoiceItemDto> Items { get; set; } = new List<InvoiceItemDto>();
    }

}

using MediatR;

namespace InvoiceSystem.Application.Commands
{
    public class DeleteInvoiceCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}

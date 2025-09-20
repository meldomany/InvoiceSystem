using InvoiceSystem.Application.Commands;
using InvoiceSystem.Core.Interfaces;
using MediatR;

namespace InvoiceSystem.Application.Handlers
{
    public class DeleteInvoiceCommandHandler : IRequestHandler<DeleteInvoiceCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteInvoiceCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteInvoiceCommand request, CancellationToken cancellationToken)
        {
            var invoice = await _unitOfWork.Invoices.GetInvoiceWithItemsAsync(request.Id);
            if (invoice == null)
                return false;

            try
            {
                _unitOfWork.BeginTransaction();
                _unitOfWork.Invoices.Delete(invoice);
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();
                return true;
            }
            catch
            {
                _unitOfWork.RollbackTransaction();
                throw;
            }
        }
    }

}

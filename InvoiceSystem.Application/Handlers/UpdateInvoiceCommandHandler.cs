using AutoMapper;
using InvoiceSystem.Application.Commands;
using InvoiceSystem.Application.DTOs;
using InvoiceSystem.Core.Entities;
using InvoiceSystem.Core.Interfaces;
using MediatR;

namespace InvoiceSystem.Application.Handlers
{
    public class UpdateInvoiceCommandHandler : IRequestHandler<UpdateInvoiceCommand, InvoiceDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateInvoiceCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<InvoiceDto> Handle(UpdateInvoiceCommand request, CancellationToken cancellationToken)
        {
            var invoiceDetails = await _unitOfWork.Invoices.GetInvoiceWithItemsAsync(request.Id);
            if (invoiceDetails == null)
                return null;

            invoiceDetails.Items.Clear();

            _mapper.Map(request, invoiceDetails);

            invoiceDetails.TotalAmount = invoiceDetails.Items.Sum(i => i.TotalPrice);

            try
            {
                _unitOfWork.BeginTransaction();
                _unitOfWork.Invoices.Update(invoiceDetails);
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();

                return _mapper.Map<InvoiceDto>(invoiceDetails);
            }
            catch
            {
                _unitOfWork.RollbackTransaction();
                throw;
            }
        }
    }

}

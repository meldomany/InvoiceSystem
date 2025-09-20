using AutoMapper;
using InvoiceSystem.Application.Commands;
using InvoiceSystem.Application.DTOs;
using InvoiceSystem.Core.Entities;
using InvoiceSystem.Core.Interfaces;
using MediatR;

namespace InvoiceSystem.Application.Handlers
{
    public class CreateInvoiceCommandHandler : IRequestHandler<CreateInvoiceCommand, InvoiceDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateInvoiceCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<InvoiceDto> Handle(CreateInvoiceCommand request, CancellationToken cancellationToken)
        {
            var invoice = _mapper.Map<Invoice>(request);

            invoice.TotalAmount = invoice.Items.Sum(i => i.TotalPrice);

            try
            {
                _unitOfWork.BeginTransaction();
                await _unitOfWork.Invoices.AddAsync(invoice);
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();

                return _mapper.Map<InvoiceDto>(invoice);
            }
            catch
            {
                _unitOfWork.RollbackTransaction();
                throw;
            }
        }
    }

}

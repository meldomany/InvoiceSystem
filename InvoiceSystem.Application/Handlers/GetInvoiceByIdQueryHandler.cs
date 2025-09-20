using AutoMapper;
using InvoiceSystem.Application.DTOs;
using InvoiceSystem.Application.Queries;
using InvoiceSystem.Core.Interfaces;
using MediatR;

namespace InvoiceSystem.Application.Handlers
{
    public class GetInvoiceByIdQueryHandler : IRequestHandler<GetInvoiceByIdQuery, InvoiceDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetInvoiceByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<InvoiceDto> Handle(GetInvoiceByIdQuery request, CancellationToken cancellationToken)
        {
            var invoice = await _unitOfWork.Invoices.GetInvoiceWithItemsAsync(request.Id);
            if (invoice == null)
                return null;

            return _mapper.Map<InvoiceDto>(invoice);
        }
    }
}

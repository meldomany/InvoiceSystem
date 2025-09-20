using AutoMapper;
using InvoiceSystem.Application.DTOs;
using InvoiceSystem.Application.Queries;
using InvoiceSystem.Core.Interfaces;
using MediatR;

namespace InvoiceSystem.Application.Handlers
{
    public class GetAllInvoicesQueryHandler : IRequestHandler<GetAllInvoicesQuery, IEnumerable<InvoiceDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllInvoicesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<InvoiceDto>> Handle(GetAllInvoicesQuery request, CancellationToken cancellationToken)
        {
            var invoices = await _unitOfWork.Invoices.GetInvoicesWithItemsAsync();
            return _mapper.Map<IEnumerable<InvoiceDto>>(invoices);
        }
    }

}

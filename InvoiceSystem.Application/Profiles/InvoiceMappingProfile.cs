using AutoMapper;
using InvoiceSystem.Application.Commands;
using InvoiceSystem.Application.DTOs;
using InvoiceSystem.Core.Entities;

namespace InvoiceSystem.Application.Profiles
{
    public class InvoiceMappingProfile : Profile
    {
        public InvoiceMappingProfile()
        {
            CreateMap<Invoice, InvoiceDto>()
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items)).ReverseMap();

            CreateMap<CreateInvoiceCommand, Invoice>()
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items));

            CreateMap<UpdateInvoiceCommand, Invoice>()
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items));

            CreateMap<InvoiceItemDto, InvoiceItem>().ReverseMap();
        }
    }
}

using AutoMapper;
using TradingCompany.Core.DTOs;
using TradingCompany.MVC.Models;

namespace TradingCompany.MVC.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<UserDto, HomeViewModel>();

        CreateMap<DeliveryOrderDto, DeliveryOrderViewModel>();

        CreateMap<OrderFilterViewModel, DeliveryOrderFilterDto>();

        CreateMap<DeliveryOrderDto, CreateWaybillViewModel>()
            .ForMember(d => d.WaybillNumber, o => o.MapFrom(s => "WB-" + s.OrderNumber))
            .ForMember(d => d.PaymentType, o => o.Ignore())
            .ForMember(d => d.DeliveryMethod, o => o.Ignore())
            .ForMember(d => d.City, o => o.Ignore())
            .ForMember(d => d.DeliveryAddress, o => o.Ignore())
            .ForMember(d => d.Notes, o => o.Ignore());

        CreateMap<CreateWaybillViewModel, CreateWaybillDto>()
            .ForMember(d => d.PaymentType, o => o.MapFrom(s => s.PaymentType ?? string.Empty))
            .ForMember(d => d.DeliveryMethod, o => o.MapFrom(s => s.DeliveryMethod ?? string.Empty));
    }
}

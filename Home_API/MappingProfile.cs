using AutoMapper;
using Azure.Identity;
using Home_API.Configuration;
using Home_API.Contracts.Models.Devices;
using Home_API.Contracts.Models.Home;
using Home_API.Contracts.Models.Rooms;
using Home_API.Data.Models;
using Microsoft.AspNetCore.Identity.Data;

namespace Home_API
{
    /// <summary>
    /// Настройки маппинга всех сущностей приложения
    /// </summary>
    public class MappingProfile : Profile
    {
        /// <summary>
        /// В конструкторе настроим соответствие сущностей при маппинге
        /// </summary>
        public MappingProfile()
        {
            CreateMap<Address, AddressInfo>();
            CreateMap<HomeOptions, InfoHomeResponse>()
                .ForMember(m => m.AddressInfo, opt => opt.MapFrom(src => src.Address));

            //Валидация запросов
            CreateMap<AddDeviceRequest, Device>()
                .ForMember(d => d.Location, opt => opt.MapFrom(r => r.RoomLocation));
            CreateMap<AddRoomRequest, Room>();
            CreateMap<Device, DeviceView>();
        }
    }
}

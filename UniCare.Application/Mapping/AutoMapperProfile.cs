using AutoMapper;
using Microsoft.AspNetCore.Identity;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniCare.Application.Dtos;
using UniCare.Domain.Entities;
using UniCare.Domain.Enums;

namespace UniCare.Application.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {




            CreateMap<MaintenanceRequest, MaintenanceRequestDTO>()
        .ForMember(dest => dest.Status,
            opt => opt.MapFrom(src => (int)src.Status))
        .ForMember(dest => dest.StatusName,
            opt => opt.MapFrom(src => GetEnumDisplayName(src.Status)))
        .ForMember(dest => dest.Images,
            opt => opt.MapFrom(src =>
                src.MaintenanceRequestImages != null
                    ? src.MaintenanceRequestImages.Select(i => i.ImageUrl).ToList()
                    : new List<string>()
            ));


            CreateMap<MaintenanceRequestDTO, MaintenanceRequest>()
      .ForMember(dest => dest.Status,
          opt => opt.MapFrom(src =>
              src.Status.HasValue
                  ? (MaintenanceRequestStatus)src.Status.Value
                  : MaintenanceRequestStatus.CustomerInitiatetherequest
          ))
      .ForMember(dest => dest.MaintenanceRequestImages, opt => opt.Ignore())
      .ForAllMembers(opt =>
          opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<Log, LogDto>()
   .ForMember(dest => dest.ChangedByUserName, opt => opt.MapFrom(src => src.User.UserName))
   .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (int)src.MaintenanceRequestStatus))
   .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => GetEnumDisplayName(src.MaintenanceRequestStatus)))
   .ForMember(dest => dest.SerialNumber, opt => opt.MapFrom(src => src.MaintenanceRequest.Device.SerialNumber))

   .ForMember(dest => dest.ProblemDescription, opt => opt.MapFrom(src => src.MaintenanceRequest.ProblemDescription))
   .ForMember(dest => dest.CreatedUserName, opt => opt.MapFrom(src => src.MaintenanceRequest.Device.Customer.UserName))
   .ForMember(dest => dest.CreatedUserCode, opt => opt.MapFrom(src => src.MaintenanceRequest.Device.Customer.UserCode));


            CreateMap<RoleDto, IdentityRole>().ReverseMap();

            CreateMap<UserDto, ApplicationUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ReverseMap()
                .ForMember(dest => dest.RoleName, opt => opt.Ignore());

            CreateMap<UserCreateDto, ApplicationUser>()
                 .ForMember(dest => dest.Id, opt => opt.Ignore())
                 .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                 .ReverseMap()
                 .ForMember(dest => dest.RoleName, opt => opt.Ignore());

            CreateMap<Setting, SettingsDto>().ReverseMap();
            CreateMap<Device, DeviceDto>().ReverseMap();
            CreateMap<CustomerAddress, CustomerAddressDto>().ReverseMap();


        }
        private static string GetEnumDisplayName(Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = (DisplayAttribute)Attribute.GetCustomAttribute(field, typeof(DisplayAttribute));
            return attribute?.Name ?? value.ToString();
        }
    }

}

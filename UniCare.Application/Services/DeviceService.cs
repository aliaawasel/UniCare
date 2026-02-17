using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniCare.Application.Dtos;
using UniCare.Application.Interfaces;
using UniCare.Domain.Entities;
using UniCare.Domain.Interfaces;

namespace UniCare.Application.Services
{
    public class DeviceService : IDeviceService
    {
        private readonly IGenericRepository<Device> _genericRepository;
        private readonly IMapper _mapper;
        public DeviceService(IGenericRepository<Device> genericRepository, IMapper mapper)
        {
            _genericRepository = genericRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<DeviceDto>> GetMyDevices(string userId)
        {
            var Devices = await _genericRepository.GetAllAsync(
                x => x.CustomerId == userId && !x.IsDeleted,
                x => x.MaintenanceRequests

            );

            //var ordered = Devices.OrderByDescending(x => x.);
            return _mapper.Map<IEnumerable<DeviceDto>>(Devices);
        }

        public async Task<IEnumerable<DeviceDto>> GetAllDevices()
        {
            var Devices = await _genericRepository.GetAllAsync(
                x => !x.IsDeleted,
                x => x.Customer
            );

            //var ordered = Devices.OrderByDescending(x => x.CreatedAt);
            return _mapper.Map<IEnumerable<DeviceDto>>(Devices);
        }
        public async Task<DeviceDto> Get(int? Id)
        {
            if (Id == null)
                return null;

            var maintenanceRequest = await _genericRepository.GetByIdWithIncludeAsync(
                Id.Value,
                x => x.MaintenanceRequests
            );

            return _mapper.Map<DeviceDto>(maintenanceRequest);
        }
        public async Task<ServiceResponse> Add(DeviceDto obj)
        {
            var device = _mapper.Map<Device>(obj);

            // Assign CreatedUserId directly
            device.CustomerId = obj.CustomerId;

            var res = await _genericRepository.AddAsync(device);

            return new ServiceResponse
            {
                Success = res,
                Message = res ? "Credit Request Added successfully" : "Failed to Add CreditRequest"
            };
        }

    }
}

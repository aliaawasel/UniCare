using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniCare.Application.Dtos;

namespace UniCare.Application.Interfaces
{
    public interface IDeviceService
    {
        Task<IEnumerable<DeviceDto>> GetMyDevices(string userId);
        Task<IEnumerable<DeviceDto>> GetAllDevices();
        Task<DeviceDto> Get(int? Id);
        Task<ServiceResponse> Add(DeviceDto obj);


    }
}

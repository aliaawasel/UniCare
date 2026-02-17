using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniCare.Application.Dtos;

namespace UniCare.Application.Interfaces
{
    public interface IMaintenanceRequestService
    {
        Task<IEnumerable<MaintenanceRequestDTO>> GetMyRequests(string UserId);
        Task<ServiceResponse> Add(MaintenanceRequestDTO obj, List<IFormFile> images);
        Task<ServiceResponse> Delete(int Id);
        Task<MaintenanceRequestDTO> Get(int? Id);
        Task<ServiceResponse> Update(int id, int status);
        Task<IEnumerable<MaintenanceRequestDTO>> GetAllRequests();
        Task<IEnumerable<LogDto>> GetRequestHistory(int id);

    }
}

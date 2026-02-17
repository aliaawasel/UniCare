


using UniCare.Application.Dtos;

namespace UniCare.Application.Interfaces
{
    public interface IRoleService
    {
        Task<IEnumerable<RoleDto>> GetAll();
        Task<RoleDto> Get(string? Id);
        Task<ServiceResponse> Add(RoleDto obj);
        Task<ServiceResponse> Update(RoleDto obj);
        Task<ServiceResponse> Delete(string Id);
    }
}

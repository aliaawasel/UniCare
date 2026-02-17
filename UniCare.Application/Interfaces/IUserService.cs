
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniCare.Application.Dtos;

namespace UniCare.Application.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAll();
        Task<UserCreateDto> Get(string? Id);
        Task<ServiceResponse> Add(UserCreateDto obj);
        Task<ServiceResponse> Update(UserCreateDto obj);
        Task<ServiceResponse> Delete(string Id);
        Task<ServiceResponse> UpdateUserPasswordOrRole(string id, string password, string roleName);

    }
}

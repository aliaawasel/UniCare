using AutoMapper;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniCare.Application.Dtos;
using UniCare.Application.Interfaces;
using UniCare.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace UniCare.Application.Services
{
    public class RoleService : IRoleService
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;
        public RoleService(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager, IMapper mapper)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _mapper = mapper;
        }


        public Task<ServiceResponse> Delete(string Id)
        {
            throw new NotImplementedException();
        }

        public async Task<RoleDto> Get(string? Id)
        {
            var role = await _roleManager.FindByIdAsync(Id);
            var roleVM = _mapper.Map<RoleDto>(role);
            return roleVM;
        }

        public async Task<IEnumerable<RoleDto>> GetAll()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            return _mapper.Map<IEnumerable<RoleDto>>(roles);
        }

        public async Task<ServiceResponse> Update(RoleDto obj)
        {
            var role = await _roleManager.FindByIdAsync(obj.Id);
            if (role == null)
                return new ServiceResponse { Success = false, Message = "Role not found" };
            _mapper.Map(obj, role);
            var updateRes = await _roleManager.UpdateAsync(role);

            return new ServiceResponse
            {
                Success = updateRes.Succeeded,
                Message = updateRes.Succeeded ? "Rple updated successfully" : "Failed to update Role"
            };
        }
        public async Task<ServiceResponse> Add(RoleDto obj)
        {
            var role = new IdentityRole
            {
                Name = obj.Name,
                NormalizedName = obj.Name.ToUpper()
            };

            var res = await _roleManager.CreateAsync(role);

            if (res.Succeeded)
            {
                return new ServiceResponse
                {
                    Success = true,
                    Message = "Role Added successfully"
                };
            }

            return new ServiceResponse
            {
                Success = false,
                Message = string.Join(", ", res.Errors.Select(e => e.Description))
            };
        }

    }
}

using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using UniCare.Application.Dtos;
using UniCare.Application.Interfaces;
using UniCare.Domain.Entities;
using UniCare.Domain.Interfaces;

namespace UniCare.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IGenericRepository<ApplicationUser> _genericRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public UserService(IGenericRepository<ApplicationUser> genericRepository, IMapper mapper, UserManager<ApplicationUser> userManager)
        {
            _genericRepository = genericRepository;
            _userManager = userManager;
            _mapper = mapper;
        }
        public async Task<ServiceResponse> Add(UserCreateDto obj)
        {
            var user = _mapper.Map<ApplicationUser>(obj);

            var lastUser = _userManager.Users
                .OrderByDescending(u => u.UserCode).FirstOrDefault();

            int nextCode = (lastUser?.UserCode ?? 1) + 1;
            user.UserCode = nextCode;

            var password = string.IsNullOrWhiteSpace(obj.Password) ? "Default@123" : obj.Password;

            var res = await _userManager.CreateAsync(user, password ?? "Default@123");

            if (res.Succeeded)
            {
                if (!string.IsNullOrEmpty(obj.RoleName))
                {
                    await _userManager.AddToRoleAsync(user, obj.RoleName);
                }
                var existingClaims = await _userManager.GetClaimsAsync(user);
                foreach (var claim in existingClaims.Where(c => c.Type == "Permission"))
                    await _userManager.RemoveClaimAsync(user, claim);

                if (obj.Permissions != null && obj.Permissions.Any())
                {
                    foreach (var perm in obj.Permissions)
                    {
                        await _userManager.AddClaimAsync(user, new Claim("Permission", perm));
                    }
                }
                return new ServiceResponse
                {
                    Success = true,
                    Message = "User Added successfully"
                };
            }

            return new ServiceResponse
            {
                Success = false,
                Message = string.Join(", ", res.Errors.Select(e => e.Description))
            };
        }

        public async Task<ServiceResponse> Delete(string Id)
        {
            var user = await _userManager.FindByIdAsync(Id);
            if (user == null)
                return new ServiceResponse { Success = false, Message = "User not found" };
            user.IsDeleted = true;
            var res = await _genericRepository.UpdateAsync(user);
            return new ServiceResponse
            {
                Success = res,
                Message = res ? "User Deleted successfully" : "Failed to Delete User"
            };

        }

        public async Task<UserCreateDto> Get(string? Id)
        {
            var user = await _userManager.FindByIdAsync(Id);
            var userRoles = await _userManager.GetRolesAsync(user);
            var selectedRole = userRoles.FirstOrDefault();
            var userVM = _mapper.Map<UserCreateDto>(user);
            userVM.RoleName = selectedRole;
            var claims = await _userManager.GetClaimsAsync(user);
            userVM.Permissions = claims
                .Where(c => c.Type == "Permission")
                .Select(c => c.Value)
                .ToList();
            return userVM;
        }

        public async Task<IEnumerable<UserDto>> GetAll()
        {
            var users = (await _genericRepository.GetAllAsync(x => !x.IsDeleted)).ToList();
            var userVMs = _mapper.Map<List<UserDto>>(users);

            for (int i = 0; i < users.Count; i++)
            {
                var roles = await _userManager.GetRolesAsync(users[i]);
                userVMs[i].RoleName = roles.FirstOrDefault();
            }

            return userVMs;
        }

        public async Task<ServiceResponse> Update(UserCreateDto obj)
        {
            var user = await _userManager.FindByIdAsync(obj.Id);
            if (user == null)
                return new ServiceResponse { Success = false, Message = "User not found" };

            // update normal props
            _mapper.Map(obj, user);
            var updateRes = await _userManager.UpdateAsync(user);

            var existingClaims = await _userManager.GetClaimsAsync(user);
            foreach (var claim in existingClaims.Where(c => c.Type == "Permission"))
                await _userManager.RemoveClaimAsync(user, claim);

            if (obj.Permissions != null && obj.Permissions.Any())
            {
                foreach (var perm in obj.Permissions)
                {
                    await _userManager.AddClaimAsync(user, new Claim("Permission", perm));
                }
            }
            return new ServiceResponse
            {
                Success = updateRes.Succeeded,
                Message = updateRes.Succeeded ? "User updated successfully" : "Failed to update user"
            };
        }
        public async Task<ServiceResponse> UpdateUserPasswordOrRole(string id, string password, string roleName)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return new ServiceResponse { Success = false, Message = "User not found" };

            // ✅ تغيير الباسورد لو اتبعت
            if (!string.IsNullOrEmpty(password))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var passRes = await _userManager.ResetPasswordAsync(user, token, password);

                if (!passRes.Succeeded)
                {
                    return new ServiceResponse
                    {
                        Success = false,
                        Message = string.Join(", ", passRes.Errors.Select(e => e.Description))
                    };
                }
            }

            // ✅ تحديث الرول لو اتبعت
            if (!string.IsNullOrEmpty(roleName))
            {
                var currentRoles = await _userManager.GetRolesAsync(user);
                if (currentRoles.Any())
                {
                    var removeRes = await _userManager.RemoveFromRolesAsync(user, currentRoles);
                    if (!removeRes.Succeeded)
                    {
                        return new ServiceResponse
                        {
                            Success = false,
                            Message = string.Join(", ", removeRes.Errors.Select(e => e.Description))
                        };
                    }
                }

                var addRes = await _userManager.AddToRoleAsync(user, roleName);
                if (!addRes.Succeeded)
                {
                    return new ServiceResponse
                    {
                        Success = false,
                        Message = string.Join(", ", addRes.Errors.Select(e => e.Description))
                    };
                }
            }

            return new ServiceResponse
            {
                Success = true,
                Message = "User updated successfully"
            };
        }
    }
}

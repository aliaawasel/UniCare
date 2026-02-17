using Microsoft.AspNetCore.Identity;
using ResellerProj.Contracts.Consts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using UniCare.Domain.Entities;
using UniCare.Domain.Enums;

namespace UniCare.Infrastructure.Seeds
{
    public static class DefaultUSers
    {
        public static async Task SeedUSers(UserManager<ApplicationUser> userManager)
        {
            ApplicationUser Admin = new()
            {
                UserCode = 1,
                UserName = "Admin@gmail.com",
                Email = "Admin@gmail.com",
                EmailConfirmed = true,
                FirstName = "Admin",
                LastName = "User",
            };

            var user = await userManager.FindByNameAsync(Admin.UserName);
            if (user == null)
            {
                await userManager.CreateAsync(Admin, "123@Admin");
                await userManager.AddToRoleAsync(Admin, RoleConst.Admin);
                await userManager.AddClaimAsync(Admin, new Claim("Permission", PermissionEnum.Admin.ToString()));
            }
            else
            {
                var claims = await userManager.GetClaimsAsync(user);
                if (!claims.Any(c => c.Type == "Permission" && c.Value == PermissionEnum.Admin.ToString()))
                {
                    await userManager.AddClaimAsync(user, new Claim("Permission", PermissionEnum.Admin.ToString()));
                }
            }
        }

    }
}

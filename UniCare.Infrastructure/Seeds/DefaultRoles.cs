using Microsoft.AspNetCore.Identity;
using ResellerProj.Contracts.Consts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace UniCare.Infrastructure.Seeds
{
    public static class DefaultRoles
    {
        public static async Task SeedRoles(RoleManager<IdentityRole> roleManager)
        {
            // ✅ إنشاء الروولز لو مش موجودة
            if (!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole(RoleConst.Admin));
                await roleManager.CreateAsync(new IdentityRole(RoleConst.Customer));
            }

            // ✅ إضافة claims للـ Admin
            var adminRole = await roleManager.FindByNameAsync(RoleConst.Admin);
            var customerRole = await roleManager.FindByNameAsync(RoleConst.Customer);

            if (adminRole != null)
            {
                var claims = await roleManager.GetClaimsAsync(adminRole);

                if (!claims.Any(c => c.Type == "Permission" && c.Value == "Admin"))
                {
                    await roleManager.AddClaimAsync(adminRole, new Claim("Permission", "Admin"));
                }
            }
            if (customerRole != null)
            {
                var claims = await roleManager.GetClaimsAsync(customerRole);

                if (!claims.Any(c => c.Type == "Permission" && c.Value == "Customer"))
                {
                    await roleManager.AddClaimAsync(customerRole, new Claim("Permission", "Customer"));
                }
            }
        }
    }


}

using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniCare.Domain.Enums;

namespace UniCare.Application.Helper
{
    public static class AuthorizationPolicies
    {
        public static void AddCustomPolicies(AuthorizationOptions options)
        {
            foreach (PermissionEnum permission in Enum.GetValues(typeof(PermissionEnum)))
            {
                options.AddPolicy(permission.ToString(), policy =>
                    policy.RequireClaim("Permission", permission.ToString()));
            }
        }
    }
}

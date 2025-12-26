using Abp.Authorization;
using SportsAPI.Authorization.Roles;
using SportsAPI.Authorization.Users;

namespace SportsAPI.Authorization
{
    public class PermissionChecker : PermissionChecker<Role, User>
    {
        public PermissionChecker(UserManager userManager)
            : base(userManager)
        {
        }
    }
}

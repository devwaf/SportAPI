using Abp.AspNetCore.Mvc.Controllers;
using Abp.IdentityFramework;
using Microsoft.AspNetCore.Identity;

namespace SportsAPI.Controllers
{
    public abstract class SportsAPIControllerBase: AbpController
    {
        protected SportsAPIControllerBase()
        {
            LocalizationSourceName = SportsAPIConsts.LocalizationSourceName;
        }

        protected void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}

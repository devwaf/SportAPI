using System.Threading.Tasks;
using Abp.Authorization;
using Abp.Runtime.Session;
using SportsAPI.Configuration.Dto;

namespace SportsAPI.Configuration
{
    [AbpAuthorize]
    public class ConfigurationAppService : SportsAPIAppServiceBase, IConfigurationAppService
    {
        public async Task ChangeUiTheme(ChangeUiThemeInput input)
        {
            await SettingManager.ChangeSettingForUserAsync(AbpSession.ToUserIdentifier(), AppSettingNames.UiTheme, input.Theme);
        }
    }
}

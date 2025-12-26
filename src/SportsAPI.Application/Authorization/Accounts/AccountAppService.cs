using System.Threading.Tasks;
using Abp.Configuration;
using Abp.Zero.Configuration;
using SportsAPI.Authorization.Accounts.Dto;
using SportsAPI.Authorization.Users;

namespace SportsAPI.Authorization.Accounts
{
    public class AccountAppService : SportsAPIAppServiceBase, IAccountAppService
    {
        // from: http://regexlib.com/REDetails.aspx?regexp_id=1923
        public const string PasswordRegex = "(?=^.{8,}$)(?=.*\\d)(?=.*[a-z])(?=.*[A-Z])(?!.*\\s)[0-9a-zA-Z!@#$%^&*()]*$";

        private readonly UserRegistrationManager _userRegistrationManager;

        public AccountAppService(
            UserRegistrationManager userRegistrationManager)
        {
            _userRegistrationManager = userRegistrationManager;
        }

        public async Task<IsTenantAvailableOutput> IsTenantAvailable(IsTenantAvailableInput input)
        {
            var tenant = await TenantManager.FindByTenancyNameAsync(input.TenancyName);
            if (tenant == null)
            {
                return new IsTenantAvailableOutput(TenantAvailabilityState.NotFound);
            }

            if (!tenant.IsActive)
            {
                return new IsTenantAvailableOutput(TenantAvailabilityState.InActive);
            }

            return new IsTenantAvailableOutput(TenantAvailabilityState.Available, tenant.Id);
        }

        public async Task<RegisterOutput> Register(RegisterInput input)
        {
            var user = await _userRegistrationManager.RegisterAsync(
                input.PhoneNum,
                input.UserName,
                input.Password
            );
            //var isEmailConfirmationRequiredForLogin = await SettingManager.GetSettingValueAsync<bool>(AbpZeroSettingNames.UserManagement.IsEmailConfirmationRequiredForLogin);

            if(user==null)
            {
                return new RegisterOutput
                {
                    CanLogin = false,
                    Msg = "手机账号已存在"
                };
            }

            return new RegisterOutput
            {
                CanLogin = user.IsActive,//&& (user.IsEmailConfirmed || !isEmailConfirmationRequiredForLogin)
                Msg = "注册成功"
            };
        }
    }
}

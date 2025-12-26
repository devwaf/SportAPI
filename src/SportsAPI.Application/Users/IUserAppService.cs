using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using SportsAPI.Authorization.Users;
using SportsAPI.Roles.Dto;
using SportsAPI.Users.Dto;

namespace SportsAPI.Users
{
    public interface IUserAppService : IAsyncCrudAppService<UserDto, long, PagedUserResultRequestDto, CreateUserDto, UserDto>
    {
        Task DeActivate(EntityDto<long> user);
        Task Activate(EntityDto<long> user);
        Task<ListResultDto<RoleDto>> GetRoles();
        Task ChangeLanguage(ChangeUserLanguageDto input);

        Task<bool> ChangePassword(ChangePasswordDto input);
        User GetUserByMobileOrUserName(ref string TenancyName, string PhoneNum);
    }
}

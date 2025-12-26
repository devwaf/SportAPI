using Abp.Application.Services;
using SportsAPI.MultiTenancy.Dto;

namespace SportsAPI.MultiTenancy
{
    public interface ITenantAppService : IAsyncCrudAppService<TenantDto, int, PagedTenantResultRequestDto, CreateTenantDto, TenantDto>
    {
    }
}


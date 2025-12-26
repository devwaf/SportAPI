using System.Threading.Tasks;
using Abp.Application.Services;
using SportsAPI.Sessions.Dto;

namespace SportsAPI.Sessions
{
    public interface ISessionAppService : IApplicationService
    {
        Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations();
    }
}

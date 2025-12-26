using System.Threading.Tasks;
using SportsAPI.Configuration.Dto;

namespace SportsAPI.Configuration
{
    public interface IConfigurationAppService
    {
        Task ChangeUiTheme(ChangeUiThemeInput input);
    }
}

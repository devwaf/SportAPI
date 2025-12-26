using Abp.Application.Services;
using Abp.Application.Services.Dto;
using SportsAPI.AppServices.FileManagements.Dto;
using System.Threading.Tasks;

namespace SportsAPI.AppServices.FileManagements
{
    public interface IFileManagementAppService
    {
        /// <summary>
        /// 添加文件
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        //[AbpAllowAnonymous]
        Task<long> AddFile(FileCreateDto file);

    }
}
using Abp.Domain.Repositories;
using Microsoft.AspNetCore.Hosting;
using SportsAPI.AppServices.FileManagements.Dto;
using SportsAPI.Entities;
using SportsAPI.LocalTools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abp.ObjectMapping;
using Abp.Collections.Extensions;
using static SportsAPI.MyUtils.MyUtil;
using System.IO;
using SportsAPI.MyUtils;
using SportsAPI.AppServices.SportHistorys;
using Abp.Authorization;
using SportsAPI.AppServices.SportHistorys.Dto;
using Microsoft.EntityFrameworkCore;
using System.Configuration;
using System.Transactions;

namespace SportsAPI.AppServices.FileManagements
{
    /// <summary>
    /// 
    /// </summary>
    [AbpAuthorize]
    public class FileManagementAppService : SportsAPIAppServiceBase, IFileManagementAppService
    {
        private readonly IRepository<FileManage, long> _fileManagementEFRepository;
        private readonly IRepository<SportType, long> _sportTypeEFRepository;
        private readonly IRepository<SportHistory, long> _sportHistoryRepository;
        private readonly IRepository<InspectVideo, long> _inspectVideoRepository;
        private readonly IWebHostEnvironment _env;
        private readonly IObjectMapper _mapper;

        public FileManagementAppService(
            IRepository<FileManage, long> fileManagementEFRepository,
            IRepository<SportType, long> sportTypeEFRepository,
            IRepository<SportHistory, long> sportHistoryRepository,
            IRepository<InspectVideo, long> inspectVideoRepository,
            IWebHostEnvironment env,
            IObjectMapper mapper
            )
        {
            _fileManagementEFRepository = fileManagementEFRepository;
            _sportTypeEFRepository = sportTypeEFRepository;
            _sportHistoryRepository = sportHistoryRepository;
            _env = env;
            _mapper = mapper;
            _sportTypeEFRepository = sportTypeEFRepository;
            _inspectVideoRepository = inspectVideoRepository;
        }

        /// <summary>
        /// 添加文件
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        //[AbpAllowAnonymous]
        public async Task<long> AddFile(FileCreateDto file)
        {
            file.RelativePath = CheckPath(file.RelativePath);
            var newfile = _mapper.Map<FileManage>(file);
            var fileId = await _fileManagementEFRepository.InsertAndGetIdAsync(newfile);
            return fileId;
        }
        /// <summary>
        /// 转为@的相对路径（存储使用）
        /// </summary>
        /// <param name="path"></param>
        public string CheckPath(string path)
        {
            if (string.IsNullOrEmpty(path))
                return path;
            else if (!path.Contains("@"))
            {
                path = path.Replace(_env.WebRootPath, "@");
                path = path.Replace(LocalTool.GetAppSettings("path"), "@");
            }
            return path;
        }
        /// <summary>
        /// 删除文件
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> DeleteFile(long id)
        {
            await _fileManagementEFRepository.DeleteAsync(id);//删除文件
            return true;
        }

        /// <summary>
        /// 获取上传的视频
        /// </summary>
        /// <param name="fileDto"></param>
        public async Task<PageOutput<FileShowDto>> GetUploadVideos(FileQueryDto fileDto)
        {
            var files = (await _fileManagementEFRepository.GetAllListAsync(e => e.FileType.Contains("video") && e.Module == "本地视频"))
                            .WhereIf(fileDto.SportType.HasValue, e => e.SportType == fileDto.SportType)
                            .OrderByDescending(e => e.CreationTime)
                            .Where(e => e.CreatorUserId == AbpSession.UserId);
            var lstRes = _mapper.Map<List<FileShowDto>>(files);
            return new PageOutput<FileShowDto>(lstRes, fileDto.PageNum, fileDto.PageSize);
        }

        /// <summary>
        /// 检测视频
        /// </summary>
        /// <param name="fileId">文件id</param>
        /// <param name="sportTypeId">运动类型</param>
        /// <returns>检测失败返回-1</returns>
        public FileInspectShow InspectVideo(long fileId, long sportTypeId)
        {
            var result = new FileInspectShow();
            try
            {
                
                using (var uow = UnitOfWorkManager.Begin(TransactionScopeOption.RequiresNew))
                {
                    //所有数据库的操作
                    SaveToInspectVideo(fileId, 0);
                    uow.Complete();
                }
                CurrentUnitOfWork.SaveChanges();
                //脚本
                var pyName = _sportTypeEFRepository.FirstOrDefault(sportTypeId)?.PythonFileName;
                //return null;
                string pyPath = Path.Combine(_env.WebRootPath + @"\PyUtils\" + pyName);
                //原始文件
                var file = _fileManagementEFRepository.FirstOrDefault(fileId);

                if (file == null)
                {
                    result.Msg = "该id无效";
                    result.Score = -1;
                    return result;
                }
                var filepath = file.RelativePath.Replace("@", _env.WebRootPath);
                //输出文件
                string outputPath = Path.Combine(_env.WebRootPath + @"\PyUtils\output\" + Path.GetFileName(filepath));
                string com = $"{LocalTool.GetAppSettings("PythonExePath")} {pyPath} -i {filepath} -o {outputPath}";
                var score = CommandHelper.GetResultFromStr(com);
                if (File.Exists(outputPath))
                {
                    file.Score = string.IsNullOrEmpty(score) ? 0 : Convert.ToInt32(score);
                    file.InspectedPath = outputPath.Replace(_env.WebRootPath, "@");
                    result.Score = file.Score;
                    result.InspectedPath = outputPath.Replace(_env.WebRootPath, LocalTool.GetAppSettings("ServerPath"));
                    SaveToInspectVideo(fileId, 1);
                }
                else
                {
                    result.Score = -1;
                    result.Msg = "该文件不存在";
                }
            }
            catch (Exception ex)
            {
                result.Score = -1;
                result.Msg = ex.Message;
                Logger.Warn(ex.Message, ex);
            }
            return result;
        }
        /// <summary>
        /// 保存检测后的视频至历史记录
        /// </summary>
        /// <param name="fileId">文件id</param>
        /// <returns></returns>
        public bool SaveToHistory(long fileId)
        {
            try
            {
                var sportHistory = _sportHistoryRepository.FirstOrDefault(e => e.FileID == fileId);

                var fileDto = _fileManagementEFRepository.FirstOrDefault(e => e.Id == fileId);
                var inspectedPath = fileDto.InspectedPath.Replace("@", _env.WebRootPath);
                //var outputPath = inspectedPath;
                var newName = Path.GetFileNameWithoutExtension(inspectedPath) + ".webm";
                var outputPath = new ImageHelper().TransMp4(_env.WebRootPath, inspectedPath, Path.GetDirectoryName(inspectedPath) + "\\" + newName);
                var imagePath = Path.ChangeExtension(outputPath, ".jpg");
                new ImageHelper().GetPicFromVideo(_env.WebRootPath, outputPath, "1920*1080", imagePath);
                if (File.Exists(outputPath))
                {

                    var history = new SportHistory();
                    if (sportHistory != null)
                    {
                        history = ObjectMapper.Map(sportHistory, history);
                        history.EffectiveNum = fileDto.Score ?? 0;
                        history.IsInspected = 1;
                        _inspectVideoRepository.Delete(c => c.FileID == fileId);
                        _sportHistoryRepository.Update(history);
                        return true;
                    }
                    //存入历史记录
                    history.FileID = fileDto.Id;
                    history.FileStr = outputPath.Replace(_env.WebRootPath, "@");
                    history.EffectiveNum = fileDto.Score ?? 0;
                    history.VideoName = Path.GetFileName(outputPath);
                    history.SportType = fileDto.SportType;
                    history.IsInspected = 1;
                    history.VideoImage = imagePath.Replace(_env.WebRootPath, "@");
                    history.Duration = new ImageHelper().GetDuration(_env.WebRootPath, outputPath);
                    _inspectVideoRepository.Delete(c => c.FileID == fileId);
                    _sportHistoryRepository.Insert(history);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Logger.Warn(ex.Message, ex);
                return false;
            }

        }
        /// <summary>
        /// 保存视频至临时检测表
        /// </summary>
        /// <param name="fileId">文件id</param>
        /// <returns></returns>
        public bool SaveToInspectVideo(long fileId,int state)
        {
            try
            {
                var sportHistory = _inspectVideoRepository.FirstOrDefault(e => e.FileID == fileId);

                var fileDto = _fileManagementEFRepository.FirstOrDefault(e => e.Id == fileId);
                var inspectedPath = fileDto.InspectedPath.Replace("@", _env.WebRootPath);
                //var outputPath = inspectedPath;
                var newName = Path.GetFileNameWithoutExtension(inspectedPath) + ".webm";
                var outputPath = new ImageHelper().TransMp4(_env.WebRootPath, inspectedPath, Path.GetDirectoryName(inspectedPath) + "\\" + newName);
                var imagePath = Path.ChangeExtension(outputPath, ".jpg");
                new ImageHelper().GetPicFromVideo(_env.WebRootPath, outputPath, "1920*1080", imagePath);
                if (File.Exists(outputPath))
                {

                    var history = new InspectVideo();
                    if (sportHistory != null)
                    {
                        history = ObjectMapper.Map(sportHistory, history);
                        history.EffectiveNum = fileDto.Score ?? 0;
                        history.IsInspected = state;
                        _inspectVideoRepository.Update(history);
                        return true;
                    }
                    //存入历史记录
                    history.FileID = fileDto.Id;
                    history.FileStr = outputPath.Replace(_env.WebRootPath, "@");
                    history.EffectiveNum = fileDto.Score ?? 0;
                    history.VideoName = Path.GetFileName(outputPath);
                    history.SportType = fileDto.SportType;
                    history.IsInspected = state;
                    history.VideoImage = imagePath.Replace(_env.WebRootPath, "@");
                    history.Duration = new ImageHelper().GetDuration(_env.WebRootPath, outputPath);
                    _inspectVideoRepository.Insert(history);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Logger.Warn(ex.Message, ex);
                return false;
            }

        }
        /// <summary>
        /// 删除临时检测视频
        /// </summary>
        /// <param name="fileId"></param>
        /// <returns></returns>
        public bool DeleteInsepectVideo(long fileId)
        {
            _inspectVideoRepository.Delete(c => c.FileID == fileId);
            return true;
        }
        /// <summary>
        /// 获取检测视频详细信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<SportHistoryDto> GetInsepectVideoById(long id)
        {
            var history = await _inspectVideoRepository.GetAsync(id);
            var res = ObjectMapper.Map<SportHistoryDto>(history);
            var sportType = await _sportTypeEFRepository.GetAsync(history.SportType);
            res.SportTypeName = sportType.SportTypeName;
            return res;
        }
        /// <summary>
        /// 获取检测视频列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<SportHistoryVideoShowDto>> GetInspectVideo()
        {
            var sportHistory = await _inspectVideoRepository.GetAll()
                .Where(c => c.CreatorUserId == AbpSession.UserId)
                .ToListAsync();
            var list = new List<SportHistoryVideoShowDto>();
            foreach (var sport in sportHistory)
            {
                list.Add(new SportHistoryVideoShowDto
                {
                    Id = sport.Id,
                    FileId = sport.FileID,
                    FileStr = sport.FileStr?.Replace("@", ConfigurationManager.AppSettings["path"]),
                    VideoImage = sport.VideoImage?.Replace("@", ConfigurationManager.AppSettings["path"]),
                    VideoName = sport.VideoName,
                    CreationTime = sport.CreationTime,
                    IsInspected = sport.IsInspected
                });
            }
            return list;
        }
        /// <summary>
        /// 通过id获取视频信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<VideoInfomationDto> GetFileInfomationById(long id)
        {
            var file = await _fileManagementEFRepository.GetAsync(id);
            var res = ObjectMapper.Map<VideoInfomationDto>(file);
            var sportType = await _sportTypeEFRepository.GetAsync(file.SportType);
            res.SportTypeName = sportType.SportTypeName;
            return res;
        }
    }
}

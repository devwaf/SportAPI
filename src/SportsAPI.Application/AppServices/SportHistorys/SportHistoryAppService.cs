using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using SportsAPI.AppServices.SportHistorys.Dto;
using SportsAPI.Entities;
using SportsAPI.MyUtils;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SportsAPI.MyUtils.MyUtil;

namespace SportsAPI.AppServices.SportHistorys
{
    /// <summary>
    /// 运动历史
    /// </summary>
    [AbpAuthorize]
    public class SportHistoryAppService : CrudAppService<
            SportHistory, //The Book entity
            SportHistoryDto, //Used to show books
            long, //Primary key of the book entity
            PagedAndSortedResultRequestDto, //Used for paging/sorting
            CreateUpdateSportHistoryDto>, //Used to create/update a book
            ISportHistoryAppService
    {
        private readonly IRepository<SportHistory, long> _sportHistoryEFRepository;
        private readonly IRepository<SportType, long> _sportTypeEFRepository;
        private readonly IRepository<FileManage, long> _fileManagementEFRepository;
        private readonly IWebHostEnvironment _env;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="repository"></param>
        /// <param name="sportTypeEFRepository"></param>
        ///  <param name="env"></param>
        public SportHistoryAppService(IRepository<SportHistory, long> repository,
            IWebHostEnvironment env,
            IRepository<FileManage, long> fileManagementEFRepository,
            IRepository<SportType, long> sportTypeEFRepository) : base(repository)
        {
            _sportHistoryEFRepository = repository;
            _sportTypeEFRepository = sportTypeEFRepository;
            _env = env;
            _fileManagementEFRepository = fileManagementEFRepository;
        }

        /// <summary>
        /// 创建运动历史
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<bool> CreateHistory(CreateUpdateSportHistoryDto input)
        {
            var files = await _fileManagementEFRepository.GetAllListAsync();
            var history = ObjectMapper.Map<SportHistory>(input);
            var sporttype = _sportTypeEFRepository.FirstOrDefault(c => c.SportTypeName == input.SportTypeName);
            if (sporttype == null) return false;//如果该运动类型找不到则返回false
            history.SportType = sporttype.Id;
            var webm = history.FileStr.Replace("@",_env.WebRootPath);//获取根路径
            var video = webm.Replace("webm", "mp4");//MP4文件的路径
            //将webm文件转成mp4
            new ImageHelper().TransMp4(_env.WebRootPath,webm, video);
            var image = video.Replace("mp4", "jpg");
            //var videoPath = history.FileStr.Replace(ConfigurationManager.AppSettings["path"],"@");
            //获取mp4中的第一秒时的图片
            var imagePath = history.FileStr.Replace("webm", "jpg");
                new ImageHelper().GetPicFromVideo(_env.WebRootPath, video, "1920*1920", image);
            history.VideoImage = imagePath;
            history.Duration = new ImageHelper().GetDuration(_env.WebRootPath, video);
            //存取该视频的fileID
            var historyFile = files.FirstOrDefault(c => c.RelativePath == history.FileStr);
            if(historyFile != null)
            history.FileID = historyFile.Id;
            await _sportHistoryEFRepository.InsertAsync(history);
            return true;
        }
        /// <summary>
        /// 获取运动历史详细信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<SportHistoryDto> GetSportHistoryById(long id)
        {
           var history = await _sportHistoryEFRepository.GetAsync(id);
           var res = ObjectMapper.Map<SportHistoryDto>(history);
           var sportType = await _sportTypeEFRepository.GetAsync(history.SportType);
            res.SportTypeName = sportType.SportTypeName;
            return res; 
        }
        /// <summary>
        /// 分页展示运动历史
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<PageOutput<SportHistoryShowDto>> GetAllSportHistory(PageInputDto input)
        {
            var uid = AbpSession.UserId;
            var sportType = await _sportTypeEFRepository.GetAllListAsync();
            var sportHistory = await _sportHistoryEFRepository.GetAll()
                .Where(c => c.CreatorUserId == uid)
                .OrderByDescending(c => c.CreationTime).ToListAsync();
            var sportHistoryList = new List<SportHistoryShowDto>();
            var list = PageInputDto.CutPage(sportHistory, input.PageNum, input.PageSize);
            foreach (var sport in list)
            {
                sportHistoryList.Add(new SportHistoryShowDto
                {
                    SportTypeName = sportType.FirstOrDefault(c => c.Id == sport.SportType).SportTypeName,
                    EffectiveNum = sport.EffectiveNum,
                    FileStr = sport.FileStr,
                    IsInspected = sport.IsInspected,
                });
            }
            // fds
            return new PageOutput<SportHistoryShowDto>()
            {
                List = sportHistoryList,
                Count = sportHistory.Count()
            };
        }
        /// <summary>
        /// 当前月运动次数与上月相比
        /// </summary>
        /// <returns></returns>
        public async Task<List<CurrentMonthCompareToLast>> GetCurrentMonthCount()
        {
            var list = new List<CurrentMonthCompareToLast>();
            var currentMonthSports = await GetAllSportName(DateTime.Now.Month);
            var lastMonth = DateTime.Now.Month - 1;
            if (lastMonth < 1) lastMonth = 12;
            var lastMonthSports = await GetAllSportName(lastMonth);
            foreach (var item in currentMonthSports)
            {
                var moreThanLast = item.Count - lastMonthSports.Where(c => c.Name == item.Name).FirstOrDefault().Count;
                list.Add(new CurrentMonthCompareToLast
                {
                    Name = item.Name,
                    Count = item.Count,
                    MoreThanLast = moreThanLast
                });
            }
            return list;
        }
    
        /// <summary>
        /// 获取每个月份运动量
        /// </summary>
        /// <returns></returns>
        public async Task<List<SportHistoryMonthDto>> GetAllMonthCount()
        {
            var historyList = new List<SportHistoryMonthDto>();
            var sportType = await _sportTypeEFRepository.GetAllListAsync();
            var sportHistory = await _sportHistoryEFRepository.GetAll()
                .Where(c => c.CreatorUserId == AbpSession.UserId)
                .OrderByDescending(c => c.CreationTime).ToListAsync();
            foreach(var sport in sportType)
            {
                var list = new List<float>();
                for(int i = 1; i <= 12; i++)
                {
                    float CurrentMonthSportCountNum = 0;
                    var sportHistorys = sportHistory.Where(c => c.SportType == sport.Id && ToEqualMonth(c.CreationTime, i));
                    foreach (var history in sportHistorys)
                    {
                        CurrentMonthSportCountNum += history.EffectiveNum;
                    }
                    list.Add(CurrentMonthSportCountNum);
                }
                historyList.Add(new SportHistoryMonthDto
                {
                    Name = sport.SportTypeName,
                    Data = list,
                    Color =sport.Color,
                    type = "line"
                });
            }
            return historyList;
        }
        /// <summary>
        /// 获取月份对应的运动名称和次数
        /// </summary>
        /// <param name="month"></param>
        /// <returns></returns>
        public async Task<List<SportNameAndCountDto>> GetAllSportName(int month)
        {
            var sportType = await _sportTypeEFRepository.GetAllListAsync();
            var sportHistory = await _sportHistoryEFRepository.GetAll()
                .Where(c => c.CreatorUserId == AbpSession.UserId)
                .OrderByDescending(c => c.CreationTime).ToListAsync();
            var list = new List<SportNameAndCountDto>();//运动名称和其对应次数
            foreach (var item in sportType)
            {
                float CurrentMonthSportCountNum = 0;//当前月的总运动量
                var sports = sportHistory.Where(c => c.SportType == item.Id && ToEqualMonth(c.CreationTime,month));
                foreach (var sport in sports)
                {
                    CurrentMonthSportCountNum += sport.EffectiveNum;
                }
                list.Add(new SportNameAndCountDto
                {
                    Name = item.SportTypeName,
                    Count = CurrentMonthSportCountNum
                });
            }
            return list;
        }
        /// <summary>
        /// 今日运动
        /// </summary>
        /// <returns></returns>
        public async Task<List<TodaySports>> GetTodaySports()
        {
            var sportType = await _sportTypeEFRepository.GetAllListAsync();
            var sportHistory = await _sportHistoryEFRepository.GetAll()
                .Where(c => c.CreatorUserId == AbpSession.UserId)
                .OrderByDescending(c => c.CreationTime).ToListAsync();
            var list = new List<TodaySports>();//运动名称和其对应次数
            foreach (var item in sportType)
            {
                float CurrentDaySportCountNum = 0;//当日的总运动量
                var sports = sportHistory.Where(c => c.SportType == item.Id && EqualToday(c.CreationTime));
                var goal = item.GoalCount;
                foreach (var sport in sports)
                {
                    CurrentDaySportCountNum += sport.EffectiveNum;
                }
                list.Add(new TodaySports
                {
                    Name = item.SportTypeName,
                    Count = CurrentDaySportCountNum,
                    GoalCount = goal,
                    unit = item.CountingUnit
                });
            }
            return list;
        }
        /// <summary>
        /// 获取视频第一帧
        /// </summary>
        /// <param name="videoPath"></param>
        /// <param name="resolvingPower"></param>
        /// <param name="imagePath"></param>
        /// <returns></returns>
        public async Task<string> GetImage(string videoPath,string resolvingPower,string imagePath)
        {
           return new ImageHelper().GetPicFromVideo(_env.WebRootPath, videoPath, resolvingPower, imagePath);
        }
        /// <summary>
        /// 转换mp4
        /// </summary>
        /// <param name="videoPath"></param>
        /// <param name="outPath"></param>
        /// <returns></returns>
        public async Task<string> TransMp4(string videoPath,string outPath)
        {
            return new ImageHelper().TransMp4(_env.WebRootPath, videoPath, outPath);
        }
        /// <summary>
        /// 获取时长
        /// </summary>
        /// <param name="videoPath"></param>
        /// <returns></returns>
        public async Task<string> GetDuration(string videoPath)
        {
            return new ImageHelper().GetDuration(_env.WebRootPath, videoPath);
        }
        /// <summary>
        /// 运行命令行并返回命令行最后一行
        /// </summary>
        /// <returns></returns>
        public string startProgress(string path)
        {
            Process p = new Process();
            var str = path;
            p.StartInfo.FileName = "cmd.exe";
            p.StartInfo.UseShellExecute = false;    //是否使用操作系统shell启动
            p.StartInfo.RedirectStandardInput = true;//接受来自调用程序的输入信息
            p.StartInfo.RedirectStandardOutput = true;//由调用程序获取输出信息
            p.StartInfo.RedirectStandardError = true;//重定向标准错误输出
            p.StartInfo.CreateNoWindow = false;//不显示程序窗口
            p.Start();//启动程序
            //向cmd窗口发送输入信息
            p.StandardInput.WriteLine(str + "&exit");
            p.StandardInput.AutoFlush= true;
            var read = p.StandardOutput.ReadToEnd();
            string[] lines = read.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
            string line = lines[lines.Length - 1];
            p.WaitForExit();//不等待完成就不调用此方法
            p.Close();
            p.Dispose();
            return line;
        }
        /// <summary>
        /// 获取运动历史视频
        /// </summary>
        /// <param name="inputDto"></param>
        /// <returns></returns>
        public async Task<List<SportHistoryVideoShowDto>> GetSportHistoryVideo(SportHistoryVideoInputDto inputDto)
        {
            var sportHistory =  await _sportHistoryEFRepository.GetAll()
                .Where(c => c.CreatorUserId == AbpSession.UserId)
                .WhereIf(inputDto.SportType != null, c => c.SportType == inputDto.SportType)
                .WhereIf(inputDto.time != null, c => c.CreationTime.Year == inputDto.time.Value.Year && c.CreationTime.Month == inputDto.time.Value.Month && c.CreationTime.Day == inputDto.time.Value.Day)
                .ToListAsync();
            if (inputDto.IsOrderByDescending) sportHistory = sportHistory.OrderByDescending(c => c.CreationTime).ToList();
            if(inputDto.EffectiveNum) sportHistory = sportHistory.OrderByDescending(c => c.EffectiveNum).ToList();
            if(inputDto.Duration) sportHistory = sportHistory.OrderByDescending(c => c.Duration).ToList();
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
        /// 让视频的检测状态变成2
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> SetSportVideoInspect(long id)
        {
            var sportHistory = await _sportHistoryEFRepository.GetAsync(id);
            sportHistory.IsInspected = 2;
            await _sportHistoryEFRepository.UpdateAsync(sportHistory);
            return true;
        }
        /// <summary>
        /// 删除历史记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> DeletedSportHistory(long id)
        {
           var history =  await _sportHistoryEFRepository.GetAsync(id);
           if(history.FileID != null)//删除文件
            {
              var fileInfo =  await _fileManagementEFRepository.GetAsync((long)history.FileID);
              var localPath = fileInfo.RelativePath.Replace("@", _env.WebRootPath);
                if (File.Exists(localPath))
                {
                    File.Delete(localPath);
                }
                await _fileManagementEFRepository.DeleteAsync(fileInfo.Id);
            }
            await _sportHistoryEFRepository.DeleteAsync(id);
           return true;
        }
    }
}

using Abp.AspNetCore.Mvc.Authorization;
using Abp.Domain.Repositories;
using AutoMapper.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SportsAPI.AppServices.FileManagements;
using SportsAPI.AppServices.FileManagements.Dto;
using SportsAPI.Entities;
using SportsAPI.LocalTools;
using SportsAPI.MyUtils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsAPI.Controllers
{
    /// <summary>
    /// 文件
    /// </summary>
    [Route("api/[controller]/[action]")]
    public class FileController : SportsAPIControllerBase
    {
        // 临时文件夹 Temporary (临时压缩文件等)
        // 任务文件夹 TaskFiles (执行任务过程的文件及其导出文件)
        // 文件夹 Files  (文件管理的主动上传的文件，模板文件)
        private readonly IWebHostEnvironment _env;
        private readonly IFileManagementAppService _fileManagementAppService;

        public FileController(IWebHostEnvironment env,
            IFileManagementAppService fileManagementAppService)
        {
            _env = env;
            _fileManagementAppService = fileManagementAppService;
        }
        #region 普通的单个文件上传
        /// <summary>
        /// 文件上传 除了文件外
        /// </summary>
        /// <param name="File">文件</param>
        /// <param name="Module">模块：示例视频、本地视频、练习视频</param>
        /// <param name="SportType">运动类型id</param>
        /// <param name="Description">描述</param>
        /// <param name="Score">评分</param>
        /// <returns></returns>
        [HttpPost]
        [DisableRequestSizeLimit]
        public async Task<FileDto> FileUpload(IFormFile File,
            [FromForm] string Module,
            [FromForm] long? SportType,
            [FromForm] string Description,
            [FromForm] int? Score)
        {
            //首先将文件保存到指定路径
            var file = File;
            //文件有中文，手机端显示不出来
            //string fileName = GetTrueFileName(Path.GetFileNameWithoutExtension(file.FileName))+ LocalTool.GetTimeStamp(DateTime.Now) + Path.GetExtension(file.FileName);
            // 检验文件名是否合法
            //if (!RegexLib.IsValidFileName(file.Name))
            //    throw new Exception("文件名不合法");
            string fileName = LocalTool.GetTimeStamp(DateTime.Now) + Path.GetExtension(file.FileName);
            if(Module == null)
            {
                Module = "运动文件";
            }
            string path = Path.Combine(_env.WebRootPath, "Files", Module);
            string savePath = Path.Combine(path, fileName);//本地存储路径
            string filePath = Path.Combine(LocalTool.GetAppSettings("ServerPath"), "Files", Module, fileName);//文件访问路径
            var fileDto = new FileCreateDto()
            {
                FileType = file.ContentType,
                Module = Module,
                SportType = SportType,
                Description = Description,
                Size = LocalTool.GetFileSize(file.Length),
                Name = file.FileName,
                Score = Score,
                RelativePath = savePath.Replace(_env.WebRootPath, "@"),
                IsActive = true
            };
            if (file != null)
            {
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                // 备份小于100M的文件
                if (file.Length <= 100 * 1024 * 1024)
                {
                    string backupPath = LocalTool.GetAppSettings("BackupPath");
                    if (!string.IsNullOrEmpty(backupPath))
                    {
                        string backupSavePath = Path.Combine(backupPath, fileName);//本地存储路径
                        if (Directory.Exists(backupPath))
                        {
                            using (var stream = new FileStream(backupSavePath, FileMode.Create)) //文件的移动到指定的目录
                            {
                                file.CopyTo(stream);
                                stream.Close();
                            }
                        }
                    }
                }

                using (var stream = new FileStream(savePath, FileMode.Create)) //文件的移动到指定的目录
                {
                    file.CopyTo(stream);
                    stream.Close();
                }
                //视频文件就截取图片
                if(file.ContentType.Contains("video"))
                {
                    new ImageHelper().GetPicFromVideo(_env.WebRootPath, savePath, "1920*1080", Path.ChangeExtension(savePath,".jpg"));
                    fileDto.CutImage = Path.ChangeExtension(savePath, ".jpg").Replace(_env.WebRootPath, "@");
                    fileDto.TimeLength = new ImageHelper().GetDuration(_env.WebRootPath, savePath);
                }
                //var extension = Path.GetExtension(file.FileName.ToLower());
                FileDto res = new FileDto()
                {
                    Id = await _fileManagementAppService.AddFile(fileDto),
                    Path = filePath,
                    FileName = file.FileName,
                    Score = Score,
                    TimeLength = fileDto.TimeLength,
                    Type = file.ContentType,
                    Size = LocalTool.GetFileSize(file.Length)
                };
                return res;
            }
            throw new Exception("没有得到文件！");
        }

        /// <summary>
        /// 去除文件非法字符名称
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private string GetTrueFileName(string name)
        {
            name.Replace(" ", "");
            name.Replace("/", "");
            name.Replace(@"\", "");
            name.Replace(@":", "");
            name.Replace(@"*", "");
            name.Replace("\"", "");
            name.Replace(@"?", "");
            name.Replace(@"<", "");
            name.Replace(@">", "");
            name.Replace(@"|", "");
            return name + "_";
        }
        #endregion
    }
}

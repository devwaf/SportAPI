using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SportsAPI.AppServices.FileManagements.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsAPI.Controllers
{
    public interface IFileController
    {
        /// <summary>
        /// 文件上传
        /// </summary>
        /// <param name="File"></param>
        /// <param name="Module"></param>
        /// <param name="SportType"></param>
        /// <param name="Description"></param>
        /// <param name="Score"></param>
        /// <returns></returns>
        Task<FileDto> FileUpload(IFormFile File,
            [FromForm] string Module,
            [FromForm] long? SportType,
            [FromForm] string Description,
            [FromForm] int? Score);
    }
}

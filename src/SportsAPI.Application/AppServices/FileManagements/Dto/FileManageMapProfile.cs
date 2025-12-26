using AutoMapper;
using SportsAPI.Entities;
using SportsAPI.LocalTools;
using SportsAPI.MyUtils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsAPI.AppServices.FileManagements.Dto
{
    public class FileManageMapProfile : Profile
    {
        public FileManageMapProfile()
        {
            CreateMap<FileCreateDto, FileManage>();
            CreateMap<FileManage, FileShowDto>().AfterMap((source, dto) =>
            {
                dto.Path = source.RelativePath.Replace("@", LocalTool.GetAppSettings("ServerPath"));
                dto.CutImage = source.CutImage?.Replace("@", LocalTool.GetAppSettings("ServerPath"));
            });
            CreateMap<FileManage, VideoInfomationDto>().AfterMap((source, dto) =>
            {
                dto.RelativePath = source.RelativePath.Replace("@", LocalTool.GetAppSettings("ServerPath"));
            });
        }
    }
}

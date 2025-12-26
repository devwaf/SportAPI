using AutoMapper;
using SportsAPI.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsAPI.AppServices.SportHistorys.Dto
{
    public class SportHistoryAutoMapperProfile : Profile
    {
        public SportHistoryAutoMapperProfile()
        {
            CreateMap<CreateUpdateSportHistoryDto, SportHistory>().AfterMap((sourse, dto) =>
            {
                dto.FileStr = sourse.FileStr.Replace(ConfigurationManager.AppSettings["path"], "@");
            });
            CreateMap<SportHistory, SportHistoryDto>().AfterMap((sourse, dto) =>
            {
                dto.FileStr = sourse.FileStr.Replace("@", ConfigurationManager.AppSettings["path"]);
            });
            CreateMap<InspectVideo, SportHistoryDto>().AfterMap((sourse, dto) =>
            {
                dto.FileStr = sourse.FileStr.Replace("@", ConfigurationManager.AppSettings["path"]);
            });
        }
    }
}

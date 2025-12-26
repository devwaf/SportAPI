using AutoMapper;
using SportsAPI.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsAPI.AppServices.SportTypes.Dto
{
    public class SportTypeAutoMapperProfile : Profile
    {
        /// <summary>
        /// 具体映射内容
        /// </summary>
        public SportTypeAutoMapperProfile()
        {
            CreateMap<CreateUpdateSportTypeDto, SportType>().AfterMap((dto, sourse) =>
            {
               
            });
            CreateMap<SportTrainingIntroduceUpdateDto, SportType>().AfterMap((dto, sourse) =>
            {

            });
            CreateMap<SportType, SportTypeDto>().AfterMap((sourse, dto) =>
            {
                dto.TrainingIntroduces = new List<TrainingIntroduce>
                {
                    new TrainingIntroduce
                    {
                        contenttitle = "训练目标",
                        contentmain = sourse.TrainingObjectives
                    },
                    new TrainingIntroduce
                    {
                        contenttitle = "训练内容",
                        contentmain = sourse.TrainingContent
                    },
                    new TrainingIntroduce
                    {
                        contenttitle = "训练规则",
                        contentmain = sourse.TrainingRules
                    }
                };
            });
            CreateMap<SportType, SportTypeShowDto>().AfterMap((sourse, dto) =>
            {
            });
        }
    }
}

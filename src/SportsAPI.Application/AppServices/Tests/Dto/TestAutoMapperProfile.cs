using AutoMapper;
using SportsAPI.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsAPI.AppServices.Tests.Dto
{
    public class TestAutoMapperProfile : Profile
    {
        /// <summary>
        /// 具体映射内容
        /// </summary>
        public TestAutoMapperProfile()
        {
            CreateMap<CreateUpdateTestDto, Test>();
            CreateMap<Test, TestDto>();
        }
    }
}

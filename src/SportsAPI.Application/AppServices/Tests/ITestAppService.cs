using Abp.Application.Services;
using Abp.Application.Services.Dto;
using SportsAPI.AppServices.Tests.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsAPI.AppServices.Tests
{
    public interface ITestAppService :
        ICrudAppService< //Defines CRUD methods 增删改查的方法
            TestDto, //Used to show books 展示对象
            Guid, //Primary key of the book entity 主键类型
            PagedAndSortedResultRequestDto, //Used for paging/sorting 分页排序
            CreateUpdateTestDto> //Used to create/update a book 创建
    {
    }
}

using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using SportsAPI.AppServices.SportHistorys.Dto;
using SportsAPI.AppServices.SportTypes;
using SportsAPI.AppServices.SportTypes.Dto;
using SportsAPI.Entities;
using SportsAPI.LocalTools.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SportsAPI.MyUtils.MyUtil;

namespace SportsAPI.AppServices.SportTypes
{
    [AbpAuthorize]
    public class SportTypeAppService : CrudAppService<
            SportType, //The Book entity
            SportTypeDto, //Used to show books
            long, //Primary key of the book entity
            PagedAndSortedResultRequestDto, //Used for paging/sorting
            CreateUpdateSportTypeDto>, //Used to create/update a book
            ISportTypeAppService
    {
        private readonly IRepository<SportType, long> _sportTypeEFRepository;
        private readonly IRepository<SportHistory, long> _sportHistoryEFRepository;

        public SportTypeAppService(IRepository<SportType, long> repository,
            IRepository<SportHistory, long> sportHistoryEFRepository) : base(repository)
        {
            _sportTypeEFRepository = repository;
            _sportHistoryEFRepository = sportHistoryEFRepository;

        }
        /// <summary>
        /// 获取运动类型名称
        /// </summary>
        /// <returns></returns>
        public async Task<List<SelectDto<long>>> GetSportTypeName()
        {
            var sportType = await _sportTypeEFRepository.GetAll()
                .Select(c => new SelectDto<long>(c.Id, c.SportTypeName)).ToListAsync();
            return sportType;
        }
        /// <summary>
        /// 修改运动介绍页面
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<bool> UpdateSportTrainingIntroduce(SportTrainingIntroduceUpdateDto input)
        {
            var sportType = await _sportTypeEFRepository.GetAsync(input.Id);
            if(string.IsNullOrEmpty(input.Image)) input.Image = sportType.Image;
            if (string.IsNullOrEmpty(input.VideoStr)) input.VideoStr = sportType.VideoStr;
            ObjectMapper.Map(input, sportType);
            return true;
        }
    }
}

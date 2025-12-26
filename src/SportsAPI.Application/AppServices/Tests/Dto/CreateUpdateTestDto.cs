using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsAPI.AppServices.Tests.Dto
{
    public class CreateUpdateTestDto: EntityDto<Guid>
    {
        /// <summary>
        /// 名称
        /// </summary>
        [Required(ErrorMessage = "书名不能为空")]
        public string Name { get; set; }
    }
}

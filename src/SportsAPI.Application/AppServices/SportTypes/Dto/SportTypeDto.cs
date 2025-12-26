using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsAPI.AppServices.SportTypes.Dto
{
    /// <summary>
    /// 展示
    /// </summary>
    public class SportTypeDto: FullAuditedEntityDto<long>
    {
        /// <summary>
        /// 类型名称
        /// </summary>
        public string SportTypeName { get; set; }
        /// <summary>
        /// 计数规则: 时间、次数
        /// </summary>
        public string CountingRule { get; set; }
        /// <summary>
        /// 计数单位： 时、分、秒、次、下
        /// </summary>
        public string CountingUnit { get; set; }
        /// <summary>
        /// 目标次数
        /// </summary>
        public float GoalCount { get; set; }
        /// <summary>
        /// 难度级别
        /// </summary>
        public int Level { get; set; } = 0;
        /// <summary>
        /// 预计耗时
        /// </summary>
        public string EstimatedTime { get; set; }
        /// <summary>
        /// 训练介绍
        /// </summary>
        public List<TrainingIntroduce> TrainingIntroduces { get; set; }
        /// <summary>
        /// 演示视频
        /// </summary>
        public string VideoStr { get; set; }
        /// <summary>
        /// 运动演示图片
        /// </summary>
        public string Image { get; set; }
    }
    
}

using Abp.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsAPI.Entities
{
    /// <summary>
    /// 运动类型 （应由系统定义不与客户端展示）
    /// </summary>
    [Table("SportType")]
    public class SportType : FullAuditedAggregateRoot<long>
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
        /// 难度级别
        /// </summary>
        public int Level { get; set; } = 0;
        /// <summary>
        /// 目标次数
        /// </summary>
        public float GoalCount { get; set; }
        /// <summary>
        /// 预计耗时
        /// </summary>
        public string EstimatedTime { get; set; }
        /// <summary>
        /// 训练目标
        /// </summary>
        public string TrainingObjectives { get; set; }
        /// <summary>
        /// 训练内容
        /// </summary>
        public string TrainingContent { get; set; }
        /// <summary>
        /// 训练规则
        /// </summary>
        public string TrainingRules { get; set; }
        /// <summary>
        /// 视频文件ID
        /// </summary>
        public Guid? VideoId { get; set; }   
        /// <summary>
        /// 演示视频
        /// </summary>
        public string VideoStr { get; set; }
        /// <summary>
        /// 颜色
        /// </summary>
        public string Color { get;set; }
        /// <summary>
        /// 运动演示图片
        /// </summary>
        public string Image { get; set; }
        /// <summary>
        /// 检测用的脚本文件名字
        /// </summary>
        public string PythonFileName { get; set; }
    }
}

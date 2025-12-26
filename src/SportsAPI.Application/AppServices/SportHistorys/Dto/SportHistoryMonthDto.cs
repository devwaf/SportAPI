using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsAPI.AppServices.SportHistorys.Dto
{
    public  class SportHistoryMonthDto
    {
        /// <summary>
        /// 运动名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 颜色
        /// </summary>
        public string Color { get; set; } 
        /// <summary>
        /// 曲线类型
        /// </summary>
        public string type { get; set; }
        /// <summary>
        /// 运动次数
        /// </summary>
        public List<float> Data { get; set; }
    }
    public class SportNameAndCountCountDto
    {
       
    }
    public class SportNameAndCountDto
    {
        /// <summary>
        /// 运动名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 运动次数
        /// </summary>
        public float Count { get; set; }
    }
    public class CurrentMonthCompareToLast
    {
        /// <summary>
        /// 运动名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 运动次数
        /// </summary>
        public float Count { get; set; }
        /// <summary>
        /// 比上个月多
        /// </summary>
        public float MoreThanLast { get; set; }
    }
    public class TodaySports
    {
        /// <summary>
        /// 运动名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 运动次数
        /// </summary>
        public float Count { get; set; }
        /// <summary>
        /// 目标次数
        /// </summary>
        public float GoalCount { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        public string unit { get; set; }    
    }
}

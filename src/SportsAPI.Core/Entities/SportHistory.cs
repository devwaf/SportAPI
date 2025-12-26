using Abp.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsAPI.Entities
{
    /// <summary>
    /// 运动历史记录
    /// </summary>
    public class SportHistory : FullAuditedAggregateRoot<long>
    {
        #region 废弃
        ///// <summary>
        ///// 用户ID 、创建用户即为当前用户
        ///// </summary>
        //public long UserId { get; set; }
        #endregion
        /// <summary>
        /// 运动类型
        /// </summary>
        public long SportType { get; set; }
        /// <summary>
        /// 有效数量（示例：高抬腿次数、俯卧撑数量）此处仅存数字方便统计、单位与运动类型关联
        /// </summary>
        public float EffectiveNum { get; set; }
        /// <summary>
        /// 视频名称
        /// </summary>
        public string VideoName { get; set; }
        /// <summary>
        /// 视频时长
        /// </summary>
        public string Duration { get; set; }
        /// <summary> 
        /// 视频第一秒时图片
        /// </summary>
        public string VideoImage { get; set; }
        /// <summary>
        /// 上传的文件 （多文件换成 FileListStr ）
        /// </summary>
        public string FileStr { get; set; }
        /// <summary>
        /// 文件ID
        /// </summary>
        public long? FileID { get; set; }
        /// <summary>
        /// 是否已检测过
        /// </summary>
        public int IsInspected { get; set; }
    }
}

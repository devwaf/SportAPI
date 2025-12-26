using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SportsAPI.MyUtils.MyUtil;

namespace SportsAPI.AppServices.SportHistorys.Dto
{
    public class SportHistoryShowDto
    {
        /// <summary>
        /// 运动类型
        /// </summary>
        public string SportTypeName { get; set; }
        /// <summary>
        /// 有效数量（示例：高抬腿次数、俯卧撑数量）此处仅存数字方便统计、单位与运动类型关联
        /// </summary>
        public float EffectiveNum { get; set; }
        /// <summary>
        /// 上传的文件 （多文件换成 FileListStr ）
        /// </summary>
        public string FileStr { get; set; }
        /// <summary>
        /// 是否已检测过
        /// </summary>
        public int IsInspected { get; set; }
    }
    public class SportHistoryVideoInputDto
    {
        /// <summary>
        /// 运动类型
        /// </summary>
        public long? SportType { get; set; }
        /// <summary>
        /// 评分
        /// </summary>
        public bool EffectiveNum { get; set; }
        /// <summary>
        /// 视频时长
        /// </summary>
        public bool Duration { get; set; }
        /// <summary>
        /// 时间
        /// </summary>
        public DateTime? time { get; set; }
        /// <summary>
        /// 是否时间降序
        /// </summary>
        public bool IsOrderByDescending { get; set; }
    }
    public class SportHistoryVideoShowDto
    {
        /// <summary>
        /// 运动历史Id
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 运动历史视频在FileManagement中的Id
        /// </summary>
        public long? FileId { get; set; }
        /// <summary>
        /// 视频名称
        /// </summary>
        public string VideoName { get; set; }
        /// <summary>
        /// 视频第一秒时图片
        /// </summary>
        public string VideoImage { get; set; }
        /// <summary>
        /// 上传的文件 （多文件换成 FileListStr ）
        /// </summary>
        public string FileStr { get; set; }
        /// <summary>
        /// 视频创建时间
        /// </summary>
        public DateTime? CreationTime { get; set; }
        /// <summary>
        /// 是否已检测过
        /// </summary>
        public int IsInspected { get; set; }
    }
}

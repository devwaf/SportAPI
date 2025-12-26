using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsAPI.AppServices.FileManagements.Dto
{
    /// <summary>
    /// 
    /// </summary>
    public class FileShowDto
    {
        /// <summary>
        /// fileId
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 文件名
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 调用路径
        /// </summary>
        public string Path { get; set; }
        /// <summary>
        /// 文件类型
        /// </summary>
        public string FileType { get; set; }
        /// <summary>
        /// 文件大小
        /// </summary>
        public string Size { get; set; }
        /// <summary>
        /// 第一帧图片
        /// </summary>
        public string CutImage { get; set; }
        /// <summary>
        /// 时长：格式hh:mm:ss
        /// </summary>
        public string TimeLength { get; set; }
        /// <summary>
        /// 运动类型
        /// </summary>
        public long? SportType { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class FileInspectShow
    { 
        /// <summary>
        /// 分数
        /// </summary>
        public int? Score { get; set; }
        /// <summary>
        /// 检测后的文件路径
        /// </summary>
        public string InspectedPath { get; set; }
        /// <summary>
        /// 错误提示信息
        /// </summary>
        public string Msg { get; set; }
    }
    public class VideoInfomationDto
    {
        /// <summary>
        /// 运动类型
        /// </summary>
        public string SportTypeName { get; set; }
        /// <summary>
        /// 有效数量（示例：高抬腿次数、俯卧撑数量）此处仅存数字方便统计、单位与运动类型关联
        /// </summary>
        public int? Score { get; set; }
        /// <summary>
        /// 视频时长
        /// </summary>
        public string TimeLength { get; set; }
        /// <summary>
        /// 上传的文件 （多文件换成 FileListStr ）
        /// </summary>
        public string RelativePath { get; set; }
    }
}

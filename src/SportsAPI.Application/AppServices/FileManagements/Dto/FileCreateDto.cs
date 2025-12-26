using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SportsAPI.MyUtils.MyUtil;

namespace SportsAPI.AppServices.FileManagements.Dto
{
    /// <summary>
    /// 文件创建对象
    /// </summary>
    public class FileCreateDto
    {
        /// <summary>
        /// 文件名
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 模块
        /// </summary>
        public string Module { get; set; }

        /// <summary>
        /// 评分
        /// </summary>
        public int? Score { get; set; }
        /// <summary>
        /// 时长：格式hh:mm:ss
        /// </summary>
        public string TimeLength { get; set; }
        /// <summary>
        /// 文件类型（后缀）
        /// </summary>
        public string FileType { get; set; }
        /// <summary>
        /// 内容类别：运动项目等等
        /// </summary>
        public long? SportType { get; set; }
        /// <summary>
        /// 文件大小
        /// </summary>
        public string Size { get; set; }
        /// <summary>
        /// 相对路径（防止线上服务器迁移或修改域名导致出错的问题）
        /// </summary>
        public string RelativePath { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public bool IsActive { get; set; }
        /// <summary>
        /// 视频图片
        /// </summary>
        public string CutImage { get; set; }
    }
    public class FileDto
    {
        /// <summary>
        /// fileId
        /// </summary>
        public long Id;
        /// <summary>
        /// 文件名
        /// </summary>
        public string FileName;
        /// <summary>
        /// 调用路径
        /// </summary>
        public string Path;
        /// <summary>
        /// 文件类型
        /// </summary>
        public string Type;
        /// <summary>
        /// 文件大小
        /// </summary>
        public string Size;
        /// <summary>
        /// 评分
        /// </summary>
        public int? Score { get; set; }
        /// <summary>
        /// 时长：格式hh:mm:ss
        /// </summary>
        public string TimeLength { get; set; }
    }
    public class TagDto
    {
        /// <summary>
        /// 类型： 项目 公司 任务 阶段
        /// </summary>
        public string Type;
        /// <summary>
        /// 类型对应名：项目名 公司名
        /// </summary>
        public string Label;
        /// <summary>
        /// 类型对应Id：项目Id 公司Id
        /// </summary>
        public string Value;
        public TagDto(string type, string value)
        {
            this.Type = type;
            this.Value = value;
        }
        public TagDto(string type, string label, string value)
        {
            this.Type = type;
            this.Label = label;
            this.Value = value;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class FileQueryDto : PageInputDto
    {
        /// <summary>
        /// 运动类型
        /// </summary>
        public int? SportType { get; set; }
    }
}

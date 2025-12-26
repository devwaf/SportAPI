using Abp.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsAPI.Entities
{
    /// <summary>
    /// 上传的文件管理
    /// </summary>
    public class FileManage : FullAuditedAggregateRoot<long>
    {
        /// <summary>
        /// 文件名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 模块
        /// </summary>
        public string Module { get; set; }
        /// <summary>
        /// 视频截图
        /// </summary>
        public string CutImage { get; set; }
        /// <summary>
        /// 评分
        /// </summary>
        public int? Score { get; set; }
        /// <summary>
        /// 时长
        /// </summary>
        public string TimeLength { get; set; }
        /// <summary>
        /// 文件类型
        /// </summary>
        public string FileType { get; set; }
        /// <summary>
        /// 内容类别：运动项目等等
        /// </summary>
        public long SportType { get; set; }
        /// <summary>
        /// 文件大小
        /// </summary>
        public string Size { get; set; }
        /// <summary>
        /// 相对路径（防止线上服务器迁移或修改域名导致出错的问题）
        /// </summary>
        public string RelativePath { get; set; }
        /// <summary>
        /// 检测后的视频相对路径
        /// </summary>
        public string InspectedPath { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public bool IsActive { get; set; }
    }
}

using Microsoft.International.Converters.PinYinConverter;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SportsAPI.LocalTools
{
    /// <summary>
    /// 工具类
    /// </summary>
    public class LocalTool
    {
        #region 将汉字转化成首拼 
        /// <summary>
        /// 获取首字母
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static string GetFristOne(string name)
        {
            string strTemp = "";
            int iLen = name.Length;

            for (int i = 0; i <= iLen - 1; i++)
            {
                if (!Regex.IsMatch(name.Substring(i, 1), @"[\u4E00-\u9FA5]+$"))
                {
                    continue;
                }
                strTemp += GetCharSpellCode(name.Substring(i, 1));
            }
            return strTemp;
        }
        /// <summary>
        /// 单个字符转化
        /// </summary>
        /// <param name="c"></param>
        /// <returns></returns>
        private static string GetCharSpellCode(string c)
        {
            char Initial = Convert.ToChar(c.Substring(0, 1));//得出首字母
            ChineseChar chn = new ChineseChar(Initial);
            string Initial1 = chn.Pinyins[0].Substring(0, 1);
            return Initial1;
        }
        #endregion
        #region 创建图片
        /// <summary>
        /// 创建图片
        /// </summary>
        /// <param name="imageName"></param>
        /// <param name="path"></param>
        /// <param name="timestamp"></param>
        public static string CreateImage(string imageName, string path, string timestamp)
        {
            string name = imageName + "_" + timestamp + ".jpg";
            SKBitmap bmp = new SKBitmap(128, 128);
            string str = imageName.Substring(imageName.Length - 2, 2);
            using (SKCanvas canvas = new SKCanvas(bmp))
            {
                SKColor[] color = new SKColor[] { new SKColor(161, 136, 127), new SKColor(255, 138, 31) };
                Random r = new Random();
                int num = r.Next(color.Length);
                canvas.DrawColor(color[num]); // colors是图片背景颜色集合，这里代码就不贴出来了，随机找一个
                using (SKPaint sKPaint = new SKPaint())
                {
                    sKPaint.Color = SKColors.White;//字体颜色
                    sKPaint.TextSize = 50;//字体大小
                    sKPaint.IsAntialias = true;//开启抗锯齿                
                    sKPaint.Typeface = SKTypeface.FromFamilyName("宋体", SKTypefaceStyle.Normal);//字体
                    SKRect size = new SKRect();
                    sKPaint.MeasureText(str, ref size);//计算文字宽度以及高度
                    float temp = (128 - size.Size.Width) / 2;
                    float temp1 = (128 - size.Size.Height) / 2;
                    canvas.DrawText(str, temp, temp1 - size.Top, sKPaint);//画文字
                }
                //保存成图片文件
                using (SKImage img = SKImage.FromBitmap(bmp))
                {
                    using (SKData p = img.Encode(SKEncodedImageFormat.Jpeg, 100))
                    {
                        if (!Directory.Exists(path))
                        {
                            Directory.CreateDirectory(path);
                        }
                        using (var stream = File.Create(Path.Combine(path, name)))
                        {
                            stream.Write(p.ToArray(), 0, p.ToArray().Length);
                        }
                    }
                }
            }
            return Path.Combine(path, name);
        }
        #endregion
        #region 字符数组 <=> 字符串
        /// <summary>
        /// 数组转换成单个字符串
        /// </summary>
        /// <param name="strs"></param>
        /// <returns></returns>
        public static string ListToString1(List<string> strs)
        {
            string res = "";
            foreach (string str in strs)
            {
                if (string.IsNullOrEmpty(res))
                    res = str;
                else
                    res = res + ";" + str;
            }
            return res;
        }
        /// <summary>
        /// 单个字符串转换成数组
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static List<string> StringToList1(string str)
        {
            if (!string.IsNullOrEmpty(str))
            {
                string[] arr = str.Split(';');//分割字符串
                return new List<string>(arr);
            }
            else
                return new List<string>();
        }
        #endregion
        #region 字符串转数字
        /// <summary>
        /// 字符串转数字
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static double StringToNum(string str)
        {
            if (string.IsNullOrEmpty(str))//字符为空
            {
                str = "0";
                return Convert.ToDouble(str);
            }
            else if (!str.Contains("."))//字符不为空且不包含小数点
            {
                string strnum = Regex.Replace(str, @"[^\d]", "");
                //string strnum = Regex.Replace(str, @"[^0-9]+", "");
                if (string.IsNullOrEmpty(strnum))
                {
                    strnum = "0";
                }
                return Convert.ToDouble(strnum);
            }
            else
            {//字符不为空且包含小数点
                string strnum = Regex.Replace(str, @"[^\d.\d]", "");
                return Convert.ToDouble(strnum);
            }
        }
        #endregion
        #region 时间戳
        /// <summary>
        /// 时间戳
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static long GetTimeStamp(DateTime dt)
        {
            DateTime dateStart = new DateTime(1970, 1, 1, 0, 0, 0);
            double timeStamp = Convert.ToDouble((dt - dateStart).TotalSeconds) * 1000;
            return (long)timeStamp;
        }
        #endregion
        #region 获得AppSettings的值
        /// <summary>
        /// 获得AppSettings的值
        /// </summary>
        /// <param name="settingName"></param>
        /// <returns></returns>
        public static string GetAppSettings(string settingName)
        {
            return ConfigurationManager.AppSettings[settingName];
        }
        #endregion
        #region 文件大小
        /// <summary>
        /// 文件大小
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        public static string GetFileSize(long bytes)
        {
            if (bytes < 1000)
                return bytes + "bytes";
            if (bytes / 1024.0 < 1000)
                return Math.Round(bytes / 1024.0, 2) + "KB";
            if (bytes / 1024.0 / 1024.0 < 1000)
                return Math.Round(bytes / 1024.0 / 1024.0, 2) + "MB";
            if (bytes / 1024.0 / 1024.0 / 1024.0 < 1000)
                return Math.Round(bytes / 1024.0 / 1024.0 / 1024.0, 2) + "GB";
            return Math.Round(bytes / 1024.0 / 1024.0 / 1024.0 / 1024.0, 2) + "TB";
        }
        #endregion
        #region 文件类型统一转换
        /// <summary>
        /// 文件类型转换
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static string FileTypeTFM(string type)
        {
            string res = type.ToLower();
            if (res == ".pdf")
            {
                res = "PDF文档";
            }
            else if (res == ".ppt" || res == ".pptx")
            {
                res = "PPT文档";
            }
            else if (res == ".xls" || res == ".xlsx")
            {
                res = "Excel文档";
            }
            else if (res == ".doc" || res == ".docx")
            {
                res = "word文档";
            }
            else if (res == ".jpg" || res == ".jpeg" || res == ".png" || res == ".gif" || res == ".tiff" || res == ".svg")
            {
                res = "图片";
            }
            else if (res == ".mp4")
            {
                res = "视频";
            }
            else if (res == "文件夹")
            {
                res = "文件夹";
            }
            else
            {
                res = "其他";
            }
            return res;
        }
        #endregion
        #region 时间字符串输出(前端显示部分)
        /// <summary>
        /// 时间字符串输出统一(type默认0)
        /// </summary>
        /// <param name="time"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static string TimeFormatStr(DateTime time, int type)
        {
            switch (type)
            {
                case 1:
                    return time.ToString("yyyy-MM-dd HH:mm:ss");
                case 2:
                    return time.ToString("yyyy.MM.dd");
                case 3:
                    return time.ToString("yyyy-MM-dd");
                case 4:
                    return time.ToString("yyyy年MM月dd日");
                case 5:
                    return time.ToString("yyyy-MM-dd HH:mm");
                default:
                    return time.ToString("yyyy-MM-dd");
            }
        }
        /// <summary>
        /// 拼接两个时间字符串(type默认0)
        /// </summary>
        /// <param name="time1"></param>
        /// <param name="time2"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static string TwoTimeFormatStr(DateTime time1, DateTime time2, int type)
        {
            return TimeFormatStr(time1, 2) + "-" + TimeFormatStr(time2, 2);
        }
        #endregion

    }
}

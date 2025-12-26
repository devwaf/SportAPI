using Microsoft.AspNetCore.Hosting;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsAPI.MyUtils
{
    /// <summary>
    /// 图片帮助类
    /// </summary>
    public class ImageHelper
    {
        private string ffmpegPath = "ffmpeg//bin//ffmpeg.exe";
        #region 创建图片
        /// <summary>
        /// 创建图片
        /// </summary>
        /// <param name="imageName">图片的文字</param>
        /// <param name="path">图片保存文件夹路径</param>
        /// <param name="timestamp"></param>
        public static string CreateImage(string imageName, string path, string timestamp)
        {
            string name = timestamp + ".jpg";
            SKBitmap bmp = new(128, 128);
            //取最多两个字
            string str = imageName.Substring(imageName.Length - 2, 2);
            using (SKCanvas canvas = new(bmp))
            {
                SKColor[] color = { new SKColor(161, 136, 127), new SKColor(255, 138, 31) };
                Random r = new();
                int num = r.Next(color.Length);
                canvas.DrawColor(color[num]); // colors是图片背景颜色集合，这里代码就不贴出来了，随机找一个
                using (SKPaint sKPaint = new())
                {
                    sKPaint.Color = SKColors.White;//字体颜色
                    sKPaint.TextSize = 50;//字体大小
                    sKPaint.IsAntialias = true;//开启抗锯齿
                    // 无法正确获得字体
                    //sKPaint.Typeface = SKTypeface.FromFamilyName("宋体", SKFontStyle.Normal);//字体
                    //方法1 获取宋体在字体集合中的下标（用于指定字体）
                    var index = SKFontManager.Default.FontFamilies.ToList().IndexOf("宋体");
                    // 创建宋体字形
                    sKPaint.Typeface = SKFontManager.Default.GetFontStyles(index).CreateTypeface(0);
                    //方法2 获得包含该 字 的字体（能用就行）
                    //var fontManager = SKFontManager.Default;
                    //var emojiTypeface = fontManager.MatchCharacter('时');
                    SKRect size = new();
                    sKPaint.MeasureText(str, ref size);//计算文字宽度以及高度
                    float temp = (128 - size.Size.Width) / 2;
                    float temp1 = (128 - size.Size.Height) / 2;
                    canvas.DrawText(str, temp, temp1 - size.Top, sKPaint);//画文字
                }
                //保存成图片文件
                using SKImage img = SKImage.FromBitmap(bmp);
                using SKData p = img.Encode(SKEncodedImageFormat.Jpeg, 100);
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                using var stream = File.Create(Path.Combine(path, name));
                stream.Write(p.ToArray(), 0, p.ToArray().Length);
            }
            return Path.Combine(path, name);
        }
        #endregion
        /// <summary>
        /// 获取视频的第一帧图片
        /// </summary>
        /// <param name="videoPath"></param>
        /// <param name="resolvingPower"></param>
        /// <param name="imagePath"></param>
        /// <returns></returns>
        public string GetPicFromVideo(string env, string videoPath,string resolvingPower,string imagePath)
        {
            var ffmpeg = Path.Combine(env, ffmpegPath);
            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.WindowStyle = ProcessWindowStyle.Hidden;
            startInfo.Arguments = " -i " + videoPath  //视频路径
                                 + " -y -f image2 -ss " + 1  //设置开始获取帧的视频时间
                                 + " -t 0.001 -s " + resolvingPower //设置图片的分辨率
                                 + " " + imagePath; //输出的图片文件名，路径前必须有空格
            startInfo.UseShellExecute = false;
            startInfo.CreateNoWindow = true;
            startInfo.FileName = ffmpeg;
            startInfo.WindowStyle = ProcessWindowStyle.Hidden;

            Process proc = new Process();
            proc.StartInfo = startInfo;
            proc.Start();
            proc.WaitForExit();//不等待完成就不调用此方法
            proc.Close();
            proc.Dispose();
            return videoPath;
        }
        /// <summary>
        /// 将视频文件转成mp4
        /// </summary>
        /// <param name="videoPath"></param>
        /// <param name="outputPath"></param>
        /// <returns></returns>
        public  string TransMp4(string env,string videoPath,string outputPath)
        {
            var ffmpeg = Path.Combine(env, ffmpegPath);
            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.WindowStyle = ProcessWindowStyle.Hidden;
            startInfo.Arguments = " -i " + videoPath + " " + outputPath + "&exit"; //输出的图片文件名，路径前必须有空格
            startInfo.UseShellExecute = false;
            startInfo.CreateNoWindow = true;
            startInfo.FileName = ffmpeg;
            startInfo.WindowStyle = ProcessWindowStyle.Hidden;

            Process proc = new Process();
            proc.StartInfo = startInfo;
            proc.Start();
            proc.WaitForExit();//不等待完成就不调用此方法
            proc.Close();
            proc.Dispose();
            return outputPath;
        }
        /// <summary>
        /// 获取时长
        /// </summary>
        /// <param name="videoPath"></param>
        /// <returns></returns>
        public  string GetDuration(string env,string videoPath)
        {
            var ffmpeg = Path.Combine(env, ffmpegPath);
            Process p = new Process();
            p.StartInfo.FileName = ffmpeg;
            p.StartInfo.UseShellExecute = false;    //是否使用操作系统shell启动
            p.StartInfo.RedirectStandardInput = true;//接受来自调用程序的输入信息
            p.StartInfo.RedirectStandardOutput = true;//由调用程序获取输出信息
            p.StartInfo.RedirectStandardError = true;//重定向标准错误输出
            p.StartInfo.CreateNoWindow = false;//不显示程序窗口
            p.StartInfo.Arguments = " -i " + videoPath;
            p.Start();//启动程序
            //向cmd窗口发送输入信息
            StreamReader read = p.StandardError;
            p.WaitForExit();//不等待完成就不调用此方法
            p.Close();
            p.Dispose();
            var result = read.ReadToEnd();
            var duration = result.Substring(result.IndexOf("Duration: ") + ("Duration: ").Length, ("00:00:00").Length);
            return duration;
        }
    }
}

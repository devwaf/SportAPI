using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SportsAPI.MyUtils
{
    /// <summary>
    /// 命令执行
    /// </summary>
    public class CommandHelper
    {
        /// <summary>
        /// 执行命令
        /// </summary>
        /// <returns></returns>
        public static string ExecuteCommand(string command)
        {

            try {
                using Process pc = new();
                // 命令执行完自动退出
                //command = command.Trim().TrimEnd('&') + "&exit";

                pc.StartInfo.FileName = "cmd.exe";
                pc.StartInfo.UseShellExecute = false;   //是否使用操作系统shell启动 
                pc.StartInfo.CreateNoWindow = true;   //是否在新窗口中启动该进程的值 (不显示程序窗口)
                pc.StartInfo.RedirectStandardInput = true;  // 接受来自调用程序的输入信息 
                pc.StartInfo.RedirectStandardOutput = true;  // 由调用程序获取输出信息
                pc.StartInfo.RedirectStandardError = true;  //重定向标准错误输出
                pc.Start();

                pc.StandardInput.WriteLine(command);
                pc.StandardInput.AutoFlush = true;
                pc.StandardInput.WriteLine("exit");

                // 获取打印结果
                string logs = pc.StandardOutput.ReadToEnd()+ " Eorro: "+ pc.StandardError.ReadToEnd();

                pc.WaitForExit();
                pc.Close();
                return logs;
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }

        /// <summary>
        /// 获取 $ $ 符号中的字符
        /// 此方法调用程序必须将返回结果包裹在$$之间
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public static string GetResultFromStr(string command)
        {
            string pattern = @"\$.*?\$";//匹配模式
            Regex regex = new(pattern, RegexOptions.IgnoreCase);
            string res = ExecuteCommand(command);
            MatchCollection matches = regex.Matches(res);
            StringBuilder sb = new();//存放匹配结果
            foreach (Match match in matches)
            {
                // Trim 删除不要的字符
                string value = match.Value.Trim('$');
                sb.Append(value);
            }
            return sb.ToString();
        }
    }
}

using Abp.Domain.Repositories;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SportsAPI.Entities;
using SportsAPI.MyUtils;
using Abp.Application.Services;
using SportsAPI.AppServices.Tests.Dto;
using Abp.Application.Services.Dto;
using SportsAPI.LocalTools;
using Abp.Authorization;

namespace SportsAPI.AppServices.Tests
{
    /// <summary>
    /// 关键字替换方法管理
    /// </summary>
    [AbpAuthorize]
    public class TestAppService :
        CrudAppService<
            Test, //The Book entity
            TestDto, //Used to show books
            Guid, //Primary key of the book entity
            PagedAndSortedResultRequestDto, //Used for paging/sorting
            CreateUpdateTestDto>, //Used to create/update a book
            ITestAppService
    {
        private readonly IWebHostEnvironment _env;
        /// <summary>
        /// 构造函数
        /// </summary>
        public TestAppService(
            IWebHostEnvironment env,
            IRepository<Test, Guid> repository): base(repository)
        {
            _env = env;
        }

        public List<string> Test()
        {

            return new List<string>()
            {
                _env.ContentRootPath,
                _env.WebRootPath,
                _env.ApplicationName,
                _env.EnvironmentName
            };
        }
        public void Test1(string name)
        {
            ImageHelper.CreateImage(name, _env.WebRootPath,MyUtil.GetTimeStamp(DateTime.Now).ToString());
        }
        public DateLocal TestDateLocal()
        {
            return new DateLocal
            {
                DateTimeOffset = DateTimeOffset.Now,
                DateTime = DateTime.Now,
                Local = DateTimeOffset.Now.ToLocalTime(),
            };
        }

        /// <summary>
        /// 命令测试
        /// </summary>
        /// <param name="pyPath">python 文件路径</param>
        /// <param name="inputPath">检测文件路径</param>
        /// <param name="outputPath">输出文件路径</param>
        /// <param name="i"></param>
        /// <returns></returns>
        public string TestCom(string pyPath, string inputPath, string outputPath, int i)
        {
            //string pyPath = @"D:\网站\服务\SportsAPI\wwwroot\PyUtils\downup.py";
            //string inputPath = @"D:\网站\服务\SportsAPI\wwwroot\PyUtils\input\a9e9618dd711e3443e6abc24739fcb5e.mp4";
            //string outputPath = @"D:\网站\服务\SportsAPI\wwwroot\PyUtils\output\cameratest.mp4";
            string com = $"{LocalTool.GetAppSettings("PythonExePath")} {pyPath} -i {inputPath} -o {outputPath}";


            //string pyPath = @"D:\Desktop\测试项目\PyTest\test.py";
            //string com = $"python {pyPath}";
            //return com;
            if (i == 1)
                return CommandHelper.GetResultFromStr(com);
            else if(i == 2)
                return CommandHelper.ExecuteCommand(com);
            else
                return "?";
        }

        public class DateLocal
        {
            public DateTimeOffset DateTimeOffset { get; set; }
            public DateTime DateTime { get; set; }
            public DateTimeOffset Local { get; set; }
        }

    }

    internal struct NewStruct
    {
        public string Item1;
        public string pyPath;
        public string inputPath;
        public string outputPath;

        public NewStruct(string item1, string pyPath, string inputPath, string outputPath)
        {
            Item1 = item1;
            this.pyPath = pyPath;
            this.inputPath = inputPath;
            this.outputPath = outputPath;
        }

        public override bool Equals(object obj)
        {
            return obj is NewStruct other &&
                   Item1 == other.Item1 &&
                   pyPath == other.pyPath &&
                   inputPath == other.inputPath &&
                   outputPath == other.outputPath;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Item1, pyPath, inputPath, outputPath);
        }

        public void Deconstruct(out string item1, out string pyPath, out string inputPath, out string outputPath)
        {
            item1 = Item1;
            pyPath = this.pyPath;
            inputPath = this.inputPath;
            outputPath = this.outputPath;
        }

        public static implicit operator (string, string pyPath, string inputPath, string outputPath)(NewStruct value)
        {
            return (value.Item1, value.pyPath, value.inputPath, value.outputPath);
        }

        public static implicit operator NewStruct((string, string pyPath, string inputPath, string outputPath) value)
        {
            return new NewStruct(value.Item1, value.pyPath, value.inputPath, value.outputPath);
        }
    }
}

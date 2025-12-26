using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Abp.Modules;
using Abp.Reflection.Extensions;
using SportsAPI.Configuration;

namespace SportsAPI.Web.Host.Startup
{
    [DependsOn(
       typeof(SportsAPIWebCoreModule))]
    public class SportsAPIWebHostModule: AbpModule
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfigurationRoot _appConfiguration;

        public SportsAPIWebHostModule(IWebHostEnvironment env)
        {
            _env = env;
            _appConfiguration = env.GetAppConfiguration();
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(SportsAPIWebHostModule).GetAssembly());
        }
    }
}

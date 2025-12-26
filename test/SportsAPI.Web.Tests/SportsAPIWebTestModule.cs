using Abp.AspNetCore;
using Abp.AspNetCore.TestBase;
using Abp.Modules;
using Abp.Reflection.Extensions;
using SportsAPI.EntityFrameworkCore;
using SportsAPI.Web.Startup;
using Microsoft.AspNetCore.Mvc.ApplicationParts;

namespace SportsAPI.Web.Tests
{
    [DependsOn(
        typeof(SportsAPIWebMvcModule),
        typeof(AbpAspNetCoreTestBaseModule)
    )]
    public class SportsAPIWebTestModule : AbpModule
    {
        public SportsAPIWebTestModule(SportsAPIEntityFrameworkModule abpProjectNameEntityFrameworkModule)
        {
            abpProjectNameEntityFrameworkModule.SkipDbContextRegistration = true;
        } 
        
        public override void PreInitialize()
        {
            Configuration.UnitOfWork.IsTransactional = false; //EF Core InMemory DB does not support transactions.
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(SportsAPIWebTestModule).GetAssembly());
        }
        
        public override void PostInitialize()
        {
            IocManager.Resolve<ApplicationPartManager>()
                .AddApplicationPartsIfNotAddedBefore(typeof(SportsAPIWebMvcModule).Assembly);
        }
    }
}
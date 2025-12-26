using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;
using SportsAPI.Authorization;

namespace SportsAPI
{
    [DependsOn(
        typeof(SportsAPICoreModule), 
        typeof(AbpAutoMapperModule))]
    public class SportsAPIApplicationModule : AbpModule
    {
        public override void PreInitialize()
        {
            Configuration.Authorization.Providers.Add<SportsAPIAuthorizationProvider>();
        }

        public override void Initialize()
        {
            var thisAssembly = typeof(SportsAPIApplicationModule).GetAssembly();

            IocManager.RegisterAssemblyByConvention(thisAssembly);

            Configuration.Modules.AbpAutoMapper().Configurators.Add(
                // Scan the assembly for classes which inherit from AutoMapper.Profile
                cfg => cfg.AddMaps(thisAssembly)
                //{
                //    cfg.AddMaps(thisAssembly);
                //    cfg.CreateMap<CreateUpdateTestDto, Test>();
                //    cfg.CreateMap<Test, TestDto>();
                //}
            );
        }
    }
}

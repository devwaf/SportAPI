using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using SportsAPI.Configuration;
using SportsAPI.Web;

namespace SportsAPI.EntityFrameworkCore
{
    /* This class is needed to run "dotnet ef ..." commands from command line on development. Not used anywhere else */
    public class SportsAPIDbContextFactory : IDesignTimeDbContextFactory<SportsAPIDbContext>
    {
        public SportsAPIDbContext CreateDbContext(string[] args)
        {
            var builder = new DbContextOptionsBuilder<SportsAPIDbContext>();
            var configuration = AppConfigurations.Get(WebContentDirectoryFinder.CalculateContentRootFolder());

            SportsAPIDbContextConfigurer.Configure(builder, configuration.GetConnectionString(SportsAPIConsts.ConnectionStringName));

            return new SportsAPIDbContext(builder.Options);
        }
    }
}

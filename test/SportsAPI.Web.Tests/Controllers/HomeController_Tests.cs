using System.Threading.Tasks;
using SportsAPI.Models.TokenAuth;
using SportsAPI.Web.Controllers;
using Shouldly;
using Xunit;

namespace SportsAPI.Web.Tests.Controllers
{
    public class HomeController_Tests: SportsAPIWebTestBase
    {
        [Fact]
        public async Task Index_Test()
        {
            await AuthenticateAsync(null, new AuthenticateModel
            {
                UserNameOrEmailAddress = "admin",
                Password = "123456"
            });

            //Act
            var response = await GetResponseAsStringAsync(
                GetUrl<HomeController>(nameof(HomeController.Index))
            );

            //Assert
            response.ShouldNotBeNullOrEmpty();
        }
    }
}
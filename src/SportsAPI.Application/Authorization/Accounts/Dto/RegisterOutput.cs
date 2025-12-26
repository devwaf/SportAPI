using SportsAPI.Authorization.Users;

namespace SportsAPI.Authorization.Accounts.Dto
{
    public class RegisterOutput
    {
        public bool CanLogin { get; set; }
        public string Msg { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace SportsAPI.Users.Dto
{
    public class ChangeUserLanguageDto
    {
        [Required]
        public string LanguageName { get; set; }
    }
}
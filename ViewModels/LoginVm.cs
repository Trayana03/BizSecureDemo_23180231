using System.ComponentModel.DataAnnotations;
namespace BizSecureDemo_23180231.ViewModels
{
    public class LoginVm
    {
        [Required, EmailAddress]
        public string Email { get; set; } = "";
        [Required]
        public string Password { get; set; } = "";

    }
}

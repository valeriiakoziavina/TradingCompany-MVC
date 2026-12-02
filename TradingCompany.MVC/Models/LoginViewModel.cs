using System.ComponentModel.DataAnnotations;
using TradingCompany.BL;

namespace TradingCompany.MVC.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Введіть логін.")]
    [StringLength(AuthService.LoginMaxLength, ErrorMessage = "Логін не довший за {1} символів.")]
    [Display(Name = "Логін")]
    public string Login { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть пароль.")]
    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}

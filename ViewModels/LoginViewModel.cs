using System.ComponentModel.DataAnnotations;

namespace DashboardSystem.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Username is required.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(100, MinimumLength = 4, ErrorMessage = "Password must be between 4 and 100 characters.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}

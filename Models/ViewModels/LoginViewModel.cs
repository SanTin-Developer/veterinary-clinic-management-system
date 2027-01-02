using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.Models.ViewModels;

public class LoginViewModel
{
    [Required]
    [Display(Name = "Email or username")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Remember me")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}

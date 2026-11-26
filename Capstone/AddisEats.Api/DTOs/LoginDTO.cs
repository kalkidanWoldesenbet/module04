using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.DTOs;

public class LoginDTO
{
    [Required]
    [RegularExpression(@"^(\+251|0)[79]\d{8}$", ErrorMessage = "Phone number must be like 0912345678 or +251912345678.")]
    public string Phone { get; set; } = string.Empty;
    [Required]
    public string Password { get; set; } = string.Empty;
}
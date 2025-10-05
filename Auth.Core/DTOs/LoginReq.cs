using System.ComponentModel.DataAnnotations;

namespace Auth.Core.DTOs;

public class LoginReq
{
    [Required(ErrorMessage = "Email обязательно")]
    public string Email { get; set; }
    [Required(ErrorMessage = "Password обязательно")]
    public string Password { get; set; }
}

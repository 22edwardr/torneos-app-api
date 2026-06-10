using System.ComponentModel.DataAnnotations;

namespace DTO;

public class LoginInputDTO
{
    [Required(ErrorMessage = "Email no puede ir vacio")]
    [EmailAddress(ErrorMessage = "Email no tiene el formato adecuado")]
    public string Email { get; set; }
    [Required(ErrorMessage = "Password no puede ir vacio")]
    public string Password { get; set; }
}

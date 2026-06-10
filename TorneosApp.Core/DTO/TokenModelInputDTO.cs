using System.ComponentModel.DataAnnotations;

namespace DTO;

public class TokenModelInputDTO
{
    [Required(ErrorMessage = "Token es obligatorio")]
    public string? Token { get; set; }
    [Required(ErrorMessage = "Token de refresh es obligatorio")]
    public string? RefreshToken { get; set; }
}

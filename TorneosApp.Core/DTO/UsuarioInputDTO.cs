using System.ComponentModel.DataAnnotations;

namespace DTO;

public class UsuarioInputDTO
{
    [Required(ErrorMessage = "Id de usuario es obligatorio")]
    public Guid Id {get; set;}
}
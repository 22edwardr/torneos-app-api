using System.ComponentModel.DataAnnotations;

namespace DTO;

public class UsuarioCompeticionInputDTO
{
    [Required(ErrorMessage = "Id Usuario es obligatorio")]
    public Guid IdUsuario {get; set;}
    [Required(ErrorMessage = "Id Competicion es obligatorio")]
    public long? IdCompeticion {get; set;}
    [Required(ErrorMessage = "Season es obligatorio")]
    public int? Season {get; set;}
}
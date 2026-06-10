using System.ComponentModel.DataAnnotations;

namespace DTO;

public class UsuarioPartidoCompeticionPrediccionInputDTO
{
    [Required(ErrorMessage = "El Id Usuario es obligatorio")]
    public Guid? IdUsuario {get; set;}
    [Required(ErrorMessage = "El Id del partido es obligatorio")]
    public long? IdPartidoCompeticion {get;set;}
    [Required(ErrorMessage = "El Marcador local es obligatorio")]
    public int? MarcadorLocal {get; set;}
    [Required(ErrorMessage = "El Marcador visitante es obligatorio")]
    public int? MarcadorVisitante {get; set;}
}
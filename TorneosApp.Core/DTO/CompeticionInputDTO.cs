using System.ComponentModel.DataAnnotations;

namespace DTO;

public class CompeticionInputDTO
{
    [Required(ErrorMessage = "El Id de competencia es obligatorio")]
    public long? Id {get; set;}
    [Required(ErrorMessage = "El season de competencia es obligatorio")]
    public int? Season {get; set;}
}
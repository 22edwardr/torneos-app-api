
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities;

public class EquipoCompeticion
{
    public required long IdCompeticion {get; set;}
    public required int Season {get; set;}
    public required long IdEquipo {get;set;}
    [StringLength(50)]
    public string? Fase{get;set;}

    public virtual Competicion? Competicion {get; set;}
    [ForeignKey("IdEquipo")]
    public virtual Equipo? Equipo {get; set;}
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities;

public class PartidoCompeticion : IEquatable<PartidoCompeticion>
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long Id {get; set;}
    public required long IdCompeticion{get;set;}
    public required int Season {get; set;}
    public long? IdEquipoLocal{get;set;}
    public long? IdEquipoVisitante {get; set;}
    public long? IdGanador {get; set;}
    public int? MarcadorLocal {get; set;}
    public int? MarcadorVisitante {get; set;}
    public required DateTime Fecha {get; set;}
     [StringLength(50)]
    public required string Fase {get; set;}
     [StringLength(50)]
    public required string Estatus {get; set;}

    public virtual Competicion? Competicion {get; set;}
    [ForeignKey("IdEquipoLocal")]
    public virtual Equipo? EquipoLocal {get; set;}
    [ForeignKey("IdEquipoVisitante")]
    public virtual Equipo? EquipoVisitante {get; set;}
    [ForeignKey("IdGanador")]
    public virtual Equipo? EquipoGanador {get; set;}

    public override bool Equals(object? obj)
    {
        return Equals(obj as PartidoCompeticion);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id,IdCompeticion);
    }
    
    public bool Equals(PartidoCompeticion? other)
    {
        if(other is null) return false;
        if(ReferenceEquals(this,other)) return true;

        return Id == other.Id && IdCompeticion == other.IdCompeticion && Season == other.Season;
    }
}
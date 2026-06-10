using System.ComponentModel.DataAnnotations.Schema;
using IdentityEntities;

namespace Entities;

public class UsuarioCompeticion
{

    public required Guid IdUsuario{get; set;}
    public required long IdCompeticion {get; set;}
    public required int Season {get; set;}
    public required int Puntos {get;set;}
    public long? IdEquipoGanador {get; set;}
    
    [ForeignKey("IdUsuario")]
    public virtual Usuario? Usuario {get;set;}
    public virtual Competicion? Competicion {get; set;}
    [ForeignKey("IdEquipoGanador")]
    public virtual Equipo? EquipoGanador {get; set;}


}
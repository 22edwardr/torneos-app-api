using System.ComponentModel.DataAnnotations.Schema;
using IdentityEntities;

namespace Entities;

public class UsuarioPartidoCompeticionPrediccion
{
    public required Guid IdUsuario {get; set;}
    public required long IdPartidoCompeticion {get;set;}
    public required int MarcadorLocal {get; set;}
    public required int MarcadorVisitante {get; set;}
    public required DateTime FechaInsercion {get; set;}
    public DateTime? FechaModificacion {get; set;}

    [ForeignKey("IdUsuario")]
    public virtual Usuario? Usuario {get; set;}
    [ForeignKey("IdPartidoCompeticion")]
    public virtual PartidoCompeticion? PartidoCompeticion {get; set;}



}
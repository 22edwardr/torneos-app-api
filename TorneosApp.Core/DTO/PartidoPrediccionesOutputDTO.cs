using Entities;

namespace DTO;

public class PartidoPrediccionesOutputDTO
{
    public required PartidoCompeticion Partido {get; set;}
    public UsuarioPartidoCompeticionPrediccion? Prediccion {get; set;}
}
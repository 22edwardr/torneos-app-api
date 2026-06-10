using Entities;

namespace DTO;

public class UsuarioCompeticionOutputDTO
{
    public UsuarioOutputDTO? Usuario {get; set;}
    public long? IdCompeticion {get; set;}
    public int? Season {get; set;}
    public int? Puntos {get;set;}
    public long? IdEquipoGanador {get; set;}
}

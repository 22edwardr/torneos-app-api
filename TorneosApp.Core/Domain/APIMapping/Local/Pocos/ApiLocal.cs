using Entities;

namespace APIMapping.Local.Pocos;

public class ApiLocal
{
    public required Competicion Competicion {get; set;}
    public required List<Equipo> Equipos {get; set;}    

    public required List<PartidoCompeticion> PartidoCompeticions {get; set;}
}
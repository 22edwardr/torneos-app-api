using System.Data;
using DTO;
using Entities;
using RepositoryContracts;
using ServiceContracts;

namespace Services;

public class PartidoCompeticionService : IPartidoCompeticionService
{
    private readonly IPartidoCompeticionRepository _partidoCompeticionRepository;
    private readonly IUsuarioPartidoCompeticionPrediccionRepository _usuarioPartidoCompeticionPrediccion;

    public PartidoCompeticionService(IPartidoCompeticionRepository partidoCompeticionRepository, IUsuarioPartidoCompeticionPrediccionRepository usuarioPartidoCompeticionPrediccion)
    {
        _partidoCompeticionRepository = partidoCompeticionRepository;
        _usuarioPartidoCompeticionPrediccion = usuarioPartidoCompeticionPrediccion;
    }    
    public async Task<List<PartidoPrediccionesOutputDTO>> obtenerPartidosPorCompetenciaYUsuario(UsuarioCompeticionInputDTO usuarioCompeticionInput)
    {

        if(usuarioCompeticionInput.Season is null || usuarioCompeticionInput.IdCompeticion is null)
            throw new ArgumentException("Id Competencia y Season no pueden ser nulo");

        List<PartidoCompeticion> partidos = await _partidoCompeticionRepository.ReadByCompetition(new Competicion() {Season = (int)usuarioCompeticionInput.Season, Id = (long)usuarioCompeticionInput.IdCompeticion , Nombre = "", ProveedorMarcadores = ""});
        List<PartidoPrediccionesOutputDTO> partidosPredicciones = [];

        if(partidos.Count == 0)
            throw new DataException("No existe ningun partido");

        foreach(PartidoCompeticion partido in partidos)
        {
            UsuarioPartidoCompeticionPrediccion? prediccion = await _usuarioPartidoCompeticionPrediccion.ReadById(new UsuarioPartidoCompeticionPrediccion()
            {
                IdPartidoCompeticion = partido.Id,
                IdUsuario = usuarioCompeticionInput.IdUsuario,
                FechaInsercion = DateTime.Now,
                MarcadorLocal = 0,
                MarcadorVisitante = 0
            });

           partidosPredicciones.Add(new PartidoPrediccionesOutputDTO()
           {
             Partido = partido,
             Prediccion = prediccion
           });
        }

        return partidosPredicciones;

    }
}
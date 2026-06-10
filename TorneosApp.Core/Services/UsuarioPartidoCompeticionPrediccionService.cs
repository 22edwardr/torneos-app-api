using DTO;
using Entities;
using RepositoryContracts;
using ServiceContracts;

namespace Services;

public class UsuarioPartidoCompeticionPrediccionService : IUsuarioPartidoCompeticionPrediccionService
{
    private readonly IUsuarioPartidoCompeticionPrediccionRepository _usuarioPartidoCompeticionPrediccionRepository;

    public UsuarioPartidoCompeticionPrediccionService(IUsuarioPartidoCompeticionPrediccionRepository usuarioPartidoCompeticionPrediccionRepository)
    {
        _usuarioPartidoCompeticionPrediccionRepository = usuarioPartidoCompeticionPrediccionRepository;
    }

    public async Task<UsuarioPartidoCompeticionPrediccion> CrearActualizar(UsuarioPartidoCompeticionPrediccionInputDTO prediccionInput)
    {
        UsuarioPartidoCompeticionPrediccion prediccion = new UsuarioPartidoCompeticionPrediccion()
        {
            FechaInsercion = DateTime.Now,
            IdPartidoCompeticion = (long)prediccionInput.IdPartidoCompeticion,
            IdUsuario = (Guid)prediccionInput.IdUsuario,
            MarcadorLocal = (int)prediccionInput.MarcadorLocal,
            MarcadorVisitante = (int)prediccionInput.MarcadorVisitante

        };

        UsuarioPartidoCompeticionPrediccion? prediccionBd = await _usuarioPartidoCompeticionPrediccionRepository.ReadById(prediccion);

        if(prediccionBd is null)
            return await _usuarioPartidoCompeticionPrediccionRepository.Create(prediccion);
        else
        {
            prediccionBd.FechaModificacion = DateTime.Now;
            prediccionBd.MarcadorLocal = prediccion.MarcadorLocal;
            prediccionBd.MarcadorVisitante = prediccion.MarcadorVisitante;

            return await _usuarioPartidoCompeticionPrediccionRepository.Update(prediccionBd);
        }
    }
}
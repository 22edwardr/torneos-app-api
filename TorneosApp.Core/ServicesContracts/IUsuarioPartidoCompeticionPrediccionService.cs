using DTO;
using Entities;

namespace ServiceContracts;

public interface IUsuarioPartidoCompeticionPrediccionService
{
    Task<UsuarioPartidoCompeticionPrediccion> CrearActualizar(UsuarioPartidoCompeticionPrediccionInputDTO prediccionInput);
}
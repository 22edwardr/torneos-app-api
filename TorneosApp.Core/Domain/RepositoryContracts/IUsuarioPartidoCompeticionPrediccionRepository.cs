using Entities;
using IdentityEntities;

namespace RepositoryContracts;

public interface IUsuarioPartidoCompeticionPrediccionRepository
{
    Task<UsuarioPartidoCompeticionPrediccion> Create(UsuarioPartidoCompeticionPrediccion usuarioPartidoCompeticionPrediccion);

    Task<List<UsuarioPartidoCompeticionPrediccion>> ReadByUser(Usuario usuario);
    Task<UsuarioPartidoCompeticionPrediccion?> ReadById(UsuarioPartidoCompeticionPrediccion usuarioPartidoCompeticionPrediccion);

    Task<UsuarioPartidoCompeticionPrediccion> Update(UsuarioPartidoCompeticionPrediccion usuarioPartidoCompeticionPrediccion);
    
}
using Entities;
using IdentityEntities;

namespace RepositoryContracts;

public interface IUsuarioCompeticionRepository
{
    Task<UsuarioCompeticion> Create(UsuarioCompeticion usuarioCompeticion);

    Task<List<UsuarioCompeticion>> ReadByUser(Usuario usuario);
    Task<List<UsuarioCompeticion>> ReadByCompeticion(Competicion competicion);

    Task<UsuarioCompeticion> Update(UsuarioCompeticion usuarioCompeticion);
    
}
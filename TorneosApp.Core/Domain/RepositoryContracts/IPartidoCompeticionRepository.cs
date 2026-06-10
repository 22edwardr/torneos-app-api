using Entities;

namespace RepositoryContracts;

public interface IPartidoCompeticionRepository
{
    Task<PartidoCompeticion> Create(PartidoCompeticion partidoCompeticion);

    Task<List<PartidoCompeticion>> ReadByCompetition(Competicion competicion);
    Task<PartidoCompeticion?> ReadById(long id);

    Task<PartidoCompeticion> Update(PartidoCompeticion partidoCompeticion);
    




}
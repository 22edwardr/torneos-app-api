using Entities;

namespace RepositoryContracts;

public interface ICompeticionRepository
{
    Task<Competicion> Create(Competicion competicion);

    Task<Competicion?> ReadById(Competicion competicion);

    Task<Competicion> Update(Competicion competicion);
    
    Task<bool> Delete(Competicion competicion);
}
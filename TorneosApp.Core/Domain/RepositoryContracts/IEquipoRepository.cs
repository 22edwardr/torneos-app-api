using Entities;

namespace RepositoryContracts;

public interface IEquipoRepository
{
    Task<Equipo> Create(Equipo equipo);

    Task<Equipo?> ReadById(long id);
    Task<Equipo> Update(Equipo equipo);
    
}
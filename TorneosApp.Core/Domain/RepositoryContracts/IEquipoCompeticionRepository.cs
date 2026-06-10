using Entities;

namespace RepositoryContracts;

public interface IEquipoCompeticionRepository
{
    Task<EquipoCompeticion> Create(EquipoCompeticion equipoCompeticion);

    Task<EquipoCompeticion?> ReadById(EquipoCompeticion equipoCompeticion);

    Task<EquipoCompeticion> Update(EquipoCompeticion equipoCompeticion);
    
}
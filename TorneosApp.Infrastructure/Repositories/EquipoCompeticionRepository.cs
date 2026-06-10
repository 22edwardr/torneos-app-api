using Entities;
using IdentityEntities;
using Microsoft.EntityFrameworkCore;
using RepositoryContracts;

namespace Repositories;

public class EquipoCompeticionRepository : IEquipoCompeticionRepository
{
    private readonly ApplicationDbContext _db;

    public EquipoCompeticionRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<EquipoCompeticion> Create(EquipoCompeticion equipoCompeticion)
    {
        _db.EquipoCompeticions.Add(equipoCompeticion);
        await _db.SaveChangesAsync();

        return equipoCompeticion;
    }

    public async Task<EquipoCompeticion?> ReadById(EquipoCompeticion equipoCompeticion)
    {
        return await _db.EquipoCompeticions.FirstOrDefaultAsync(
            temp => temp.IdCompeticion == equipoCompeticion.IdCompeticion
            && temp.Season == equipoCompeticion.Season
            && temp.IdEquipo == equipoCompeticion.IdEquipo);
    }

    public async Task<EquipoCompeticion> Update(EquipoCompeticion equipoCompeticion)
    {
        _db.EquipoCompeticions.Update(equipoCompeticion);

        await _db.SaveChangesAsync();

        return equipoCompeticion;
    }
}
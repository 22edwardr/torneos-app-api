using Entities;
using IdentityEntities;
using Microsoft.EntityFrameworkCore;
using RepositoryContracts;

namespace Repositories;

public class EquipoRepository : IEquipoRepository
{
    private readonly ApplicationDbContext _db;

    public EquipoRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Equipo> Create(Equipo equipo)
    {
        _db.Equipos.Add(equipo);
        await _db.SaveChangesAsync();

        return equipo;
    }

    public async Task<Equipo?> ReadById(long id)
    {
        return await _db.Equipos.FirstOrDefaultAsync(
            temp => temp.Id == id);
    }

    public async Task<Equipo> Update(Equipo equipo)
    {
        _db.Equipos.Update(equipo);
        
        await _db.SaveChangesAsync();

        return equipo;
    }
}
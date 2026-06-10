using Entities;
using IdentityEntities;
using Microsoft.EntityFrameworkCore;
using RepositoryContracts;

namespace Repositories;

public class PartidoCompeticionRepository : IPartidoCompeticionRepository
{

    private readonly ApplicationDbContext _db;

    public PartidoCompeticionRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<PartidoCompeticion> Create(PartidoCompeticion partidoCompeticion)
    {
        _db.PartidoCompeticions.Add(partidoCompeticion);
        await _db.SaveChangesAsync();

        return partidoCompeticion;
    }

    public async Task<List<PartidoCompeticion>> ReadByCompetition(Competicion competicion)
    {
        return await _db.PartidoCompeticions.Where(
            temp => temp.IdCompeticion == competicion.Id
            && temp.Season == competicion.Season).Include("EquipoLocal").Include("EquipoLocal").ToListAsync();
    }

    public async Task<PartidoCompeticion?> ReadById(long id)
    {
        return await _db.PartidoCompeticions.FirstOrDefaultAsync(temp => temp.Id == id);
    }

    public async Task<PartidoCompeticion> Update(PartidoCompeticion partidoCompeticion)
    {
        _db.PartidoCompeticions.Update(partidoCompeticion);

        await _db.SaveChangesAsync();

        return partidoCompeticion;
    }
}
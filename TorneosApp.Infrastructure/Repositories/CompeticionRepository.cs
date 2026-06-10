using Entities;
using IdentityEntities;
using Microsoft.EntityFrameworkCore;
using RepositoryContracts;

namespace Repositories;

public class CompeticionRepository : ICompeticionRepository
{
    private readonly ApplicationDbContext _db;

    public CompeticionRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Competicion> Create(Competicion competicion)
    {
        _db.Competicions.Add(competicion);
        await _db.SaveChangesAsync();

        return competicion;
    }

    public async Task<bool> Delete(Competicion competicion)
    {
        _db.Competicions.RemoveRange(_db.Competicions.Where(
            temp => temp.Id == competicion.Id
                && temp.Season == competicion.Season
            ));

        int rowsDeleted = await _db.SaveChangesAsync();

        return rowsDeleted > 0;
    }

    public async Task<Competicion?> ReadById(Competicion competicion)
    {
        return await _db.Competicions.FirstOrDefaultAsync(
            temp => temp.Id == competicion.Id
            && temp.Season == competicion.Season);
    }

    public async Task<Competicion> Update(Competicion competicion)
    {
        _db.Competicions.Update(competicion);
        
        await _db.SaveChangesAsync();

        return competicion;
    }
}
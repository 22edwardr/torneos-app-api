using Entities;
using IdentityEntities;
using Microsoft.EntityFrameworkCore;
using RepositoryContracts;

namespace Repositories;

public class UsuarioCompeticionRepository : IUsuarioCompeticionRepository
{
    private readonly ApplicationDbContext _db;

    public UsuarioCompeticionRepository(ApplicationDbContext db)
    {
        _db = db;
    }
    public async Task<UsuarioCompeticion> Create(UsuarioCompeticion usuarioCompeticion)
    {
        _db.UsuarioCompeticions.Add(usuarioCompeticion);
        await _db.SaveChangesAsync();

        return usuarioCompeticion;
    }

    public async Task<List<UsuarioCompeticion>> ReadByCompeticion(Competicion competicion)
    {
        return await _db.UsuarioCompeticions.Where(
            temp => temp.IdCompeticion == competicion.Id
            && temp.Season == competicion.Season).Include("Usuario").ToListAsync();
    }

    public async Task<List<UsuarioCompeticion>> ReadByUser(Usuario usuario)
    {
        return await _db.UsuarioCompeticions.Where(
            temp => temp.IdUsuario == usuario.Id).ToListAsync();
    }

    public async Task<UsuarioCompeticion> Update(UsuarioCompeticion usuarioCompeticion)
    {
        _db.UsuarioCompeticions.Update(usuarioCompeticion);

        await _db.SaveChangesAsync();

        return usuarioCompeticion;
    }
}
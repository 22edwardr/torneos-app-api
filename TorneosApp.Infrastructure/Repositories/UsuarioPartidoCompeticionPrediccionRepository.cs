using Entities;
using IdentityEntities;
using Microsoft.EntityFrameworkCore;
using RepositoryContracts;

namespace Repositories;

public class UsuarioPartidoCompeticionPrediccionRepository : IUsuarioPartidoCompeticionPrediccionRepository
{
    private readonly ApplicationDbContext _db;

    public UsuarioPartidoCompeticionPrediccionRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<UsuarioPartidoCompeticionPrediccion> Create(UsuarioPartidoCompeticionPrediccion usuarioPartidoCompeticionPrediccion)
    {
        usuarioPartidoCompeticionPrediccion.FechaInsercion = DateTime.Now;

        _db.UsuarioEquipoCompeticionPrediccions.Add(usuarioPartidoCompeticionPrediccion);
        await _db.SaveChangesAsync();

        return usuarioPartidoCompeticionPrediccion;
    }

    public async Task<List<UsuarioPartidoCompeticionPrediccion>> ReadByUser(Usuario usuario)
    {
        return await _db.UsuarioEquipoCompeticionPrediccions.Where(temp => temp.IdUsuario == usuario.Id).ToListAsync();
    }

    public async Task<UsuarioPartidoCompeticionPrediccion?> ReadById(UsuarioPartidoCompeticionPrediccion usuarioPartidoCompeticionPrediccion)
    {
        return await _db.UsuarioEquipoCompeticionPrediccions.FirstOrDefaultAsync(
            temp => temp.IdUsuario == usuarioPartidoCompeticionPrediccion.IdUsuario
            && temp.IdPartidoCompeticion == usuarioPartidoCompeticionPrediccion.IdPartidoCompeticion
        );
    }

    public async Task<UsuarioPartidoCompeticionPrediccion> Update(UsuarioPartidoCompeticionPrediccion usuarioPartidoCompeticionPrediccion)
    {
        
        usuarioPartidoCompeticionPrediccion.FechaModificacion = DateTime.Now;

        _db.UsuarioEquipoCompeticionPrediccions.Update(usuarioPartidoCompeticionPrediccion);

        await _db.SaveChangesAsync();

        return usuarioPartidoCompeticionPrediccion;


    }
}
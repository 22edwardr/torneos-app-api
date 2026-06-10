using Entities;
using IdentityEntities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : IdentityDbContext<Usuario, Rol, Guid>
{
    public ApplicationDbContext(DbContextOptions options) : base(options)
    {

    }

    public virtual DbSet<Competicion> Competicions {get; set;}
    public virtual DbSet<Equipo> Equipos {get; set;}
    public virtual DbSet<EquipoCompeticion> EquipoCompeticions {get; set;}
    public virtual DbSet<PartidoCompeticion> PartidoCompeticions {get; set;}
    public virtual DbSet<UsuarioCompeticion> UsuarioCompeticions {get; set;}
    public virtual DbSet<UsuarioPartidoCompeticionPrediccion> UsuarioEquipoCompeticionPrediccions {get; set;}

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Competicion>().HasKey(item => new {item.Id, item.Season});


        builder.Entity<EquipoCompeticion>().HasKey(item => new {item.IdEquipo, item.IdCompeticion, item.Season});
        builder.Entity<EquipoCompeticion>()
            .HasOne(s => s.Competicion)
            .WithMany()
            .HasForeignKey(s => new { s.IdCompeticion, s.Season })
            .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

        builder.Entity<PartidoCompeticion>()
            .HasOne(s => s.Competicion)
            .WithMany()
            .HasForeignKey(s => new { s.IdCompeticion, s.Season })
            .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

        builder.Entity<UsuarioCompeticion>().HasKey(item => new {item.IdUsuario, item.IdCompeticion, item.Season});
        builder.Entity<UsuarioCompeticion>()
            .HasOne(s => s.Competicion)
            .WithMany()
            .HasForeignKey(s => new { s.IdCompeticion, s.Season })
            .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();


        builder.Entity<UsuarioPartidoCompeticionPrediccion>().HasKey(item => new {item.IdUsuario, item.IdPartidoCompeticion});
        
    }

}
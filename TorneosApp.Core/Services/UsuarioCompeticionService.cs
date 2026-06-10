using DTO;
using Entities;
using Enums;
using IdentityEntities;
using RepositoryContracts;
using ServiceContracts;

namespace Services;

public class UsuarioCompeticionService : IUsuarioCompeticionService
{
    private readonly IUsuarioCompeticionRepository _usuarioCompeticionRepository;
    public UsuarioCompeticionService(IUsuarioCompeticionRepository usuarioCompeticionRepository)
    {
        _usuarioCompeticionRepository = usuarioCompeticionRepository;
    }

    public async Task<List<UsuarioCompeticionOutputDTO>> ObtenerPorCompeticion(CompeticionInputDTO competicionInput)
    {
        if(competicionInput.Season is null || competicionInput.Id is null)
            throw new ArgumentException("Id Competencia y Season no pueden ser nulo");
        
        List<UsuarioCompeticion> usuarioCompeticion = await _usuarioCompeticionRepository.ReadByCompeticion(new Competicion() {Id = (long)competicionInput.Id, Season = (int)competicionInput.Season, Nombre = "", ProveedorMarcadores = ""});

        return usuarioCompeticion.Select(uc => new UsuarioCompeticionOutputDTO()
        {
           Usuario = new UsuarioOutputDTO()
           {
               Id = uc?.Usuario?.Id,
               Nombre = uc?.Usuario?.Nombre,
               FotoPerfil = uc?.Usuario?.FotoPerfil,
               Mensaje = uc?.Usuario?.Mensaje
           },
           IdCompeticion = uc?.IdCompeticion,
           Season = uc?.Season,
           IdEquipoGanador = uc?.IdEquipoGanador,
           Puntos = uc?.Puntos
        }).ToList();
    }

    public async Task<List<UsuarioCompeticion>> ObtenerPorUsuario(UsuarioInputDTO usuarioInput)
    {
        return await _usuarioCompeticionRepository.ReadByUser(new Usuario() {Nombre = "", Id = usuarioInput.Id} );
    }
}
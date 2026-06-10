using DTO;
using Entities;

namespace ServiceContracts;

public interface IUsuarioCompeticionService
{
    Task<List<UsuarioCompeticion>> ObtenerPorUsuario(UsuarioInputDTO usuarioInput);

    Task<List<UsuarioCompeticionOutputDTO>> ObtenerPorCompeticion(CompeticionInputDTO competicionInput);
}
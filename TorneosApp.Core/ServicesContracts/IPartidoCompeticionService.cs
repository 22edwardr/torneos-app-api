using DTO;

namespace ServiceContracts;

public interface IPartidoCompeticionService
{
    Task<List<PartidoPrediccionesOutputDTO>> obtenerPartidosPorCompetenciaYUsuario(UsuarioCompeticionInputDTO usuarioCompeticionInput);
}
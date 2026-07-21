using Microsoft.AspNetCore.Mvc;
using ServiceContracts;
using DTO;

namespace Controllers;
/// <summary>
/// Controlador encargado de obtener los partidos asociados a una competicion
/// </summary>
public class PartidoCompeticionController : ControllerUtils
{
    private readonly IPartidoCompeticionService _partidoCompeticionService;

    public PartidoCompeticionController(IPartidoCompeticionService partidoCompeticionService)
    {
        _partidoCompeticionService = partidoCompeticionService;
    }

    /// <summary>
    /// Obtiene una lista de partidos con las predicciones asociadas a un usuario
    /// </summary>
    /// <param name="usuarioCompeticionInput">Competicion y usuario a consultar</param>
    /// <returns>Lista de partidos con predicciones del usuario</returns>
    [HttpPost("obtener-por-competicion-usuario")]
    public async Task<ActionResult<List<PartidoPrediccionesOutputDTO>>> ObtenerPorCompeticionUsuario(UsuarioCompeticionInputDTO usuarioCompeticionInput)
    {
        string? errors = StateValidation();

        if(errors is not null)
            return Problem(errors);

        return await _partidoCompeticionService.obtenerPartidosPorCompetenciaYUsuario(usuarioCompeticionInput);
                
    }
    
}
using DTO;
using Entities;
using Microsoft.AspNetCore.Mvc;
using ServiceContracts;

namespace Controllers;
/// <summary>
/// Controlador encargado de las predicciones de un usuario respecto a un partido
/// </summary>
public class UsuarioPartidoCompeticionPrediccionController : ControllerUtils
{
    private readonly IUsuarioPartidoCompeticionPrediccionService _usuarioPartidoCompeticionPrediccionService;

    public UsuarioPartidoCompeticionPrediccionController(IUsuarioPartidoCompeticionPrediccionService usuarioPartidoCompeticionPrediccionService)
    {
        _usuarioPartidoCompeticionPrediccionService = usuarioPartidoCompeticionPrediccionService;
    }

    /// <summary>
    /// Almacena en BD las predicciones de un partido y usuario
    /// </summary>
    /// <param name="inputDTO">Prediccion de un partido</param>
    /// <returns>Prediccion insertada</returns>
    [HttpPost("crear-modificar")]
    public async Task<ActionResult<UsuarioPartidoCompeticionPrediccion>> CrearModificar(UsuarioPartidoCompeticionPrediccionInputDTO inputDTO)
    {
        var errors = StateValidation();

        if(errors is not null)
            return Problem(errors);

        return await _usuarioPartidoCompeticionPrediccionService.CrearActualizar(inputDTO);
    } 
}
using DTO;
using Entities;
using IdentityEntities;
using Microsoft.AspNetCore.Mvc;
using ServiceContracts;

namespace Controllers;
/// <summary>
/// Controlador encargado de obtener la relacion entre competiciones y usuarios
/// </summary>
public class UsuarioCompeticionController : ControllerUtils
{
    private readonly IUsuarioCompeticionService _usuarioCompeticionService;

    public UsuarioCompeticionController(IUsuarioCompeticionService usuarioCompeticionService)
    {
        _usuarioCompeticionService = usuarioCompeticionService;
    }

    /// <summary>
    /// Obtiene Competiciones asociadas a un usuario
    /// </summary>
    /// <param name="usuarioInput">Usuario a consultar</param>
    /// <returns>Lista de competiciones asociadas</returns>
    [HttpPost("obtener-por-usuario")]
    public async Task<ActionResult<List<UsuarioCompeticion>>> ObtenerPorUsuario(UsuarioInputDTO usuarioInput)
    {
        var errors = StateValidation();

        if (errors != null)
            return Problem(errors);

        return await _usuarioCompeticionService.ObtenerPorUsuario(usuarioInput);

    }

    /// <summary>
    /// Obtiene usuarios asociados a una competicion
    /// </summary>
    /// <param name="competicionInput">Competicion a consultar</param>
    /// <returns>Listado de usuarios asociados</returns>
    [HttpPost("obtener-por-competicion")]
    public async Task<ActionResult<List<UsuarioCompeticionOutputDTO>>> ObtenerPorCompeticion(CompeticionInputDTO competicionInput)
    {
        var errors = StateValidation();

        if (errors != null)
            return Problem(errors);

        return await _usuarioCompeticionService.ObtenerPorCompeticion(competicionInput);

    }
}
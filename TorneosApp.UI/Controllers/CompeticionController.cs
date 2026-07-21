using APIMapping.Local.Pocos;
using DTO;
using Entities;
using Enums;
using IdentityEntities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceContracts;
using ServicesContracts;

namespace Controllers;
/// <summary>
/// Controlador encargado de crear y actualizar torneos
/// </summary>
public class CompeticionController : ControllerUtils
{
    private readonly ICargueCompeticionService _inicioCompeiticionService;
    private readonly ICompeticionService _competicionService;
    private readonly UserManager<Usuario> _userManager;

    public CompeticionController(ICargueCompeticionService inicioCompeticionService,ICompeticionService competicionService, UserManager<Usuario> userManager)
    {
        _inicioCompeiticionService = inicioCompeticionService;
        _userManager = userManager;
        _competicionService = competicionService;
    }


    /// <summary>
    /// Metodo encargado de crear un nuevo torneo y poblarlo con la informacion segun proveedor
    /// </summary>
    /// <param name="proveedor">Codigo del proveedor a usar 0 LOCAL, 1 API_FOOTBALL_DATA</param>
    /// <param name="competicion">Codigo identificador de la competicion, este lo define segun el codigo del proveedor</param>
    /// <param name="season">Temporada correspondiente a la competicion, suele ser un año</param>
    /// <returns></returns>
    [HttpPost("iniciar")]
    public async Task<ActionResult<ApiLocal>> Iniciar(ProveedorMarcadoresEnum proveedor, string competicion, string season)//1,2025 || 2013,2026
    {
        List<Usuario> usuarios = await _userManager.Users.ToListAsync();
        return await _inicioCompeiticionService.Iniciar(proveedor,usuarios,new Dictionary<string, string>{{"competicion","1"},{"season","2025"}});
    }

    /// <summary>
    /// Metodo encargado de actualizar los marcadores, partidos de una competicion y puntajes de los usuarios asociados a la misma
    /// </summary>
    /// <param name="proveedor">Codigo del proveedor a usar 0 LOCAL, 1 API_FOOTBALL_DATA</param>
    /// <param name="competicion">Codigo identificador de la competicion, este lo define segun el codigo del proveedor</param>
    /// <param name="season">Temporada correspondiente a la competicion, suele ser un año</param>
    /// <returns></returns>
    [HttpPost("actualizar")]
    public async Task<ActionResult<ApiLocal>> Actualizar(ProveedorMarcadoresEnum proveedor, string competicion, string season)//1,2025 || 2013,2026
    {
       return await _inicioCompeiticionService.Actualizar(proveedor,new Dictionary<string, string>{{"competicion",competicion},{"season",season}});
    }

    /// <summary>
    /// Metodo encargado de actualizar una competicion por Id
    /// </summary>
    /// <returns></returns>
    [HttpPost("obtener-por-id")]
    public async Task<ActionResult<Competicion?>> ObtenerPorId(CompeticionInputDTO competicionInput)
    {
        var errors = StateValidation();

        if (errors != null)
            return Problem(errors);


        return await _competicionService.obtenerPorId(competicionInput);
    }
}

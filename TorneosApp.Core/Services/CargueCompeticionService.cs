using System.Data;
using System.Text.Json;
using APIMapping.ApiFootballData;
using APIMapping.ApiFootballData.Pocos;
using APIMapping.Local.Pocos;
using Entities;
using Enums;
using IdentityEntities;
using Microsoft.Extensions.Configuration;
using RepositoryContracts;
using ServicesContracts;
using ServicesUtils;

namespace Services;

public class CargueCompeticionService : ICargueCompeticionService
{
    private readonly IConfiguration _configuration;
    private readonly RestApiConsumer _restApiConsumer;
    private readonly IEquipoRepository _equipoRepository;
    private readonly ICompeticionRepository _competicionRepository;
    private readonly IPartidoCompeticionRepository _partidoCompeticionRepository;
    private readonly IEquipoCompeticionRepository _equipoCompeticionRepository;
    private readonly IUsuarioCompeticionRepository _usuarioCompeticionRepository;
    private readonly IUsuarioPartidoCompeticionPrediccionRepository _usuarioPartidoCompeticionPrediccionRepository;

    public CargueCompeticionService(IConfiguration configuration, RestApiConsumer restApiConsumer, IEquipoRepository equipoRepository, ICompeticionRepository competicionRepository, IPartidoCompeticionRepository partidoCompeticionRepository, IEquipoCompeticionRepository equipoCompeticionRepository, IUsuarioCompeticionRepository usuarioCompeticionRepository, IUsuarioPartidoCompeticionPrediccionRepository usuarioPartidoCompeticionPrediccionRepository)
    {
        _configuration = configuration;
        _restApiConsumer = restApiConsumer;
        _equipoRepository = equipoRepository;
        _competicionRepository = competicionRepository;
        _partidoCompeticionRepository = partidoCompeticionRepository;
        _equipoCompeticionRepository = equipoCompeticionRepository;
        _usuarioCompeticionRepository = usuarioCompeticionRepository;
        _usuarioPartidoCompeticionPrediccionRepository = usuarioPartidoCompeticionPrediccionRepository;
    }
    public async Task<ApiLocal> Iniciar(ProveedorMarcadoresEnum proveedorMarcadores, List<Usuario> usuarios, Dictionary<string, string>? opciones = null)
    {
        ApiLocal informacionProveedor = await CargarInformacionDesdeProveedor(proveedorMarcadores, opciones);

        await BorrarInformacionCompeticion(informacionProveedor.Competicion);
        await InsertarActualizarCompeticion(informacionProveedor.Competicion, true);
        await InsertarActualizarEquipos(informacionProveedor.Equipos);
        await InsertarActualizarPartidoCompeticion(informacionProveedor.PartidoCompeticions, true);
        await InsertarActualizarEquipoCompeticion(informacionProveedor.Equipos, informacionProveedor.Competicion, true);
        await InsertarUsuarioCompeticion(usuarios, informacionProveedor.Competicion);

        return informacionProveedor;
    }

    public async Task<ApiLocal> Actualizar(ProveedorMarcadoresEnum proveedorMarcadores, Dictionary<string, string>? opciones = null)
    {
        ApiLocal informacionProveedor = await CargarInformacionDesdeProveedor(proveedorMarcadores, opciones);

        await actualizarInformacionPartidos(informacionProveedor);
        await actualizarFasesEquipo(informacionProveedor);
        await actualizarPuntajesyGanadores(informacionProveedor);

        return informacionProveedor;

    }

    private async Task BorrarInformacionCompeticion(Competicion competicion)
    {
        await _competicionRepository.Delete(competicion);
    }
    private async Task InsertarActualizarCompeticion(Competicion competicion, bool nuevaCompeticion)
    {
        if (nuevaCompeticion)
        {
            await _competicionRepository.Create(competicion);
        }
        else
        {
            Competicion? competicionRepo = await _competicionRepository.ReadById(competicion);

            if (competicionRepo is null)
                await _competicionRepository.Create(competicion);
            else
            {
                competicionRepo.Activo = competicion.Activo;
                competicionRepo.IdEquipoCampeon = competicion.IdEquipoCampeon;
                competicionRepo.IdUsuarioCampeon = competicion.IdUsuarioCampeon;
                competicionRepo.Nombre = competicion.Nombre;
                competicionRepo.ProveedorMarcadores = competicion.ProveedorMarcadores;
                /*competicionRepo.PuntosPorCampeon = competicion.PuntosPorCampeon;
                competicionRepo.PuntosPorDiferenciaGol = competicion.PuntosPorDiferenciaGol;
                competicionRepo.PuntosPorResultado = competicion.PuntosPorResultado;
                competicionRepo.PuntosPorResultadoExacto = competicion.PuntosPorResultadoExacto;*/

                await _competicionRepository.Update(competicionRepo);
            }
        }

    }
    private async Task InsertarActualizarEquipos(List<Equipo> equipos)
    {
        foreach (Equipo equipo in equipos)
        {
            Equipo? equipoRepo = await _equipoRepository.ReadById(equipo.Id);

            if (equipoRepo is null)
                await _equipoRepository.Create(equipo);
            else
            {
                equipoRepo.Nombre = equipo.Nombre;
                equipoRepo.Crest = equipo.Crest;

                await _equipoRepository.Update(equipoRepo);
            }
        }
    }
    private async Task InsertarActualizarPartidoCompeticion(List<PartidoCompeticion> partidoCompeticions, bool nuevaCompeticion)
    {
        foreach (PartidoCompeticion partido in partidoCompeticions)
        {
            if (nuevaCompeticion)
                await _partidoCompeticionRepository.Create(partido);
            else
            {
                PartidoCompeticion? partidoRepo = await _partidoCompeticionRepository.ReadById(partido.Id);

                if (partidoRepo is null)
                    await _partidoCompeticionRepository.Create(partido);
                else
                {
                    partidoRepo.Estatus = partido.Estatus;
                    partidoRepo.Fase = partido.Fase;
                    partidoRepo.Fecha = partido.Fecha;
                    partidoRepo.IdEquipoLocal = partido.IdEquipoLocal;
                    partidoRepo.IdEquipoVisitante = partido.IdEquipoVisitante;
                    partidoRepo.IdGanador = partido.IdGanador;
                    partidoRepo.MarcadorLocal = partido.MarcadorLocal;
                    partidoRepo.MarcadorVisitante = partido.MarcadorVisitante;

                    await _partidoCompeticionRepository.Update(partidoRepo);
                }

            }
        }
    }
    private async Task InsertarActualizarEquipoCompeticion(List<Equipo> equipos, Competicion competicion, bool nuevaCompeticion, string? fase = null)
    {
        foreach (Equipo equipo in equipos)
        {
            EquipoCompeticion equipoCompeticion = new EquipoCompeticion()
            {
                IdCompeticion = competicion.Id,
                Season = competicion.Season,
                IdEquipo = equipo.Id,

            };

            if (nuevaCompeticion)
                await _equipoCompeticionRepository.Create(equipoCompeticion);
            else if (fase is not null)
            {
                EquipoCompeticion? equipoCompeticionBd = await _equipoCompeticionRepository.ReadById(equipoCompeticion);

                if (equipoCompeticionBd is not null)
                {
                    equipoCompeticionBd.Fase = fase;
                    await _equipoCompeticionRepository.Update(equipoCompeticionBd);
                }

            }
        }
    }
    private async Task InsertarUsuarioCompeticion(List<Usuario> usuarios, Competicion competicion)
    {
        foreach (Usuario usuario in usuarios)
        {
            await _usuarioCompeticionRepository.Create(new UsuarioCompeticion()
            {
                IdCompeticion = competicion.Id,
                Season = competicion.Season,
                IdUsuario = usuario.Id,
                Puntos = 0
            });
        }
    }

    private async Task<ApiLocal> CargarInformacionDesdeProveedor(ProveedorMarcadoresEnum proveedorMarcadores, Dictionary<string, string>? opciones = null)
    {
        if (proveedorMarcadores == ProveedorMarcadoresEnum.API_FOOTBALL_DATA)
        {
            if (opciones is null)
                throw new ArgumentException("Needs opciones");

            return await ConsumoApiFootballData(opciones);
        }
        else
        {
            if (opciones is null)
                throw new ArgumentException("Needs opciones");

            return ReadFromFile("E:/netcore_tuto/TorneosApp/IntegrationTestsInputs", opciones);
        }
    }

    private ApiLocal ReadFromFile(string filePath, Dictionary<string, string> opciones)
    {
        if (opciones["competicion"] is null && opciones["season"] is null)
            throw new ArgumentException("Needs competition, season");

        // 1. Read all file contents as a plain text string
        string jsonString = File.ReadAllText($"{filePath}/Torneo{opciones["competicion"]}Season{opciones["season"]}.json");

        // 2. Convert the string into your C# object
        ApiLocal? data = JsonSerializer.Deserialize<ApiLocal>(jsonString, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        if (data is null)
            throw new Exception("Service return is null");

        return data;
    }

    private async Task<ApiLocal> ConsumoApiFootballData(Dictionary<string, string> opciones)
    {
        IConfigurationSection apiFootballConfiguration = _configuration.GetSection("ApiFootballData");

        if (opciones["competicion"] is null || opciones["season"] is null)
            throw new ArgumentException("Needs competition, season");

        var baseUri = apiFootballConfiguration.GetValue<string>("BaseUri");
        var authTokenKey = apiFootballConfiguration.GetValue<string>("AuthTokenKey");
        var authTokenValue = apiFootballConfiguration.GetValue<string>("AuthTokenValue");

        if (baseUri is null || authTokenKey is null || authTokenValue is null)
            throw new ArgumentException("Missing configuration for ApiFootballData consumption");

        ApiFootballDataData? apiFootballData = await _restApiConsumer.ConsumeGet<ApiFootballDataData>(
            $"{baseUri}/{opciones["competicion"]}/matches",
            new Dictionary<string, string?>{
                {"season",opciones["season"]}
            },
            new Dictionary<string, string?>{
                {authTokenKey,authTokenValue}
            });

        if (apiFootballData is null)
            throw new Exception("Service return is null");

        return new MapeoApiFootballDataToLocal().Mapear(apiFootballData);
    }

    private async Task actualizarInformacionPartidos(ApiLocal informacionProveedor)
    {
        List<PartidoCompeticion> partidosParaActualizar = informacionProveedor.PartidoCompeticions.FindAll(p => p.IdEquipoLocal is not null && p.IdEquipoVisitante
         is not null);
        await InsertarActualizarPartidoCompeticion(partidosParaActualizar, false);
    }

    private async Task actualizarFasesEquipo(ApiLocal informacionProveedor)
    {
        List<PartidoCompeticion> partidosParaActualizar = informacionProveedor.PartidoCompeticions.FindAll(p => p.Estatus == "FINISHED").OrderByDescending(p => p.Fecha).ToList();
        foreach (Equipo equipo in informacionProveedor.Equipos)
        {
            string? fase = partidosParaActualizar.FirstOrDefault(p => p.IdEquipoLocal == equipo.Id || p.IdEquipoVisitante == equipo.Id)?.Fase;

            if (fase is not null)
                await InsertarActualizarEquipoCompeticion(new List<Equipo> { equipo }, informacionProveedor.Competicion, false, fase);
        }
    }

    private async Task actualizarPuntajesyGanadores(ApiLocal informacionProveedor)
    {
        List<UsuarioCompeticion> usuariosCompeticionBd = await _usuarioCompeticionRepository.ReadByCompeticion(informacionProveedor.Competicion);
        Competicion? competicionBd = await _competicionRepository.ReadById(informacionProveedor.Competicion);
        PartidoCompeticion? final = informacionProveedor.PartidoCompeticions.LastOrDefault(p => p.Estatus == "FINISHED" && p.Fase == "FINAL");

        if (competicionBd is null)
            throw new DataException("No existe la competicion");

        List<PartidoCompeticion> partidosParaActualizar = informacionProveedor.PartidoCompeticions.FindAll(p => p.Estatus == "FINISHED").OrderByDescending(p => p.Fecha).ToList();
        foreach (UsuarioCompeticion usuarioCompeticionBd in usuariosCompeticionBd)
        {
            int puntaje = 0;
            List<UsuarioPartidoCompeticionPrediccion> prediccionesBd = await _usuarioPartidoCompeticionPrediccionRepository.ReadByUser(new Usuario() { Id = usuarioCompeticionBd.IdUsuario, Nombre = "" });

            foreach (UsuarioPartidoCompeticionPrediccion prediccionBd in prediccionesBd)
            {
                PartidoCompeticion? partidoCompeticion = partidosParaActualizar.FirstOrDefault(p => p.Id == prediccionBd.IdPartidoCompeticion);
                if (partidoCompeticion is not null)
                {
                    if (prediccionBd.MarcadorLocal == partidoCompeticion.MarcadorLocal && prediccionBd.MarcadorVisitante == partidoCompeticion.MarcadorVisitante)
                        puntaje += competicionBd.PuntosPorResultadoExacto + competicionBd.PuntosPorDiferenciaGol + competicionBd.PuntosPorResultado;
                    else if (prediccionBd.MarcadorLocal - prediccionBd.MarcadorVisitante == partidoCompeticion.MarcadorLocal - partidoCompeticion.MarcadorVisitante)
                        puntaje += competicionBd.PuntosPorDiferenciaGol + competicionBd.PuntosPorResultado;
                    else if (prediccionBd.MarcadorLocal > prediccionBd.MarcadorVisitante && partidoCompeticion.IdGanador == partidoCompeticion.IdEquipoLocal)
                        puntaje += competicionBd.PuntosPorResultado;
                    else if (prediccionBd.MarcadorLocal < prediccionBd.MarcadorVisitante && partidoCompeticion.IdGanador == partidoCompeticion.IdEquipoVisitante)
                        puntaje += competicionBd.PuntosPorResultado;
                    else if (prediccionBd.MarcadorLocal == prediccionBd.MarcadorVisitante && partidoCompeticion.MarcadorLocal == partidoCompeticion.MarcadorVisitante)
                        puntaje += competicionBd.PuntosPorResultado;

                }
            }

            if (final is not null)
            {
                if (usuarioCompeticionBd.IdEquipoGanador == final.IdGanador)
                {
                    puntaje += competicionBd.PuntosPorCampeon;
                }
            }

            usuarioCompeticionBd.Puntos = puntaje;

            await _usuarioCompeticionRepository.Update(usuarioCompeticionBd);
        }

        if (final is not null)
        {
            int puntajeGanador = 0;
            UsuarioCompeticion? ganador = null;
            informacionProveedor.Competicion.IdEquipoCampeon = final.IdGanador;
            informacionProveedor.Competicion.Activo = false;


            foreach (UsuarioCompeticion usuarioCompeticionBd in usuariosCompeticionBd)
            {
                if (usuarioCompeticionBd.Puntos > puntajeGanador)
                {
                    puntajeGanador = usuarioCompeticionBd.Puntos;
                    ganador = usuarioCompeticionBd;
                }

            }

            if (ganador is not null)
                informacionProveedor.Competicion.IdUsuarioCampeon = ganador.IdUsuario;

            await InsertarActualizarCompeticion(informacionProveedor.Competicion, false);

        }
    }


}
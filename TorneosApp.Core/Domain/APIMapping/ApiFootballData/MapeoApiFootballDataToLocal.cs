using APIMapping.ApiFootballData.Pocos;
using APIMapping.Local.Pocos;
using Entities;
using Enums;

namespace APIMapping.ApiFootballData;

public class MapeoApiFootballDataToLocal
{
    public ApiLocal Mapear(ApiFootballDataData apiFootballData)
    {
        if(apiFootballData.Filters is null)
            throw new ArgumentException("Filters necessary");

        if(apiFootballData.Competition is null)
            throw new ArgumentException("Competition necessary");
        
        if(apiFootballData.Matches is null)
            throw new ArgumentException("Matches necessary");

        int season = MapeoSeason(apiFootballData.Filters);

        Competicion competicion =  MapeoCompeticion(apiFootballData.Competition,season);

        return new ApiLocal()
        {
            Competicion = competicion,
            Equipos = MapeoEquipos(apiFootballData.Matches),
            PartidoCompeticions = MapeoPartidos(apiFootballData.Matches,competicion),
        };
    }

    private int MapeoSeason(Filters filters)
    {
        if(filters.Season is null)
            throw new ArgumentException("Season is necessary");

        return (int)filters.Season;
        
    }

    private Competicion MapeoCompeticion(Competition competition, int season)
    {
        if(competition.Id is null)
            throw new ArgumentException("Competition id necessary");
        if(competition.Name is null)
            throw new ArgumentException("Competition name is necessary");

        return new Competicion()
        {
            Id = (long)competition.Id,
            Season = season,
            Activo = true,
            ProveedorMarcadores = ProveedorMarcadoresEnum.API_FOOTBALL_DATA.ToString(),
            Nombre = competition.Name
        };
    }

    private List<Equipo> MapeoEquipos(Match[] matches)
    {
        ISet<Equipo> equipos = new HashSet<Equipo>();

        if(matches.Length == 0)
            throw new ArgumentException("Matches is empty");

        foreach(Match match in matches)
        {
            if(match.HomeTeam?.Id is not null && match.HomeTeam?.Name is not null)
                equipos.Add(new Equipo()
                {
                    Id = (long) match.HomeTeam.Id,
                    Nombre = match.HomeTeam.Name,
                    Crest = match.HomeTeam.Crest
                });
            if(match.AwayTeam?.Id is not null && match.AwayTeam?.Name is not null)
                equipos.Add(new Equipo()
                {
                    Id = (long) match.AwayTeam.Id,
                    Nombre = match.AwayTeam.Name,
                    Crest = match.AwayTeam.Crest
                });
        }

        return new List<Equipo>(equipos);
    }

    private List<PartidoCompeticion> MapeoPartidos(Match[] matches, Competicion competicion)
    {
        ISet<PartidoCompeticion> partidos = new HashSet<PartidoCompeticion>();

        if(matches.Length == 0)
            throw new ArgumentException("Matches is empty");

        foreach(Match match in matches)
        {
            if(match.Id is null || match.UtcDate is null || match.Stage is null || match.Status is null)
                throw new ArgumentException("Match needs id, utcdate, stage and status");

            partidos.Add(new PartidoCompeticion()
            {
                Id = (long) match.Id,
                IdCompeticion = competicion.Id,
                Season = competicion.Season,
                Estatus = match.Status,
                Fase = match.Stage,
                Fecha = (DateTime)match.UtcDate,
                IdEquipoLocal = match.HomeTeam?.Id,
                IdEquipoVisitante = match.AwayTeam?.Id,
                MarcadorLocal = match.Score?.FullTime?.Home,
                MarcadorVisitante = match.Score?.FullTime?.Away,
                IdGanador = obtenerIdGanador(match.Score?.Winner,match.HomeTeam?.Id,match.AwayTeam?.Id)
            });
        }

        return new List<PartidoCompeticion>(partidos);
    }

    private long? obtenerIdGanador(string? result, long? homeTeamId, long? awayTeamId)
    {
        if(result is null || homeTeamId is null || awayTeamId is null) return null;

        if(string.Equals(result,"HOME_TEAM",StringComparison.OrdinalIgnoreCase)) return homeTeamId;
        if(string.Equals(result,"AWAY_TEAM",StringComparison.OrdinalIgnoreCase)) return awayTeamId;

        return null;

    }
    
}
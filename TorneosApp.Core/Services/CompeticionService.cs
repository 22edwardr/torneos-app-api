using DTO;
using Entities;
using RepositoryContracts;
using ServiceContracts;

namespace Services;

public class CompeticionService : ICompeticionService
{
    private readonly ICompeticionRepository _competicionRepository;

    public CompeticionService(ICompeticionRepository competicionRepository)
    {
        _competicionRepository = competicionRepository;
    }
    public async Task<Competicion?> obtenerPorId(CompeticionInputDTO competicionInput)
    {
        if(competicionInput.Season is null || competicionInput.Id is null)
            throw new ArgumentException("Id Competencia y Season no pueden ser nulo");

        return await _competicionRepository.ReadById(new Competicion() {Nombre = "", ProveedorMarcadores = "", Season = (int)competicionInput.Season, Id = (long)competicionInput.Id });
    }
}
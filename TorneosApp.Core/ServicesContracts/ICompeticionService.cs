using DTO;
using Entities;

namespace ServiceContracts;

public interface ICompeticionService
{
    Task<Competicion?> obtenerPorId(CompeticionInputDTO competicionInput);
}
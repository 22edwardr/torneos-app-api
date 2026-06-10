using DTO;
using IdentityEntities;
using System.Security.Claims;

namespace ServiceContracts;

public interface IJwtService
{
    AuthenticationOutputDTO CreateJwtToken(Usuario user);

    ClaimsPrincipal? GetPrincipalFromJwtToken(string? token);
}

using Microsoft.AspNetCore.Identity;

namespace IdentityEntities;

public class Usuario : IdentityUser<Guid>
{
    public required string Nombre {get; set;}
    public string? Mensaje {get; set;}
    public string? FotoPerfil {get; set;}
    public string? RefreshToken { get; set; } = string.Empty;
    public DateTime? RefreshTokenExpiration { get; set; }
    
}
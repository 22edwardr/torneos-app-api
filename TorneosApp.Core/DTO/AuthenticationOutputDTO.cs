namespace DTO;

public class AuthenticationOutputDTO
{
    public Guid? Id {get; set;} = Guid.Empty;
    public string? Nombre { get; set; } = string.Empty;
    public string? Email { get; set; } = string.Empty;
    public string? Token { get; set; } = string.Empty;
    public DateTime ExpirationTime { get; set; }

    public string? RefreshToken { get; set; } = string.Empty;
    public DateTime? RefreshTokenExpiration { get; set; }

}

using DTO;
using IdentityEntities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ServiceContracts;
using System.Security.Claims;

namespace Controllers;
/// <summary>
/// Controller que maneja todas las operaciones del usuario
/// </summary>
[AllowAnonymous]
public class CuentaController : ControllerUtils
{
    private readonly UserManager<Usuario> _userManager;
    private readonly RoleManager<Rol> _roleManager;
    private readonly SignInManager<Usuario> _signInManager;
    private readonly IJwtService _jwtService;

    /// <summary>
    /// Constructor for Account controller
    /// </summary>
    /// <param name="userManager">Injected by IOC</param>
    /// <param name="roleManager">Injected by IOC</param>
    /// <param name="signInManager">Injected by IOC</param>
    /// <param name="jwtService">Injected by IOC</param>
    public CuentaController(UserManager<Usuario> userManager, RoleManager<Rol> roleManager, SignInManager<Usuario> signInManager, IJwtService jwtService)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _signInManager = signInManager;
        _jwtService = jwtService;
    }

    /// <summary>
    /// Registra un nuevo usuario y lo loguea
    /// </summary>
    /// <param name="register">Formulario para usuario nuevo</param>
    /// <returns>Usuario registrado</returns>
    [HttpPost("registro")]
    public async Task<ActionResult<Usuario>> Register(RegisterInputDTO register)
    {
        var errors = StateValidation();

        if (errors != null)
            return Problem(errors);

        Usuario applicationUser = new Usuario()
        {
            Nombre = register.Nombre,
            Email = register.Email,
            Mensaje = register.Mensaje,
            UserName = register.Email,
            FotoPerfil = register.FotoPerfil
        };

        IdentityResult identityResult = await _userManager.CreateAsync(applicationUser, register.Password);

        if (identityResult.Succeeded)
        {
            await _signInManager.SignInAsync(applicationUser, false);

            var authResponse = _jwtService.CreateJwtToken(applicationUser);
            Usuario? userBd = await _userManager.FindByEmailAsync(applicationUser.Email);

            applicationUser.RefreshToken = authResponse.RefreshToken;
            applicationUser.RefreshTokenExpiration = authResponse.RefreshTokenExpiration;

            authResponse.Id = userBd?.Id;

            await _userManager.UpdateAsync(applicationUser);

            Response.Cookies.Append("accessToken", authResponse.Token ?? "", new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = authResponse.ExpirationTime
            });

            Response.Cookies.Append("refreshToken", authResponse.RefreshToken ?? "", new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = authResponse.RefreshTokenExpiration
            });

            return Ok(authResponse);
        }
        else
        {
            string errorMessage = string.Join(" | ", identityResult.Errors.Select(e => e.Description));
            return Problem(errorMessage);
        }

    }
    /// <summary>
    /// Login para un usuario existente
    /// </summary>
    /// <param name="loginDTO">Detalle de login</param>
    /// <returns>Usuario logueado</returns>
    [HttpPost("login")]
    public async Task<ActionResult<Usuario>> Login(LoginInputDTO loginDTO)
    {
        var errors = StateValidation();

        if (errors != null)
            return Problem(errors);

        var result = await _signInManager.PasswordSignInAsync(loginDTO.Email, loginDTO.Password, false, false);

        if (result.Succeeded)
        {
            Usuario? user = await _userManager.FindByEmailAsync(loginDTO.Email);

            if (user != null)
            {

                var authResponse = _jwtService.CreateJwtToken(user);

                user.RefreshToken = authResponse.RefreshToken;
                user.RefreshTokenExpiration = authResponse.RefreshTokenExpiration;

                authResponse.Id = user.Id;

                await _userManager.UpdateAsync(user);

                Response.Cookies.Append("accessToken", authResponse.Token ?? "", new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None,
                    Expires = authResponse.ExpirationTime
                });

                Response.Cookies.Append("refreshToken", authResponse.RefreshToken ?? "", new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None,
                    Expires = authResponse.RefreshTokenExpiration
                });

                return Ok(authResponse);

            }
            else
                return NoContent();
        }
        else
            return Problem("Wrong email or password");

    }

    /// <summary>
    /// Genera un nuevo token basado en un token expirado y un token de refresh
    /// </summary>
    /// <param name="tokenModel">Token antiguo y token de refresh</param>
    /// <returns>Authentication Response</returns>
    [HttpPost("generar-nuevo-token")]
    public async Task<IActionResult> GenerateNewAccessToken()
    {
        var errors = StateValidation();

        if (errors is not null)
            return Problem("Invalid client request");

        if (!Request.Cookies.TryGetValue("accessToken", out var jwtToken) || string.IsNullOrEmpty(jwtToken))
        {
            return Unauthorized(new { message = "Token is missing or invalid." });
        }

        if (!Request.Cookies.TryGetValue("refreshToken", out var refreshToken) || string.IsNullOrEmpty(refreshToken))
        {
            return Unauthorized(new { message = "Refresh token is missing or invalid." });
        }

        ClaimsPrincipal principal = _jwtService.GetPrincipalFromJwtToken(jwtToken);

        if (principal == null)
            return BadRequest("Invalid jwt access token");

        string? email = principal.FindFirstValue(ClaimTypes.Email);

        Usuario? user = await _userManager.FindByEmailAsync(email);

        if (user == null || user.RefreshToken != refreshToken || user.RefreshTokenExpiration <= DateTime.Now)
        {
            return BadRequest("Invalid refresh token");
        }

        AuthenticationOutputDTO authenticationResponse = _jwtService.CreateJwtToken(user);

        user.RefreshToken = authenticationResponse.RefreshToken;
        user.RefreshTokenExpiration = authenticationResponse.RefreshTokenExpiration;

        await _userManager.UpdateAsync(user);

        Response.Cookies.Append("accessToken", authenticationResponse.Token ?? "", new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Expires = authenticationResponse.ExpirationTime
        });

        Response.Cookies.Append("refreshToken", authenticationResponse.RefreshToken ?? "", new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Expires = authenticationResponse.RefreshTokenExpiration
        });

        return Ok(authenticationResponse);

    }

    /// <summary>
    /// Logout
    /// </summary>
    /// <returns>No Content</returns>
    [HttpGet("logout")]
    public async Task<ActionResult> Logout()
    {
        await _signInManager.SignOutAsync();

        Response.Cookies.Delete("accessToken");
        Response.Cookies.Delete("refreshToken");

        return NoContent();
    }



    /// <summary>
    /// Revisa si un email ya esta registrado
    /// </summary>
    /// <param name="email">Email a revisar</param>
    /// <returns>Bandera indicando si esta registrado</returns>
    [HttpGet("is-email-already-registered")]
    public async Task<IActionResult> IsEmailAlreadyRegistered(string email)
    {
        Usuario? user = await _userManager.FindByEmailAsync(email);

        if (user == null)
        {
            return Ok(true);
        }
        else
        {
            return Ok(false);
        }
    }
}

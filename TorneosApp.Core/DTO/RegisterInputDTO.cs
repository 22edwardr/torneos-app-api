using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DTO;

public class RegisterInputDTO
{
    [Required(ErrorMessage = "Nombre no puede ser vacio")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email no puede ser vacio")]
    [EmailAddress(ErrorMessage = "Email no tiene el formato")]
    [Remote(action: "IsEmailAlreadyRegistered", controller: "Cuenta", ErrorMessage = "El email ya existe")]
    public string Email { get; set; } = string.Empty;

    public string Mensaje { get; set; } = string.Empty;
    
    [Url(ErrorMessage ="Foto perfil debe ser una url")]
    public string FotoPerfil { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password no puede ser vacio")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirm Password no puede ser vacio")]
    [Compare("Password", ErrorMessage = "Password y confirm password deben ser iguales")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

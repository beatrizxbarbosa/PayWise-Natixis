using PayWise.Server.Models;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace PayWise.Server.Dtos.User;

public class UserDto
{
    [Required]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    public string LastName { get; set; } = string.Empty;

    [Required]
    public DateOnly DateOfBirth { get; set; }

   // [StringLength(9, MinimumLength = 9, ErrorMessage = "O NIF deve ter 9 caracteres.")]
    public string Nif { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Password { get; set; } = string.Empty;

    public UserRole UserRole { get; set; } = UserRole.User;
}
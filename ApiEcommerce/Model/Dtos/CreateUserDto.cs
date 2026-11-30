using System;
using System.ComponentModel.DataAnnotations;

namespace ApiEcommerce.Model.Dtos;

public class CreateUserDto
{
    [Required(ErrorMessage = "el campo name es requerido")]
    public string? Name { get; set; }
    
    [Required(ErrorMessage = "el campo username es requerido")]
    public string? UserName { get; set; }

    [Required(ErrorMessage = "el campo password es requerido")]
    public string? Password { get; set; }

    [Required(ErrorMessage = "el campo role es requerido")]
    public string? Role { get; set; }
}

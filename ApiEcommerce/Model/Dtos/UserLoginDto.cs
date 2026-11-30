using System;
using System.ComponentModel.DataAnnotations;

namespace ApiEcommerce.Model.Dtos;

public class UserLoginDto
{
    [Required(ErrorMessage = "el campo username es requerido")]
    public string? UserName { get; set; }

    [Required(ErrorMessage = "el campo password es requerido")]
    public string? Password { get; set; }
}

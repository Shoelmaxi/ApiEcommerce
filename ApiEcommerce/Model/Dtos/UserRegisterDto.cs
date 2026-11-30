using System;

namespace ApiEcommerce.Model.Dtos;

public class UserRegisterDto
{
    public string? ID { get; set; }
    public string? Name { get; set; }
    public required string UserName { get; set; }
    public required string Password { get; set; }
    public string? Role { get; set; }
}

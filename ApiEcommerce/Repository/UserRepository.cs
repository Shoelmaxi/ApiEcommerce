using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security;
using System.Security.Claims;
using System.Text;
using ApiEcommerce.Model;
using ApiEcommerce.Model.Dtos;
using ApiEcommerce.Repository.IRepository;
using MapsterMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace ApiEcommerce.Repository;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _db;
    private string? secretKey;

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IMapper _mapper;

    public UserRepository(ApplicationDbContext db, IConfiguration configuration, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IMapper mapper)
    {
        _db = db;
        secretKey = configuration.GetValue<string>("ApiSetting:SecretKey");
        _userManager = userManager;
        _roleManager = roleManager;
        _mapper = mapper;
    }
    public ApplicationUser? GetUser(string id)
    {
        return _db.ApplicationUsers.FirstOrDefault(u => u.Id == id);
    }

    public ICollection<ApplicationUser> GetUsers()
    {
        return _db.ApplicationUsers.OrderBy(u => u.UserName).ToList();
    }

    public bool IsUniqueUser(string username)
    {
        return !_db.Users.Any(u => u.UserName.ToLower().Trim() == username.ToLower().Trim());
    }

    public async Task<UserLoginResponseDto> Login(UserLoginDto userLoginDto)
    {
        if (string.IsNullOrEmpty(userLoginDto.UserName))
        {
            return new UserLoginResponseDto()
            {
                Token="",
                User = null,
                Message = "El Username es requerido"
            };
        }
        var user = await _db.ApplicationUsers.FirstOrDefaultAsync<ApplicationUser>(u => u.UserName.ToLower().Trim() == userLoginDto.UserName.ToLower().Trim());
        if (user == null)
        {
            return new UserLoginResponseDto()
            {
                Token="",
                User = null,
                Message = "El Username no encontrado"
            };
        }
        if ( userLoginDto.Password == null)
        {
            return new UserLoginResponseDto()
            {
                Token = "",
                User = null,
                Message = "Password requerido"
            };
        }
        bool isValid = await _userManager.CheckPasswordAsync(user, userLoginDto.Password);
        if (!isValid)
        {
            return new UserLoginResponseDto()
            {
            Token="",
            User = null,
            Message = "Credenciales son incorrectas"
            };
        }
        // if (!BCrypt.Net.BCrypt.Verify(userLoginDto.Password, user.Password))
        // {
        //     return new UserLoginResponseDto()
        //     {
        //     Token="",
        //     User = null,
        //     Message = "Credenciales son incorrectas"
        //     };
        // }
        // JWT
        var handletToken = new JwtSecurityTokenHandler();
        if (string.IsNullOrWhiteSpace(secretKey))
        {
            throw new InvalidOperationException("SecretKey no esta configurada");
        }
        var roles = await _userManager.GetRolesAsync(user);
        var key = Encoding.UTF8.GetBytes(secretKey);
        var tokenDescription = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim("id", user.Id.ToString()),
                new Claim("username", user.UserName ?? string.Empty),
                new Claim(ClaimTypes.Role, roles.FirstOrDefault() ?? string.Empty),
            }),
            Expires = DateTime.UtcNow.AddHours(2),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = handletToken.CreateToken(tokenDescription);
        return new UserLoginResponseDto()
        {
            Token = handletToken.WriteToken(token),
            User = _mapper.Map<UserDataDto>(user),
            // User = new UserRegisterDto()
            // {
            //     UserName = user.UserName,
            //     Name = user.Name,
            //     Role = user.Role,
            //     Password = user.Password ?? ""
            // },
            Message = "Usuario logueado correctamente"
        };
    }

    public async Task<UserDataDto> Register(CreateUserDto createUserDto)
    {
        if (string.IsNullOrEmpty(createUserDto.UserName))
        {
            throw new ArgumentNullException("El Username es requerido");
        }
        if ( createUserDto.Password == null)
        {
            throw new ArgumentNullException("El Password es requerido");
        }
        var user = new ApplicationUser()
        {
            UserName = createUserDto.UserName,
            Email = createUserDto.UserName,
            NormalizedEmail = createUserDto.UserName.ToUpper(),
            Name = createUserDto.Name
        };
        var result = await _userManager.CreateAsync(user, createUserDto.Password);
        if (result.Succeeded)
        {
            var userRole = createUserDto.Role ?? "User";
            var roleExists = await _roleManager.RoleExistsAsync(userRole);
            if (!roleExists)
            {
                var identityRole = new IdentityRole(userRole);
                await _roleManager.CreateAsync(identityRole);
            }
            await _userManager.AddToRoleAsync(user, userRole);
            var createdUser = _db.ApplicationUsers.FirstOrDefault(u => u.UserName == createUserDto.UserName);
            return _mapper.Map<UserDataDto>(createdUser!);
        }
        var errors = string.Join(", ",result.Errors.Select(e => e.Description));
        throw new ApplicationException($"No se pudo realizar el registro: {errors}");


        // var encripterPassword = BCrypt.Net.BCrypt.HashPassword(createUserDto.Password);
        // var user = new User()
        // {
        //     UserName = createUserDto.UserName ?? "No Username",
        //     Name = createUserDto.Name,
        //     Role = createUserDto.Role,
        //     Password = encripterPassword


        // };

        // _db.Users.Add(user);
        // await _db.SaveChangesAsync();
        // return user;
    }
}

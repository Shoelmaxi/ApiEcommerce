using System;
using ApiEcommerce.Model;
using ApiEcommerce.Model.Dtos;
using Mapster;

namespace ApiEcommerce.Mapping;

public class UserMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<User, UserDto>();
        config.NewConfig<UserDto, User>();
        config.NewConfig<User, CreateUserDto>();
        config.NewConfig<CreateUserDto, User>();
        config.NewConfig<User, UserLoginDto>();
        config.NewConfig<UserLoginDto, User>();
        config.NewConfig<User, UserLoginResponseDto>();
        config.NewConfig<UserLoginResponseDto, User>();
        config.NewConfig<ApplicationUser, UserDataDto>()
            .Map(dest => dest.Username, src => src.UserName);
        config.NewConfig<UserDataDto, ApplicationUser>()
            .Map(dest => dest.UserName, src => src.Username);
        config.NewConfig<ApplicationUser, UserDto>();
        config.NewConfig<UserDto, ApplicationUser>();
    }
}

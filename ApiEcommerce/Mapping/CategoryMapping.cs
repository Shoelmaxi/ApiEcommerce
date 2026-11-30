using System;
using ApiEcommerce.Model.Dtos;
using Mapster;

namespace ApiEcommerce.Mapping;

public class CategoryMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Category, CategoryDto>();
        config.NewConfig<CategoryDto, Category>();
        config.NewConfig<Category, CreateCategoryDto>();
        config.NewConfig<CreateCategoryDto, Category>();
    }
}

using System;
using ApiEcommerce.Model;
using ApiEcommerce.Model.Dtos;
using Mapster;

namespace ApiEcommerce.Mapping;

public class ProductMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Product, ProductDto>()
            .Map(dest => dest.CategoryName, src => src.Category.Name);
        config.NewConfig<ProductDto, Product>()
            .Map(dest => dest.Category.Name, src => src.CategoryName);
        config.NewConfig<Product, CreateProductDto>();
        config.NewConfig<CreateProductDto, Product>();
        config.NewConfig<Product, UpdateProductDto>();
        config.NewConfig<UpdateProductDto, Product>();
    }
}

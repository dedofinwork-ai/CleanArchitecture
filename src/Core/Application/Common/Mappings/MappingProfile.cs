using AutoMapper;
using Domain.Entities;
using Application.Products.DTOs;

namespace Application.Common.Mappings;

/// <summary>
/// AutoMapper profile for Product mappings
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, ProductDto>();
    }
}

using System;
using AutoMapper;
using Product.Application.DTOs;
using Product.Domain.Entities;

namespace Product.Application.Mapper;

public class MappingProfile: Profile
{
    public MappingProfile()
    {
        CreateMap<Domain.Entities.Product, ProductDTO>();
        CreateMap<ProductDTO,Domain.Entities.Product>();
    }

}
using AutoMapper;
using ProductManagementAPI.Application.DTOs;
using ProductManagementAPI.Domain.Entities;

namespace ProductManagementAPI.Application.Mapping
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            // Product
            CreateMap<ProductRequestDto, Product>();
            CreateMap<Product, ProductResponseDto>();

            // Item
            CreateMap<ItemRequestDto, Item>();
            CreateMap<Item, ItemResponseDto>();
        }
    }
}
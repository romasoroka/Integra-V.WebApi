using AutoMapper;
using Integra_V.Application.Products.Commands;
using Integra_V.Application.Products.Dtos;
using Integra_V.Domain.Models;
using System.Text.Json;


namespace Integra_V.Application.MappingProfiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            // Entity → DTO
            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : string.Empty))
                .ForMember(dest => dest.SubCategoryName,
                    opt => opt.MapFrom(src => src.SubCategory != null ? src.SubCategory.Name : string.Empty))
                .ForMember(dest => dest.Specifications, opt => opt.MapFrom(src => src.Specifications));


            CreateMap<Product, ProductShortDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : string.Empty))
                .ForMember(dest => dest.SubCategoryName,
                    opt => opt.MapFrom(src => src.SubCategory != null ? src.SubCategory.Name : string.Empty));

            // Command → Entity
            CreateMap<CreateProductCommand, Product>()
                .ForMember(dest => dest.ProductImages, opt => opt.Ignore());

            CreateMap<UpdateProductCommand, Product>()
                .ForMember(dest => dest.ProductImages, opt => opt.Ignore());

            CreateMap<ProductSpecification, ProductSpecificationDto>();
            CreateMap<ProductSpecificationDto, ProductSpecification>();

        }
    }
}

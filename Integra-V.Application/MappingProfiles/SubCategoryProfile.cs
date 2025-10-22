using AutoMapper;
using Integra_V.Application.SubCategories.Commands;
using Integra_V.Application.SubCategories.Dtos;
using Integra_V.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integra_V.Application.MappingProfiles
{
    public class SubCategoryProfile : Profile
    {
        public SubCategoryProfile()
        {
            CreateMap<CreateSubCategoryCommand, SubCategory>();
            CreateMap<UpdateSubCategoryCommand, SubCategory>();
            CreateMap<SubCategory, SubCategoryDto>();        }
    }
}

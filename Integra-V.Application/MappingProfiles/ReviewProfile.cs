using AutoMapper;
using Integra_V.Application.Reviews.Commands;
using Integra_V.Application.Reviews.Dtos;
using React.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integra_V.Application.MappingProfiles
{
    public class ReviewProfile : Profile
    {
        public ReviewProfile()
        {
            CreateMap<CreateReviewCommand, Review>()
                .ForMember(dest => dest.ReviewImage, opt => opt.Ignore()); 

            CreateMap<UpdateReviewCommand, Review>()
                .ForMember(dest => dest.ReviewImage, opt => opt.Ignore());

            CreateMap<Review, ReviewDto>();
        }
    }
}

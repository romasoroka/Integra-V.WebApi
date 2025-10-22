using AutoMapper;
using Integra_V.Application.Users.Commands;
using Integra_V.Domain.Constants;
using Integra_V.Domain.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integra_V.Application.MappingProfiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<CreateUserCommand, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore()) 
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => UserRoles.User));
        }
    }
}

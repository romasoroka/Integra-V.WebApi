using AutoMapper;
using Integra_V.Application.IRepositories;
using Integra_V.Application.Services.Abstractions;
using Integra_V.Application.Users.Commands;
using Integra_V.Domain.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integra_V.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;
        private readonly IMapper _mapper;
        public UserService(IUserRepository userRepo, IMapper mapper)
        {
            _userRepo = userRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _userRepo.GetAllAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _userRepo.GetByIdAsync(id);
        }

        public async Task<User> CreateUserAsync(CreateUserCommand command)
        {
            var user = _mapper.Map<User>(command);

            var hasher = new PasswordHasher<User>();
            user.PasswordHash = hasher.HashPassword(user, command.Password);

            await _userRepo.AddAsync(user);
            return user;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null)
                return false;

            return await _userRepo.RemoveAsync(user);
        }
    }
}

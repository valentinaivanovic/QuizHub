using AutoMapper;
using KvizWebServer.DTO.User.Request;
using KvizWebServer.Infrastructure;
using KvizWebServer.Interfaces;
using KvizWebServer.Models.User;
using KvizWebServer.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace KvizWebServer.Services
{
    public class UserService : IUserService
    {
        private readonly IMapper _mapper;
        private readonly QuizHubDbContext _dbContext;
        private readonly ITokenService _tokenService;
        private readonly IFileStorageService _fileStorageService;
        private readonly IPasswordHasherService _passwordHasherService;

        public UserService(IMapper mapper, QuizHubDbContext dbContext, ITokenService tokenService, IPasswordHasherService passwordHasherService, IFileStorageService fileStorageService)
        {
            _mapper = mapper;
            _dbContext = dbContext;
            _tokenService = tokenService;
            _fileStorageService = fileStorageService;
            _passwordHasherService = passwordHasherService;
        }

        public string Login(LoginRequestDTO loginDto)
        {
            User user;

            if (loginDto.Identifier.Contains("@"))
            {
                user = _dbContext.Users.FirstOrDefault(x => x.Email == loginDto.Identifier);
            }
            else
            {
                user = _dbContext.Users.FirstOrDefault(x => x.Username == loginDto.Identifier);
            }

            if (user == null)
            {
                throw new UnauthorizedException("Invalid login credentials.");
            }

            if (_passwordHasherService.VerifyPassword(loginDto.Password, user.Password))
            {
                return _tokenService.GenerateToken(user.Username);
            }
            else
            {
                throw new UnauthorizedException("Invalid login credentials.");
            }
        }

        public string Registration(RegistrationRequestDTO registrationDto)
        {
            if (_dbContext.Users.Any(u => u.Username == registrationDto.Username))
            {
                throw new AlreadyExistsException("Username", registrationDto.Username);
            }

            if (_dbContext.Users.Any(u => u.Email == registrationDto.Email))
            {
                throw new AlreadyExistsException("Email", registrationDto.Email);
            }

            string imageName = _fileStorageService.SaveFile(registrationDto.Image);

            User user = _mapper.Map<User>(registrationDto);
            user.Image = imageName;
            user.Password = _passwordHasherService.HashPassword(registrationDto.Password);

            _dbContext.Users.Add(user);

            int changes = _dbContext.SaveChanges();

            if (changes > 0)
            {
                return _tokenService.GenerateToken(user.Username);
            }
            else
            {
                throw new DataNotSavedException("User", user.Username);
            }
        }

        public List<string> GetUsers()
        {
            List<string> response = _dbContext.Users.Select(u => u.Username).ToList();

            return response;
        }

        public string GetProfileImage(string username)
        {
            User u = _dbContext.Users.FirstOrDefault(x => x.Username == username);

            if (u == null)
                throw new NotFoundException(username);

            return u.Image;
        }
    }
}
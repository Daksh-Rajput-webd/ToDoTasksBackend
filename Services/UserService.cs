using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using ToDoTasksBackend.Data;
using ToDoTasksBackend.DTOs;
using ToDoTasksBackend.Models;

using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace ToDoTasksBackend.Services
{
    public class UserService : IUserService
    {
        private readonly DataContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;

        public UserService(DataContext context, IMapper mapper, IConfiguration configuration)
        {
            _context = context;
            _mapper = mapper;
            _configuration = configuration;
        }
        public async Task<Guid> RegisterUser(RegisterDTO newUser)
        {
            User user = _mapper.Map<User>(newUser);
            bool userAlreadyExists = await _context.UserMaster.AnyAsync(u => u.Email == newUser.Email);
            if (userAlreadyExists)
            {
                throw new Exception("User/Email already exists!");
            }

            CreatePasswordHash(newUser.Password, out byte[] passwordHash, out byte[] passwordSalt);
            user.PasswordHash = passwordHash;
            user.PasswordSalt = passwordSalt;

            await _context.UserMaster.AddAsync(user);

            await _context.SaveChangesAsync();

            return user.UserId;
        }

        private void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using (var hmac = new HMACSHA512())
            {
                passwordSalt = hmac.Key;
                passwordHash = hmac.ComputeHash(
                    System.Text.Encoding.UTF8.GetBytes(password)
                );
            }
        }

        public async Task<List<User>> GetAllUsers()
        {
            return await _context.UserMaster.ToListAsync();
        }

        public async Task<string> Login(LoginDTO userSignIn)
        {
            User? userExists = await _context.UserMaster.FirstOrDefaultAsync(u => u.Email == userSignIn.Email);
            if (userExists == null)
            {
                throw new Exception("User not found");
            }

            else if (!VerifyPasswordHash(userSignIn.Password, userExists.PasswordHash, userExists.PasswordSalt))
            {
                throw new Exception("Invalid Password or Email");
            }
            else
            {
                return CreateToken(userExists);
            }
        }

        private bool VerifyPasswordHash(string password, byte[] storedPsHash, byte[] storedPsSalt)
        {
            using (var hmac = new HMACSHA512(storedPsSalt))
            {
                byte[] computedHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return computedHash.SequenceEqual(storedPsHash);
            }
        }

        private string CreateToken(User user)
        {
            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Email, user.Email)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetSection("AppSettings:Token").Value!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
            );

            var jwt = new JwtSecurityTokenHandler();

            return jwt.WriteToken(token);
        }
    }
}

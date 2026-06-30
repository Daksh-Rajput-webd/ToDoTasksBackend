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
using MimeKit;
using System.Net.Mail;
using System.Net;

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

            SendWelcomeEmail("daksh-app-user@outlook.com", "Test User");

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

        public void SendWelcomeEmail(string recipientEmail, string recipientName)
        {
            var fromAddress = new MailAddress("daksh-app-user@outlook.com", "Your Own Task Manager");
            var toAddress = new MailAddress(recipientEmail, recipientName);
            const string fromPassword = "secureGEN@123";
            const string subject = "Welcome to Our App!";
            string body = $"Hi {recipientName},\n\nWelcome to our platform! We're excited to have you on board.\n\nBest regards,\nThe Team";

            var smtp = new SmtpClient
            {
                Host = "smtp-mail.outlook.com",
                Port = 587,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
            };

            using (var message = new MailMessage(fromAddress, toAddress)
            {
                Subject = subject,
                Body = body
            })
            {
                smtp.Send(message);
            }
        }
    }
}

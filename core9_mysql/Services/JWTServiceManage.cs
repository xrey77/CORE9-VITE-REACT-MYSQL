using System.Security.Claims;
using System.Text;
using core9_mysql.Helpers;
using core9_mysql.Entities;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;

namespace core9_mysql.Services;

public interface IJWTTokenServices
{
    JWTTokens Authenticate(User users);
}
public class JWTServiceManage : IJWTTokenServices
{
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _dbcontext;
 
        public JWTServiceManage(IConfiguration configuration, ApplicationDbContext dbContext)
        {
            _configuration = configuration;
            _dbcontext = dbContext;
        }

        public JWTTokens Authenticate(User users) // Note: ? if you return null
        {
            if (!_dbcontext.Users.Any(e => e.UserName == users.UserName && e.Password == users.Password))
            {
                return null;
            }

            var tokenhandler = new JwtSecurityTokenHandler();
            // FIX CS8604: Added ?? string.Empty
            var tkey = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? string.Empty);
            
            var ToeknDescp = new SecurityTokenDescriptor
            {
                Subject = new System.Security.Claims.ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.Name, users.UserName ?? "Unknown")
                }),
                Expires = DateTime.UtcNow.AddMinutes(5),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(tkey), SecurityAlgorithms.HmacSha256Signature)
            };
            
            var toekn = tokenhandler.CreateToken(ToeknDescp);

            // FIX CS9035: Initialized required member 'refToken'
            return new JWTTokens 
            { 
                Token = tokenhandler.WriteToken(toekn),
                refToken = string.Empty // Or generate a real refresh token here
            };
        }

}    
    

using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using core9_mysql.dto;
using core9_mysql.Entities;
using core9_mysql.Helpers;
using core9_mysql.Services;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace core9_mysql.Controllers.Auth;
    
[ApiExplorerSettings(GroupName = "Sign-in to User Account")]
[AllowAnonymous] 
[ApiController]
[Route("[controller]")]
public class LoginController : ControllerBase
{
    private readonly IJWTTokenServices _jwttokenservice;

    private IAuthService _authService;
    private IMapper _mapper;
    private readonly IConfiguration _configuration;  

    private readonly IWebHostEnvironment _env;

    private readonly ILogger<LoginController> _logger;

    public LoginController(
        IJWTTokenServices jWTTokenServices,
        IConfiguration configuration,
        IWebHostEnvironment env,
        IAuthService authService,
        IMapper mapper,
        ILogger<LoginController> logger
        )
    {
        _jwttokenservice = jWTTokenServices;        
        _configuration = configuration;  
        _authService = authService;
        _mapper = mapper;
        _logger = logger;
        _env = env;        
    }  

    [HttpPost("/signin")]
    public IActionResult signin(UserLogin model) {
            try {
                 User xuser = _authService.SigninUser(model.Username, model.Password);
                 if (xuser != null) {

                    var tokenHandler = new JwtSecurityTokenHandler();
                    // var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);
                    var jwtKey = _configuration["Jwt:Key"];
                    if (string.IsNullOrEmpty(jwtKey)) 
                    {
                        throw new InvalidOperationException("JWT Key is missing from configuration.");
                    }
                    var key = Encoding.ASCII.GetBytes(jwtKey);

                    var tokenDescriptor = new SecurityTokenDescriptor
                    {
                        Subject = new ClaimsIdentity(new Claim[]
                        {
                            new Claim(ClaimTypes.NameIdentifier, xuser.Id.ToString()),
                            new Claim(ClaimTypes.Name, xuser.UserName)
                            // Add other claims as needed
                        }),
                        Expires = DateTime.UtcNow.AddHours(1), // Set token expiration
                        SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                        Issuer = _configuration["Jwt:Issuer"],
                        Audience = _configuration["Jwt:Audience"]
                    };
                    var token = tokenHandler.CreateToken(tokenDescriptor);
                    var tokenString = tokenHandler.WriteToken(token);

                    var role = _authService.getRolename(xuser.RolesId);
                    return Ok(new { 
                        message = "You have logged-in successfully..",
                        id = xuser.Id,
                        lastname = xuser.LastName,
                        firstname = xuser.FirstName,
                        username = xuser.UserName,
                        roles = role.Name,
                        isactivated = xuser.Isactivated,
                        isblocked = xuser.Isblocked,
                        profilepic = xuser.Profilepic,
                        qrcodeurl = xuser.Qrcodeurl,
                        token = tokenString
                        });
                 } else {
                    return NotFound(new { message = "Username not found.."});
                 }
            }
            catch (AppException ex)
            {
                return BadRequest(new { message = ex.Message});
            }

    }
}

    

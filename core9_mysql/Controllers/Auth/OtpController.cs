using AutoMapper;
using Google.Authenticator;
using Microsoft.AspNetCore.Mvc;
using core9_mysql.dto;
using core9_mysql.Services;

namespace core9_mysql.Controllers.Auth;

[ApiExplorerSettings(GroupName = "Validate OTP Code from Authenticator App")]
[ApiController]
[Route("[controller]")]
public class OtpController : ControllerBase {

    private IUserService _userService;
    private IMapper _mapper;
    private readonly IConfiguration _configuration;  

    private readonly IWebHostEnvironment _env;

    private readonly ILogger<OtpController> _logger;

    public OtpController(
        IConfiguration configuration,
        IWebHostEnvironment env,
        IUserService userService,
        IMapper mapper,
        ILogger<OtpController> logger
        )
    {
        _configuration = configuration;  
        _userService = userService;
        _mapper = mapper;
        _logger = logger;
        _env = env;        
    }  

    [HttpPost("/api/validateotp")]
    public IActionResult validateOTP(OtpModel model) {
        try {
            var user = _userService.GetById(model.Id);
            if (user != null) {
                var secret = user.Secretkey;
                var otp = model.Otp;
                TwoFactorAuthenticator twoFactor =  new TwoFactorAuthenticator();
                bool isValid = twoFactor.ValidateTwoFactorPIN(secret, otp , false);
                if (isValid)
                {
                    return Ok(new { message = "OTP code has been validated successfully, pls. wait.", username=user.UserName});
                } 
            }
            return NotFound(new {message = "Invalid OTP Code, please try again." });
        } catch(Exception ex) {
            return BadRequest(new { message = ex.Message});
        }
    }
}
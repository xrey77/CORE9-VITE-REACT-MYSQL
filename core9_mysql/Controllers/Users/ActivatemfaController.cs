using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Google.Authenticator;
using Microsoft.AspNetCore.Authorization;
using core9_mysql.dto;
using core9_mysql.Services;

namespace core9_mysql.Controllers.Users;

[ApiExplorerSettings(GroupName = "Enable or Disable 2-Factor Authentication")]
[Authorize]
[ApiController]
[Route("[controller]")]
public class ActivatemfaController : ControllerBase {

    private IUserService _userService;

    private IMapper _mapper;
    private readonly IConfiguration _configuration;  

    private readonly IWebHostEnvironment _env;

    private readonly ILogger<ActivatemfaController> _logger;

    public ActivatemfaController(
        IConfiguration configuration,
        IWebHostEnvironment env,
        IUserService userService,
        IMapper mapper,
        ILogger<ActivatemfaController> logger
        )
    {
        _configuration = configuration;  
        _userService = userService;
        _mapper = mapper;
        _logger = logger;
        _env = env;        
    }  

    [HttpPut("/api/enablemfa/{id}")]
    public IActionResult EnableMFA(int id, MfaModel model) {
        if (model.Twofactorenabled == true) {
            var user = _userService.GetById(id);
            if(user != null) {
                // REMOVED: QRCode qrimageurl = new QRCode(); // This was causing the error
                
                var fullname = user.FirstName + " " + user.LastName;
                TwoFactorAuthenticator twoFactor = new TwoFactorAuthenticator();
                
                // GenerateSetupCode returns a SetupCode object containing everything you need
                var setupInfo = twoFactor.GenerateSetupCode(fullname, user.Email, user.Secretkey, false, 3);
                
                // setupInfo already contains the Base64 image URL string
                var imageUrl = setupInfo.QrCodeSetupImageUrl;
                
                _userService.ActivateMfa(id, true, imageUrl);
                
                return Ok(new {
                    message = "Multi-Factor Authenticator has been enabled.",
                    qrcode = imageUrl 
                });
            } else {
                return NotFound(new { message = "User not found." });
            }
        } else {
            _userService.ActivateMfa(id, false, "");
            return Ok(new { message = "Multi-Factor Authenticator has been disabled." });
        }
    }

}    

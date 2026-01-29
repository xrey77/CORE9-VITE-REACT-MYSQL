using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using core9_mysql.dto;
using core9_mysql.Services;
using core9_mysql.Entities;
using core9_mysql.Helpers;

namespace core9_mysql.Controllers.Auth;
    
[ApiExplorerSettings(GroupName = "Sign-up or Account Registration")]
[AllowAnonymous]
[ApiController]
[Route("[controller]")]
public class RegisterController : ControllerBase
{
    /* private EmailService _emailService;    */
    private IAuthService _authService;
    private IMapper _mapper;
    private readonly IWebHostEnvironment _env;
    private readonly IConfiguration _configuration;  
    private readonly ILogger<RegisterController> _logger;
    
    public RegisterController(
        IWebHostEnvironment env,
        IAuthService userService,
        IConfiguration configuration,
        IMapper mapper,
        ILogger<RegisterController> logger
        /* EmailService emailService,*/
        )
    {   
        _authService = userService;
        _configuration = configuration;  
        _mapper = mapper;
        _logger = logger;
        _env = env;
        /* _emailService = emailService; */
    }  

    [HttpPost("/signup")]
    public IActionResult signup(UserRegister model) {
        DateTime now = DateTime.Now;
        var user = _mapper.Map<User>(model);
            try
            {
                user.LastName = model.Lastname;
                user.FirstName = model.Firstname;
                user.Email = model.Email;
                user.Mobile = model.Mobile;
                user.UserName = model.Username;
                user.CreatedAt = now;
                _authService.SignupUser(user, model.Password);
                string fullname = model.Firstname + " " + model.Lastname;
                string emailaddress = model.Email;
                // string htmlmsg = "<div><p>Please click Activate button below to confirm you email address and activate your account.</p>"+
                //             "<a href=\"https://localhost:7280/api/activateuser/id=" + user.Id.ToString() + "\" style=\"background-color: green;color:white;text-decoration: none;border-radius: 20px; \">&nbsp;&nbsp; Activate Account &nbsp;&nbsp;</a></div>";
                // string subject = "Barclays Account Activation";                
                // IF YOU WISH TO USE USER EMAIL ACTIVATION, JUST UNCOMMENT _emailService.sendMail
                // _emailService.sendMail(emailaddress, fullname, subject, htmlmsg);
                // and comment  user.Isactivated = 1;    
                // return Ok(new {statuscode = 200, message = "Please check your e-mail inbox and click button activation"});
                return Ok(new { message = "You have registered successfully, please login now."});
            }
            catch (AppException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
    }
}
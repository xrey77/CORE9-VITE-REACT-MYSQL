using Microsoft.AspNetCore.Mvc;
using core9_mysql.Services;
using core9_mysql.Helpers;

namespace core9_mysql.Controllers.Users;

[ApiExplorerSettings(GroupName = "Forgot User Password")]
[ApiController]
[Route("[controller]")]
public class ActivateUserController : ControllerBase {
    private IUserService _userService;
    private EmailService _emailService;    
    private readonly IConfiguration _configuration;  
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<ActivateUserController> _logger;

    public ActivateUserController(
        IConfiguration configuration,
        IWebHostEnvironment env,
        EmailService emailService,
        IUserService userService,
        ILogger<ActivateUserController> logger
        )
    {
        _configuration = configuration;  
        _emailService = emailService;
        _userService = userService;
        _logger = logger;
        _env = env;        
    }  

        [HttpGet("/api/activateuser/{id}")]
        public IActionResult ActivateUser(int id) {
            try
            {
                    //GET USER INFO
                    var user = _userService.GetById(id);
                    string email = user.Email;
                    string fullname = user.FirstName + " " + user.LastName;
                    string subj = "Account Activation Confirmation";
                    string htmlmsg = "<div><p><strong>Congratiolation</strong>, your Account has been activated successfully..</p></div>";
                   _userService.ActivateUser(id);
                    //SEND ACTIONVATION CONFIRMATION
                  _emailService.sendMail(email, fullname, subj, htmlmsg);
                return Ok(new {message = "Your Account is activated successfully."});
            }
            catch (AppException ex)
            {
                return BadRequest(new {message = ex.Message });
            }
    }
}    
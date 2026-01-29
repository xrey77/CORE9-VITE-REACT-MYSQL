using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using core9_mysql.dto;
using core9_mysql.Helpers;
using core9_mysql.Services;

namespace core9_mysql.Controllers.Users;

[ApiExplorerSettings(GroupName = "List All Users")]
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class GetallController : ControllerBase {
       
        private IUserService _userService;
        private IMapper _mapper;
        private readonly IConfiguration _configuration;  
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<GetallController> _logger;

        public GetallController(
            IConfiguration configuration,
            IWebHostEnvironment env,
            IUserService userService,
            IMapper mapper,
            ILogger<GetallController> logger
            )
        {
            _configuration = configuration;  
            _userService = userService;
            _mapper = mapper;
            _logger = logger;
            _env = env;        
        }  

        [HttpGet]
        public IActionResult getAllusers() {
            try {                
                var user = _userService.GetAll();
                var model = _mapper.Map<IList<UserModel>>(user);
                return Ok(model); 
            } catch(AppException ex) {
                return BadRequest(new {message = ex.Message});
            }
        }
}

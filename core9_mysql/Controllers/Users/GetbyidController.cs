using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using core9_mysql.Services;
using core9_mysql.dto;
using core9_mysql.Helpers;

namespace core9_mysql.Controllers.Users;

[ApiExplorerSettings(GroupName = "Retrieve User ID")]
[Authorize]    
[ApiController]
[Route("[controller]")]
public class GetbyidController : ControllerBase {
        private IUserService _userService;
        private IMapper _mapper;
        private readonly IConfiguration _configuration;  
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<GetbyidController> _logger;

        public GetbyidController(IConfiguration configuration,IWebHostEnvironment env,IUserService userService,IMapper mapper,ILogger<GetbyidController> logger)
        {
            _configuration = configuration;  
            _userService = userService;
            _mapper = mapper;
            _logger = logger;
            _env = env;        
        }  

        [HttpGet("/api/getuserbyid/{id}")]
        public IActionResult getByuserid(int id) {
            try {
                var user = _userService.GetById(id);
                var model = _mapper.Map<UserModel>(user);
                return Ok(new {message = "User found, retrieving record, please wait.",user = model});
            } catch(AppException ex) {
                return BadRequest(new {message = ex.Message});
            }
        }
}

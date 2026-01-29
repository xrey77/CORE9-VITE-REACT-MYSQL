using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using core9_mysql.Services;
using core9_mysql.dto;
using core9_mysql.Helpers;

namespace core9_mysql.Controllers.Products;

[ApiExplorerSettings(GroupName = "Get Product Id")]
[Authorize]
[ApiController]
[Route("[controller]")]
public class GetProductById : ControllerBase {
    private IProductService _productService;
    private IMapper _mapper;
    private readonly IConfiguration _configuration;  
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<GetProductById> _logger;

    public GetProductById(
        IConfiguration configuration,
        IWebHostEnvironment env,
        IProductService productService,
        IMapper mapper,
        ILogger<GetProductById> logger
        )
    {
        _configuration = configuration;  
        _productService = productService;
        _mapper = mapper;
        _logger = logger;
        _env = env;        
    }  

    [HttpGet("/api/getproductid/{id}")]
    public IActionResult GetProductId(int id) {
        try {                
            var prod = _productService.GetProductById(id);
            var prods = _mapper.Map<ProductModel>(prod);
            return Ok(new {message = "Product found.", product = prods});
        } catch(AppException ex) {
            return BadRequest(new {message = ex.Message});
        }
    }
}    

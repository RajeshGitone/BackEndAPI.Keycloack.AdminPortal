using AutoMapper;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<BrandController> _logger;
        private readonly IMapper _mapper;

        public BrandController(IUnitOfWork unitOfWork,ILogger<BrandController> logger,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Brand>>> GetBrandByIdAsync(int Id)
        {
            _logger.LogInformation("Fetching Brand by Id.");
            var brand = await _unitOfWork.BrandServices.GetBrandByIdAsync(Id);

            var brandDto = _mapper.Map<IEnumerable<Brand>>(brand);
            return Ok(brandDto);
        }
    }
}

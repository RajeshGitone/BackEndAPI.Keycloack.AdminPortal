using AutoMapper;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandSubCategoryListController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<BrandSubCategoryListController> _logger;
        private readonly IMapper _mapper;

        public BrandSubCategoryListController(IUnitOfWork unitOfWork,ILogger<BrandSubCategoryListController> logger,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }
        [HttpGet("SelectBrandSubCategoryListPagination")]
        public async Task<ActionResult<IEnumerable<BrandSubCategoryListDto>>> GetBrandSubCategoryListPaginationAsync(
            int Page=1,
            int PageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null,
            BrandSubCategoryListSortOption? sortOption = null)
        {
            _logger.LogInformation("Fetching BrandSubCategoryList with pagination, search, and sorting options.");
            var brandSubCategoryList = await _unitOfWork.BrandSubCategoryListServices.GetBrandSubCategoryListPaginationAsync(Page, PageSize, searchTerm, filterCriteria, sortOption);
            var totalCount = await _unitOfWork.BrandSubCategoryListServices.GetBrandSubCategoryListCountAsync(searchTerm, filterCriteria);

            var brandSubCategoryListDto = _mapper.Map<IEnumerable<BrandSubCategoryListDto>>(brandSubCategoryList);
            return Ok(new
            {   Page,
                PageSize,
                TotalRecords = totalCount,
                data = brandSubCategoryListDto 
            });
        }
        [HttpGet("GetBrandSubCategoryListById")]
        public async Task<ActionResult<IEnumerable<BrandSubCategoryList>>> GetBrandSubCategoryListById(int Id)
        {
            _logger.LogInformation($"Gettting BrandSubCategoryList by Id: {Id}");
            var brandSubCategoryList = await _unitOfWork.BrandSubCategoryListServices.GetBrandSubCategoryListByIdAsync(Id);
            if(brandSubCategoryList == null)
            {
                _logger.LogError($"Brand with Id: {Id}, not found.");
                return NotFound("No data found");
            }

            var brandSubCategoryListDto = _mapper.Map<IEnumerable<BrandSubCategoryListDto>>(brandSubCategoryList);
            return Ok(brandSubCategoryListDto);
        }
    }
}

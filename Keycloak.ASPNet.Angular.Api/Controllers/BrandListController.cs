using AutoMapper;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.DTOs.TextTranslationsDTO;
using Keycloak.ASPNet.Angular.Api.DTOS;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;


namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandListController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<BrandListController> _logger;
        private readonly IMapper _mapper;

        public BrandListController(IUnitOfWork unitOfWork,ILogger<BrandListController> logger,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }
        [HttpGet("SelectBrandList")]
        public async Task<ActionResult<IEnumerable<BrandListDto>>> GetBrandListPaginationAsync(
    int Page = 1,
    int PageSize = 10,
    string? searchTerm = null,
    string? filterCriteria = null,
    BrandListSortOption? sortOption = null)
        {
            _logger.LogInformation("Fetching BrandList with pagination, search, and sorting options.");

            // Make sure you are applying the same filters here that are used in the repository
            var brandList = await _unitOfWork.BrandListServices.GetBrandListPaginationAsync(Page, PageSize, searchTerm, filterCriteria, sortOption);
            var totalCount = await _unitOfWork.BrandListServices.GetBrandListCountAsync(searchTerm, filterCriteria);

            // Map BrandList to BrandListDto for the response
            var brandListDto = _mapper.Map<IEnumerable<BrandListDto>>(brandList);

            return Ok(new
            {
                Page,
                PageSize,
                TotalRecords = totalCount,  // Ensure this is correctly calculated
                data = brandListDto
            });
        }

        [HttpGet("GetBrandSubCategory")]
        public async Task<ActionResult<IEnumerable<BrandSubCategory>>> GetRequestTypeCityById(String category)
        {
            _logger.LogInformation($"Gettting BrandSubCategory by Category: {category}");
            var brandSubCategory = await _unitOfWork.BrandListServices.GetBrandSubCategoryByCategoryAsync(category);
            if (brandSubCategory == null)
            {
                _logger.LogWarning($"BrandSubCategory with ID: {category} not found.");
                return NotFound(new { message = "RequestTypeCity not found" });
            }

            var brandSubCategoryDto = _mapper.Map<IEnumerable<BrandSubCategoryDto>>(brandSubCategory);
            return Ok(brandSubCategoryDto);
        }

        [HttpGet("ExportBrandList/Export")]
        public async Task<ActionResult> ExportBrandListToExcelAsync()
        {

            _logger.LogInformation("Exporting BrandList to Excel file.");
            var fileContent = await _unitOfWork.BrandListServices.ExportBrandListToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "BrandList.xlsx");
        }
    }
}

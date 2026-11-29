using AutoMapper;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecycleCollectionCentersController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RecycleCollectionCentersController> _logger;
        private readonly IMapper _mapper;

        public RecycleCollectionCentersController(IUnitOfWork unitOfWork, ILogger<RecycleCollectionCentersController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        // Get RecycleCollectionCenters with pagination, search, and sorting
        [HttpGet("GetRecycleCollectionCenters")]
        public async Task<ActionResult<IEnumerable<RecycleCollectionCenterDto>>> GetRecycleCollectionCentersPaginationAsync(
            int Page = 1,
            int PageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null,
            RecycleCollectionCenterSortOption? sortOption = null)
        {
            _logger.LogInformation("Fetching RecycleCollectionCenters with pagination, search, and sorting options.");

            // Apply the same filters and sorting as the repository
            var recycleCollectionCenters = await _unitOfWork.RecycleCollectionCenterServices.GetRecycleCollectionCentersPaginationAsync(
                Page, PageSize, searchTerm, filterCriteria, sortOption);
            var totalCount = await _unitOfWork.RecycleCollectionCenterServices.GetRecycleCollectionCentersCountAsync(searchTerm, filterCriteria);

            // Map RecycleCollectionCenter models to RecycleCollectionCenterDto for the response
            var recycleCollectionCentersDto = _mapper.Map<IEnumerable<RecycleCollectionCenterDto>>(recycleCollectionCenters);

            return Ok(new
            {
                Page,
                PageSize,
                TotalRecords = totalCount,  // Ensure this is correctly calculated
                data = recycleCollectionCentersDto
            });
        }

        // Get RecycleCollectionCenter by ID
        [HttpGet("GetRecycleCollectionCenterById/{id}")]
        public async Task<ActionResult<RecycleCollectionCenterDto>> GetRecycleCollectionCenterByIdAsync(long id)
        {
            _logger.LogInformation($"Fetching RecycleCollectionCenter by ID: {id}");

            var recycleCollectionCenter = await _unitOfWork.RecycleCollectionCenterServices.GetRecycleCollectionCenterByIDAsync(id);

            if (recycleCollectionCenter == null)
            {
                _logger.LogWarning($"RecycleCollectionCenter with ID: {id} not found.");
                return NotFound(new { message = "RecycleCollectionCenter not found" });
            }

            // Map RecycleCollectionCenter model to RecycleCollectionCenterDto for the response
            var recycleCollectionCenterDto = _mapper.Map<RecycleCollectionCenterDto>(recycleCollectionCenter);

            return Ok(recycleCollectionCenterDto);
        }

        // Export RecycleCollectionCenters to Excel
        [HttpGet("ExportRecycleCollectionCenters/Export")]
        public async Task<ActionResult> ExportRecycleCollectionCentersToExcelAsync()
        {
            _logger.LogInformation("Exporting RecycleCollectionCenters to Excel file.");
            var fileContent = await _unitOfWork.RecycleCollectionCenterServices.ExportRecycleCollectionCentersToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "RecycleCollectionCenters.xlsx");
        }
    }
}

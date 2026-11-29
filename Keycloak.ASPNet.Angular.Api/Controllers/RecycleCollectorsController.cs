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
    public class RecycleCollectorsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RecycleCollectorsController> _logger;
        private readonly IMapper _mapper;

        public RecycleCollectorsController(IUnitOfWork unitOfWork, ILogger<RecycleCollectorsController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        [HttpGet("GetRecycleCollectors")]
        public async Task<ActionResult<IEnumerable<RecycleCollectorDto>>> GetRecycleCollectorsPaginationAsync(
            int Page = 1,
            int PageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null,
            RecycleCollectorSortOption? sortOption = null)
        {
            _logger.LogInformation("Fetching RecycleCollectors with pagination, search, and sorting options.");

            // Apply the same filters and sorting as the repository
            var recycleCollectors = await _unitOfWork.RecycleCollectorServices.GetRecycleCollectorsPaginationAsync(
                Page, PageSize, searchTerm, filterCriteria, sortOption);
            var totalCount = await _unitOfWork.RecycleCollectorServices.GetRecycleCollectorsCountAsync(searchTerm, filterCriteria);

            // Map RecycleCollector models to RecycleCollectorDto for the response
            var recycleCollectorsDto = _mapper.Map<IEnumerable<RecycleCollectorDto>>(recycleCollectors);

            return Ok(new
            {
                Page,
                PageSize,
                TotalRecords = totalCount,  // Ensure this is correctly calculated
                data = recycleCollectorsDto
            });
        }

        [HttpGet("GetRecycleCollectorById/{id}")]
        public async Task<ActionResult<RecycleCollectorDto>> GetRecycleCollectorByIdAsync(long id)
        {
            _logger.LogInformation($"Fetching RecycleCollector by ID: {id}");

            var recycleCollector = await _unitOfWork.RecycleCollectorServices.GetRecycleCollectorByIDAsync(id);

            if (recycleCollector == null)
            {
                _logger.LogWarning($"RecycleCollector with ID: {id} not found.");
                return NotFound(new { message = "RecycleCollector not found" });
            }

            // Map RecycleCollector model to RecycleCollectorDto for the response
            var recycleCollectorDto = _mapper.Map<RecycleCollectorDto>(recycleCollector);

            return Ok(recycleCollectorDto);
        }

        [HttpGet("ExportRecycleCollectors/Export")]
        public async Task<ActionResult> ExportRecycleCollectorsToExcelAsync()
        {
            _logger.LogInformation("Exporting RecycleCollectors to Excel file.");
            var fileContent = await _unitOfWork.RecycleCollectorServices.ExportRecycleCollectorsToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "RecycleCollectors.xlsx");
        }
    }
}

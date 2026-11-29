using AutoMapper;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RatingController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RatingController> _logger;
        private readonly IMapper _mapper;

        public RatingController(IUnitOfWork unitOfWork, ILogger<RatingController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }
        [HttpGet("SelectRatingPagination")]
        public async Task<ActionResult<IEnumerable<RatingDto>>> SelectRatingPagination(
            int Page=1,
            int PageSize=10,
            string? searchTerm = null,
            string? filterCriteria = null,
            RatingSortOption? sortOption = null)
        {
            try
            {
                _logger.LogInformation("Fetching Rating with pagination and search options");
                var ratings = await _unitOfWork.RatingServices.GetRatingPaginationAsync(Page, PageSize, searchTerm, filterCriteria, sortOption);
                var totalRatingsCount = await _unitOfWork.RatingServices.GetRatingCountAsync(searchTerm, filterCriteria);
                //if(totalRatingsCount == 0)
                //{
                //    _logger.LogWarning("No Ratings found");
                //    return NotFound(new { message = "No Ratings found" });
                //}
                var ratingsDtos = _mapper.Map<IEnumerable<RatingDto>>(ratings);
                return Ok(new
                {
                    Page,
                    PageSize,
                    totalRecords = totalRatingsCount,
                    Data = ratingsDtos
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SelectRatingPagination");
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpGet("Rating/{id}")]
        public async Task<ActionResult<RatingDto>> GetRatingByIdAsync(int id)
        {
            _logger.LogInformation($"Getting Rating by ID: {id}");
            var rating = await _unitOfWork.RatingServices.GetRatingByIdAsync(id);
            if (rating == null)
            {
                _logger.LogWarning($"Rating with ID: {id} not found.");
                return NotFound(new { message = "Rating not found." });
            }

            var ratingDto = _mapper.Map<RatingDto>(rating);
            return Ok(ratingDto);
        }
        [HttpGet("ExportBrandList/Export")]
        public async Task<ActionResult> ExportBrandListToExcelAsync()
        {

            _logger.LogInformation("Exporting Rating to Excel file.");
            var fileContent = await _unitOfWork.RatingServices.ExportRatingToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Rating.xlsx");
        }
    }
}

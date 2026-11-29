using AutoMapper;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrackRequestsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<TrackRequestsController> _logger;
        private readonly IMapper _mapper;

        public TrackRequestsController(IUnitOfWork unitOfWork,ILogger<TrackRequestsController> logger,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        [HttpGet("SelectTrackRequests")]
        public async Task<ActionResult<IEnumerable<TrackRequestsDto>>> GetTrackRequestsPaginationAsync(
            int Page = 1,
            int PageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null,
            string? sortfield= null,
            TrackRequestsSortOption? sortOption = null)
        {
            _logger.LogInformation("Fetching TrackRequests record");
            var trackRequests = await _unitOfWork.TrackRequestsServices.GetTrackRequestsPaginationAsync(Page, PageSize, searchTerm, filterCriteria, sortfield, sortOption);
            var totalRecords = await _unitOfWork.TrackRequestsServices.GetTrackRequestsCountAsync(searchTerm, filterCriteria);

            var trackRequestsDto = _mapper.Map<IEnumerable<TrackRequestsDto>>(trackRequests);
            return Ok(new
            {
                Page,
                PageSize,
                TotalRecords = totalRecords,
                Data = trackRequestsDto
            });
        }

        [HttpGet("ImportTrackRequests/import")]
        public async Task<ActionResult> ExportTrackRequestsToExcelAsync()
        {

            _logger.LogInformation("Exporting TrackRequests to Excel file.");
            var fileContent = await _unitOfWork.TrackRequestsServices.ExportTrackRequestsToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "TrackRequests.xlsx");
        }
    }
}

using AutoMapper;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserTypeHistoriesController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UserTypeHistoriesController> _logger;
        private readonly IMapper _mapper;

        public UserTypeHistoriesController(IUnitOfWork unitOfWork,ILogger<UserTypeHistoriesController> logger,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }
        [HttpGet("SelectUserTypeHistories")]
        public async Task<ActionResult<IEnumerable<UserTypeHistoriesDto>>> GetUserTypeHistoriesPagination(
             int Page = 1, // Page number for pagination
             int pageSize = 15, // Number of items per page
             string? searchTerm = null,  // Optional search term for global search
             string? filterCriteria = null, // Optional filter criteria
             UserTypeHistoriesSortOption? sortOption = null
            )
        {
            _logger.LogInformation("Fetching UserTypeHistories with pagination, search, and sorting options.");
            var userTypeHistories = await _unitOfWork.UserTypeHistoriesServices.GetUserTypeHistoriesPaginationAsync(Page, pageSize, searchTerm, filterCriteria, sortOption );
            var totalCount = await _unitOfWork.UserTypeHistoriesServices.GetUserTypeHistoriesCountAsync(searchTerm, filterCriteria);

            var userTypeHistoriesDto = _mapper.Map<IEnumerable<UserTypeHistoriesDto>>(userTypeHistories);

            return Ok(new
            {
                Page,
                pageSize,
                TotalRecords = totalCount,
                data = userTypeHistoriesDto
            });
        }
    }
}

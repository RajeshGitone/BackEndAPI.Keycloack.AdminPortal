using AutoMapper;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.DTOs.Chatbot_QandADTO;
using Keycloak.ASPNet.Angular.Api.DTOs.RequestTypeCityDTO;
using Keycloak.ASPNet.Angular.Api.DTOS;
using Keycloak.ASPNet.Angular.Api.Enums;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/RequestTypeCity")]
    [ApiController]
    public class RequestController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RequestController> _logger;
        private readonly IMapper _mapper;

        public RequestController(IUnitOfWork unitOfWork,ILogger<RequestController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        

        // Get all RequestTypeCities with pagination and sorting
        [HttpGet]
        [Route("GetRequestTypeCityPagination")]
        public async Task<ActionResult<IEnumerable<RequestTypeCityDto>>> GetRequestTypeCityPaginationAsync(
            int Page = 1, 
            int pageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null,
            RequestTypeCitySortOption? sortOption = null)
        {
            _logger.LogInformation("Fetching RequestTypeCity with pagination, search, and sorting options.");
            var requestTypeCities = await _unitOfWork.RequestTypeCityServices.GetRequestTypeCityPaginationAsync(Page, pageSize, searchTerm, filterCriteria, sortOption);
            var TotalCount = await _unitOfWork.RequestTypeCityServices.GetTotalRequestTypeCityCountAsync(searchTerm,filterCriteria);
            if (requestTypeCities == null)
            {
                return NotFound("No RequestTypeCities found.");
            }

            var requestTypeCityDtos = _mapper.Map<IEnumerable<RequestTypeCityDto>>(requestTypeCities);
            return Ok(new
            {
                Page,
                pageSize,
                TotalRecords = TotalCount,
                data = requestTypeCityDtos
            });
        }

        // GET: api/common/RequestTypeCity (no pagination)
        [HttpGet("RequestTypeCity/all")]
        public async Task<ActionResult<IEnumerable<RequestTypeCityDto>>> GetAllRequestTypeCityAsync()
        {
            _logger.LogInformation("Fetching all RequestTypeCity.");
            var requestTypeCity = await _unitOfWork.RequestTypeCityServices.GetAllRequestTypeCityAsync();
            var requestTypeCityDtos = _mapper.Map<IEnumerable<RequestTypeCityDto>>(requestTypeCity);

            return Ok(new { data = requestTypeCityDtos });
        }

        // Get a RequestTypeCity by ID
        [HttpGet("GetRequestTypeCityById")]
        public async Task<ActionResult<RequestTypeCityDto>> GetRequestTypeCityById(int Id)
        {
            _logger.LogInformation($"Gettting RequestTypeCity by Id: {Id}");
            var requestTypeCity = await _unitOfWork.RequestTypeCityServices.GetRequestTypeCityByIdAsync(Id);
            if (requestTypeCity == null)
            {
                _logger.LogWarning($"RequestTypeCity with ID: {Id} not found.");
                return NotFound(new { message = "RequestTypeCity not found" });
            }

            var requestTypeCityDto = _mapper.Map<RequestTypeCityDto>(requestTypeCity);
            return Ok(requestTypeCityDto);
        }

        // POST: api/common/RequestTypeCity
        [HttpPost("CreateRequestTypeCity")]
        public async Task<ActionResult<RequestTypeCityDto>> CreateRequestTypeCity([FromBody] CreateRequestTypeCityDto requestTypeCityDto)
        {
            _logger.LogInformation("Creating a new RequestTypeCity.");

            if (requestTypeCityDto == null)
            {
                _logger.LogError("RequestTypeCity cannot be null.");
                return BadRequest(new { message = "RequestTypeCity cannot be null." });
            }

            var exists = await _unitOfWork.RequestTypeCityServices.CheckRequestTypeCityExistingAsync(requestTypeCityDto.CityId, requestTypeCityDto.RequestType);
            if(exists)
            {
                _logger.LogWarning("A RequestTypecity with the same cityId and requestType already exists.");
                return Conflict(new { message = "A RequestTypecity with the same cityId and requestType already exists." });
            }

            var requestTypeCity = _mapper.Map<RequestTypeCity>(requestTypeCityDto);
            await _unitOfWork.RequestTypeCityServices.CreateRequestTypeCityAsync(requestTypeCity);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"RequestTypeCity created successfully with ID: {requestTypeCity.Id}");
            var resultDto = _mapper.Map<RequestTypeCityDto>(requestTypeCity);
            return CreatedAtAction(nameof(GetRequestTypeCityById), new { id = requestTypeCity.Id }, resultDto);
        }


        //PUT: api/common/RequestTypeCity/{Id}
        [HttpPut("UpdateRequestTypeCity")]
        public async Task<IActionResult> UpdateRequestTypeCity(int Id, [FromBody] UpdateRequestTypeCityDto updateRequestTypeCityDto)
        {
            _logger.LogInformation($"Updating RequestTypeCity with id: {Id}");
            var exitingRequestTypeCity = await _unitOfWork.RequestTypeCityServices.GetRequestTypeCityByIdAsync(Id);
            if (exitingRequestTypeCity == null)
            {
                _logger.LogInformation($"RequestTypeCity id not found");
                return BadRequest(new { message = "RequestTypeCity data not found" });
            }
            // Set the ModifiedDate explicitly when updating
            updateRequestTypeCityDto.ModifiedDate = DateTime.UtcNow;

            _mapper.Map(updateRequestTypeCityDto, exitingRequestTypeCity);
            await _unitOfWork.RequestTypeCityServices.UpdateRequestTypeCityAsync(exitingRequestTypeCity);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<RequestTypeCityDto>(exitingRequestTypeCity);
            return Ok(new { message = "RequestTypeCity updated successfully", data = resultDto });
        }

        // Delete a RequestTypeCity
        [HttpDelete]
        [Route("DeleteRequestTypeCity/{Id}")]
        public async Task<ActionResult> DeleteRequestTypeCity(int Id)
        {
            var requestTypeCity = await _unitOfWork.RequestTypeCityServices.GetRequestTypeCityByIdAsync(Id);
            if (requestTypeCity == null)
            {
                return NotFound();
            }

            await _unitOfWork.RequestTypeCityServices.DeleteRequestTypeCityAsync(requestTypeCity);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"RequestTypeCity with ID: {Id} deleted successfully.");
            return Ok(new { message = "RequestTypeCity deleted successfully." });
        }

        [HttpGet("ExportRequestTypeCityToExcel/export")]
        public async Task<IActionResult> ExportRequestTypeCityToExcel()
        {
            _logger.LogInformation("Exporting RequestTypeCity to Excel file.");
            var fileContent = await _unitOfWork.RequestTypeCityServices.ExportRequestTypeCityToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "RequestTypeCity.xlsx");
        }
    }
}

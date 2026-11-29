using AutoMapper;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.DTOS;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Keycloak.ASPNet.Angular.Api.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestTypeCityController : ControllerBase
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RequestTypeCityController> _logger;
        private readonly IMapper _mapper;

        public RequestTypeCityController(ApplicationDBContext dBContext,IUnitOfWork unitOfWork,ILogger<RequestTypeCityController> logger,IMapper mapper)
        {
            _dbContext = dBContext;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }
        // Get all RequestTypeandCity
        // Get paginated RequestTypeCity
        [HttpGet("SelectAllRequestTypeCity")]
        public async Task<ActionResult> GetPaginatedRequestTypeCity(
            int page = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string? filterCriteria = null,
            RequestTypeCitySortOption? sortOption = null)
        {
            _logger.LogInformation("Fetching RequestTypeCity with pagination, search, and sorting options.");
            var requestTypeCities = await _unitOfWork.RequestTypeCityServices.GetRequestTypeCityPaginationAsync(page, pageSize, searchTerm, filterCriteria, sortOption);
            var totalCount = await _unitOfWork.RequestTypeCityServices.GetTotalRequestTypeCityCountAsync(searchTerm,filterCriteria);

            var requestTypeCityDtos = _mapper.Map<IEnumerable<RequestTypeCityDto>>(requestTypeCities);

            return Ok(new
            {
                page,
                pageSize,
                totalRecords = totalCount,
                data = requestTypeCityDtos
            });
        }

        // Get all RequestTypeandCity
        [HttpGet("SelectRequestTypeandCity")]
        public async Task<ActionResult<IEnumerable<RequestTypeCityDto>>> GetAllRequestTypeCityAsync()
        {
            //var requesttypeandcity = _dbContext.RequestTypeCity.ToList();
            _logger.LogInformation($"Fetching all data from RequestTypeCity");
            var requesttypeandcity = await _unitOfWork.RequestTypeCityServices.GetAllRequestTypeCityAsync();
            var requesttypeandcityDto = _mapper.Map<IEnumerable<RequestTypeCityDto>>(requesttypeandcity);
            return Ok(new { data = requesttypeandcityDto });
        }

        // GET: api/RequestTypeandCity/AllRequestTypeandCity
        [HttpGet("RequestTypeandCity/AllRequestTypeandCity")]
        public async Task<ActionResult<IEnumerable<RequestTypeCityDto>>> GetAllZones()
        {
            _logger.LogInformation("Fetching all cities without pagination, search, or sort options.");

            // Get all cities from the service (no pagination or filters)
            var requesttypeandcity = await _unitOfWork.RequestTypeCityServices.GetRequestTypeCityPaginationAsync(1, int.MaxValue, null, null, null);

            // Map the City entities to CityDto for the response
            var requesttypeandcityDtos = _mapper.Map<IEnumerable<RequestTypeCityDto>>(requesttypeandcity);

            return Ok(requesttypeandcityDtos);
        }


        // Create a new RequestTypeandCity
        [HttpPost("CreateRequestTypeandCity")]
        public ActionResult<RequestTypeCity> Create([FromBody] RequestTypeCity requesttypeandcity)
        {
            if (requesttypeandcity == null)
            {
                return BadRequest("RequestTypeandCity object is null.");
            }
            var exists = _unitOfWork.RequestTypeCityServices.CheckRequestTypeCityExistingAsync(requesttypeandcity.CityId, requesttypeandcity.RequestType);
            if (exists != null)
            {
                _logger.LogWarning("A RequestTypecity with the same cityId and requestType already exists.");
                return Conflict(new { message = "A RequestTypecity with the same cityId and requestType already exists." });
            }

            _dbContext.RequestTypeCity.Add(requesttypeandcity);
            _dbContext.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = requesttypeandcity.Id }, requesttypeandcity);
        }

        // Get a RequestTypeandCity by ID
        [HttpGet("SelectRequestTypeandCity{id}")]
        public ActionResult<RequestTypeCity> GetById(int id)
        {
            var requesttypeandcity = _dbContext.RequestTypeCity.Find(id);

            if (requesttypeandcity == null)
            {
                return NotFound();
            }

            return Ok(requesttypeandcity);
        }

        // Update an existing requesttypeandcity
        [HttpPut("UpdateRequestTypeandCity{id}")]
        public ActionResult Update(int id, [FromBody] RequestTypeCity requesttypeandcity)
        {
            if (id != requesttypeandcity.Id)
            {
                return BadRequest("Request Type and City ID mismatch.");
            }

            var existingrequesttypeandcity = _dbContext.RequestTypeCity.Find(id);

            if (existingrequesttypeandcity == null)
            {
                return NotFound();
            }

            existingrequesttypeandcity.CityId = requesttypeandcity.CityId;
            existingrequesttypeandcity.ZoneId = requesttypeandcity.ZoneId;
            existingrequesttypeandcity.RequestType = requesttypeandcity.RequestType;
           // existingrequesttypeandcity.AR_RequestType = requesttypeandcity.AR_RequestType;
            existingrequesttypeandcity.IsActive = requesttypeandcity.IsActive;
            existingrequesttypeandcity.CreatedBy = requesttypeandcity.CreatedBy;
            existingrequesttypeandcity.CreatedDate = requesttypeandcity.CreatedDate;
            existingrequesttypeandcity.ModifiedBy = requesttypeandcity.ModifiedBy;
            existingrequesttypeandcity.ModifiedDate = requesttypeandcity.ModifiedDate;
            existingrequesttypeandcity.RequestTypeKey = requesttypeandcity.RequestTypeKey;



            // Update other properties as needed

            _dbContext.RequestTypeCity.Update(existingrequesttypeandcity);
            _dbContext.SaveChanges();

            return NoContent();
        }

        // Delete a requesttypeandcity by ID
        [HttpDelete("DeleteRequestTypeandCity{id}")]
        public ActionResult Delete(int id)
        {
            var requesttypeandcity = _dbContext.RequestTypeCity.Find(id);

            if (requesttypeandcity == null)
            {
                return NotFound();
            }

            _dbContext.RequestTypeCity.Remove(requesttypeandcity);
            _dbContext.SaveChanges();

            return NoContent();
        }
    }
}

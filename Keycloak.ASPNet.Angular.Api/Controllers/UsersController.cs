using AutoMapper;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.DTOs.TextTranslationsDTO;
using Keycloak.ASPNet.Angular.Api.DTOs.UsersDTO;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UsersController> _logger;
        private readonly IMapper _mapper;

        public UsersController(IUnitOfWork unitOfWork,ILogger<UsersController> logger,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger; 
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsersDto>>> GetUsersPaginationAsync(
            int pageNumber = 1,
            int pageSize = 15,
            string? searchTerm = null,  // Optional search term for global search
            string? filterCriteria = null, // Optional filter criteria
            UsersSortOption? sortOption = null
            )
        {
            _logger.LogInformation($"Fetching Users with pagination, search, and sorting options.");
            var users = await _unitOfWork.UsersServices.GetUsersPaginationAsync(pageNumber, pageSize, searchTerm, filterCriteria, sortOption);
            var totalCount = await _unitOfWork.UsersServices.GetUsersCountAsync();
            if(totalCount == 0)
            {
                _logger.LogWarning($"Users data not found");
                return BadRequest("Users data id not found");
            }
            var resultDto = _mapper.Map<IEnumerable<UsersDto>>(users);
            return Ok(new
            {
                pageNumber,
                pageSize,
                TotalRecords = totalCount,
                data = resultDto
            });
        }
        [HttpGet("GetUsersByID")]
        public async Task<ActionResult<UsersDto>> GetUsersByID(int UserId)
        {
            _logger.LogInformation($"Fetching users data by id : {UserId}");
            var user = await _unitOfWork.UsersServices.GetUsersByIDAsync(UserId);
            if (user == null)
            {
                _logger.LogWarning($"Users given id not found");
                return BadRequest("Users given id not found");
            }
            var userDto = _mapper.Map<UsersDto>(user);
            return Ok(userDto);
        }
        [HttpGet("GetUsersByVersion")]
        public async Task<ActionResult<IEnumerable<UsersDto>>> GetUsersByVersionAsync(string? version)
        {
            _logger.LogInformation($"Fetching users data by version: {version}");
            var user = await _unitOfWork.UsersServices.GetUsersByVersionAsync(version);
            if (user == null)
            {
                _logger.LogWarning($"Users given version details not found");
                return BadRequest("Users given version details not found");
            }
            var userDto = _mapper.Map<IEnumerable<UsersDto>>(user);

            var userlist = userDto.Select(u => new 
            {
                u.UserId,
                u.FullName,
                u.RequestorType,
                u.Phone,
                u.MobileType,
                u.DeviceName,
                u.AppVersion
            }).ToList();

            return Ok(userlist);
        }

        [HttpPost("CreateUsers")]
        public async Task<ActionResult<UsersDto>> CreateUsersAsync(CreateUsersDto createUsersDto)
        {
            _logger.LogInformation("Creating a new User.");

            if (createUsersDto == null)
            {
                _logger.LogError("User cannot be null.");
                return BadRequest(new { message = "User cannot be null." });
            }

            var users = _mapper.Map<Users>(createUsersDto);
            await _unitOfWork.UsersServices.CreateUsersAsync(users);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"User created successfully with ID: {users.UserId}");
            var resultDto = _mapper.Map<UsersDto>(users);
            return CreatedAtAction(nameof(GetUsersByID), new { UserId = users.UserId }, resultDto);
        }
        //// Update an existing TextTranslation
        [HttpPut("UpdateUsers{id}")]
        public async Task<ActionResult> UpdateUsersAsync(int id, [FromBody] UpdateUsersDto updateUsersDto)
        {
            _logger.LogInformation($"Updating Users with ID: {id}");

            var existingUsers = await _unitOfWork.UsersServices.GetUsersByIDAsync(id);
            if (existingUsers == null)
            {
                _logger.LogWarning($"Users with ID: {id} not found.");
                return NotFound(new { message = "Users not found." });
            }

            _mapper.Map(updateUsersDto, existingUsers);
            await _unitOfWork.UsersServices.UpdateUsersAsync(existingUsers);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<UsersDto>(existingUsers);
            return Ok(new { message = "Users updated successfully.", data = resultDto });
        }

        //// Delete a TextTranslation by ID
        [HttpDelete("DeleteUsers{id}")]
        public async Task<ActionResult> DeleteUsersAsync(int id)
        {

            _logger.LogInformation($"Deleting Users with ID: {id}");
            var TextTranslations = await _unitOfWork.UsersServices.GetUsersByIDAsync(id);
            if (TextTranslations == null)
            {
                _logger.LogWarning($"Users with ID: {id} not found.");
                return NotFound(new { message = "Users not found." });
            }

            await _unitOfWork.UsersServices.DeleteUsersAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"TextTranslations with ID: {id} deleted successfully.");
            return Ok(new { message = "TextTranslations deleted successfully." });
        }
    }
}

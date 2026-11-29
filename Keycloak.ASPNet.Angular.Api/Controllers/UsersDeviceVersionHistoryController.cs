using AutoMapper;
using Keycloak.ASPNet.Angular.Api.DTOs;
using Keycloak.ASPNet.Angular.Api.Enums.SortEnums;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.AspNetCore.Mvc;
using System.Drawing.Printing;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersDeviceVersionHistoryController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UsersDeviceVersionHistoryController> _logger;
        private readonly IMapper _mapper;

        public UsersDeviceVersionHistoryController(IUnitOfWork unitOfWork, ILogger<UsersDeviceVersionHistoryController> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        [HttpGet("GetUsersDeviceVersionHistoryPagination")]
        public async Task<ActionResult<IEnumerable<UsersDeviceVersionHistory>>> GetUsersDeviceVersionHistoryPagination(
            int Page=1,
            int PageSize = 10,
            String? searchTerm = null,
            String? filterCriteria = null,
            DeviceVersionHistorySortOption? sortOption = null
            )
        {
            _logger.LogInformation("Getting UserDeviceVersionHistory");
            var usersDeviceVersionHistory = await _unitOfWork.UsersDeviceVersionHistoryServices.GetUsersDeviceVersionHistoryPagination(Page, PageSize, searchTerm, filterCriteria, sortOption);

            if (usersDeviceVersionHistory == null)
            {
                _logger.LogError("No data found");
                return NotFound("No data found");
            }
            var usersDeviceVersionHistoryDto = _mapper.Map<IEnumerable<UsersDeviceVersionHistoryDto>>(usersDeviceVersionHistory);
            var totalCount = await _unitOfWork.UsersDeviceVersionHistoryServices.GetUsersDeviceVersionCountAsync(searchTerm, filterCriteria);

            return Ok(new
            {
                Page,
                PageSize,
                TotalRecords = totalCount,
                data = usersDeviceVersionHistoryDto
            });
        }

        [HttpGet("GetUsersDeviceVersionHistory")]
        public async Task<ActionResult<IEnumerable<UsersDeviceVersionHistory>>> GetUsersDeviceVersionHistory(string device)
        {
            _logger.LogInformation("Getting UserDeviceVersionHistory by device");
            var usersDeviceVersionHistory = await _unitOfWork.UsersDeviceVersionHistoryServices.GetUsersDeviceVersionHistory(device);
            if(usersDeviceVersionHistory==null)
            {
                _logger.LogError($"No data found for device: {device}");
                return NotFound("No data found");
            }
            var usersDeviceVersionHistoryDto = _mapper.Map<IEnumerable<UsersDeviceVersionHistoryDto>>(usersDeviceVersionHistory);
            return Ok(usersDeviceVersionHistoryDto);
        }
        
        [HttpGet("GetUsersDeviceVersionHistoryByVersion")]
        public async Task<ActionResult<UsersDeviceVersionHistory>> GetUsersDeviceVersionHistoryByVersion(String appversion)
        {
            _logger.LogInformation("Getting UserDeviceVersionHistory by appversion");
            var usersDeviceVersionHistory = await _unitOfWork.UsersDeviceVersionHistoryServices.GetUsersDeviceVersionHistoryByVersion(appversion);
            if (usersDeviceVersionHistory == null)
            {
                _logger.LogError($"No data found for appversion: {appversion}");
                return NotFound("No data found");
            }
            var usersDeviceVersionHistoryDto = _mapper.Map<UsersDeviceVersionHistoryDto>(usersDeviceVersionHistory);
            return Ok(usersDeviceVersionHistoryDto);
        }

        //[HttpGet("GetAllUsersDeviceVersionHistoryById")]
        //public async Task<IActionResult> GetAllUsersDeviceVersionHistoryById(string appversion)
        //{
        //    try
        //    {
        //        var users = await _unitOfWork.UsersDeviceVersionHistoryServices.GetAllUsersDeviceVersionHistoryById(appversion);

        //        // Map and handle nulls/empty values
        //        var userlist = users?.Select(user => new Users
        //        {
        //            UserId = user.UserId,
        //            UserName = user.FullName ?? "N/A",  // Default value if FullName is null
        //            RequestorType = user.RequestorType ?? "Unknown", // Default if null
        //            Phone = user.Phone ?? "N/A",  // Default phone if null
        //            MobileType = user.MobileType ?? "Unknown",  // Default mobile type if null
        //            DeviceName = string.IsNullOrEmpty(user.DeviceName) ? "No Device" : user.DeviceName // Handle empty strings
        //        }).ToList();

        //        if (userlist == null || !userlist.Any())
        //        {
        //            return NotFound("No users found.");
        //        }

        //        return Ok(userlist);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"Error fetching users by app version: {ex.Message}");
        //        return StatusCode(500, "Internal server error.");
        //    }
        //}

        [HttpGet("Android_VersionHistoryToExcel/export")]
        public async Task<IActionResult> Export_Android_VersionHistoryToExcelAsync()
        {
            _logger.LogInformation("Exporting Android_VersionHistory to Excel file.");
            var fileContent = await _unitOfWork.UsersDeviceVersionHistoryServices.Export_Android_VersionHistoryToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Android_VersionHistory.xlsx");
        }

        [HttpGet("IOS_VersionHistoryToExcel/export")]
        public async Task<IActionResult> Export_IOS_VersionHistoryToExcelAsync()
        {
            _logger.LogInformation("Exporting Android_VersionHistory to Excel file.");
            var fileContent = await _unitOfWork.UsersDeviceVersionHistoryServices.Export_IOS_VersionHistoryToExcelAsync();

            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "IOS_VersionHistory.xlsx");
        }

        [HttpGet("NotYetUpdated_VersionHistoryToExcel/export")]
        public async Task<IActionResult> Export_NotYetUpdated_VersionHistoryToExcelAsync()
        {
            _logger.LogInformation("Exporting Android_VersionHistory to Excel file.");
            var fileContent = await _unitOfWork.UsersDeviceVersionHistoryServices.Export_NotYetUpdated_VersionHistoryToExcelAsync();
            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "NotYetUpdated_VersionHistory.xlsx");
        }
    }
}
